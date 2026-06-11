using TXTextControl;
using TXTextControl.Markdown;

const string DefaultInputFolder = "samples";
const string DefaultOutputFolder = "output";

var inputPath = args.ElementAtOrDefault(0) ?? DefaultInputFolder;
var outputPath = args.ElementAtOrDefault(1) ?? DefaultOutputFolder;

var inputDirectory = Path.GetFullPath(inputPath);
var outputDirectory = Path.GetFullPath(outputPath);

PrintHeader(inputDirectory, outputDirectory);

if (!Directory.Exists(inputDirectory))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Input folder not found: {inputDirectory}");
    Console.ResetColor();
    Console.WriteLine("Pass a folder path as the first argument, or use the included samples folder.");
    return 1;
}

Directory.CreateDirectory(outputDirectory);

var htmlFiles = Directory
    .EnumerateFiles(inputDirectory, "*.html", SearchOption.TopDirectoryOnly)
    .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
    .ToArray();

if (htmlFiles.Length == 0)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("No .html files were found.");
    Console.ResetColor();
    return 0;
}

var conversions = htmlFiles
    .Select(file => ConvertHtmlFile(file, outputDirectory))
    .ToArray();

PrintSummary(conversions);
return 0;

static ConversionResult ConvertHtmlFile(string htmlFile, string outputDirectory)
{
    var html = File.ReadAllText(htmlFile);
    var markdown = ConvertHtmlToMarkdownWithTextControl(html).Trim() + Environment.NewLine;
    var outputFile = Path.Combine(outputDirectory, $"{Path.GetFileNameWithoutExtension(htmlFile)}.md");

    File.WriteAllText(outputFile, markdown);

    return new ConversionResult(
        SourceFile: htmlFile,
        MarkdownFile: outputFile,
        HtmlCharacters: html.Length,
        MarkdownCharacters: markdown.Length,
        Features: DetectFeatures(html));
}

static string ConvertHtmlToMarkdownWithTextControl(string html)
{
    using var tx = new ServerTextControl();

    if (!tx.Create())
    {
        throw new InvalidOperationException("Could not create the TX Text Control ServerTextControl instance.");
    }

    tx.Load(html, StringStreamType.HTMLFormat);
    return tx.SaveMarkdown();
}

static string[] DetectFeatures(string html)
{
    var checks = new (string Label, string[] Needles)[]
    {
        ("headings", ["<h1", "<h2", "<h3"]),
        ("inline styles", ["<strong", "<b", "<em", "<i", "<code"]),
        ("links", ["<a "]),
        ("images", ["<img "]),
        ("lists", ["<ul", "<ol"]),
        ("blockquote", ["<blockquote"]),
        ("tables", ["<table"]),
        ("code blocks", ["<pre"])
    };

    return checks
        .Where(check => check.Needles.Any(needle => html.Contains(needle, StringComparison.OrdinalIgnoreCase)))
        .Select(check => check.Label)
        .ToArray();
}

static void PrintHeader(string inputDirectory, string outputDirectory)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("TX Text Control HTML to Markdown sample");
    Console.ResetColor();
    Console.WriteLine(new string('-', 42));
    Console.WriteLine($"Input : {inputDirectory}");
    Console.WriteLine($"Output: {outputDirectory}");
    Console.WriteLine();
}

static void PrintSummary(IReadOnlyCollection<ConversionResult> conversions)
{
    foreach (var conversion in conversions)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("converted ");
        Console.ResetColor();
        Console.WriteLine(Path.GetFileName(conversion.SourceFile));
        Console.WriteLine($"  -> {conversion.MarkdownFile}");
        Console.WriteLine($"  html {conversion.HtmlCharacters:N0} chars, markdown {conversion.MarkdownCharacters:N0} chars");
        Console.WriteLine($"  features: {string.Join(", ", conversion.Features)}");
        Console.WriteLine();
    }

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"Done. {conversions.Count} Markdown file(s) created.");
    Console.ResetColor();
}

internal sealed record ConversionResult(
    string SourceFile,
    string MarkdownFile,
    int HtmlCharacters,
    int MarkdownCharacters,
    string[] Features);
