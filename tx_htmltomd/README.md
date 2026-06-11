# TX Text Control HTML to Markdown Console Sample

This sample converts a folder of HTML files to Markdown with `TXTextControl.Markdown.Core`.
It is designed as a small companion project for a blog post: the code is short, the sample
HTML files are readable, and the console output shows which Markdown features were exercised.

## Run

```bash
dotnet run
```

By default, the app reads HTML files from `samples` and writes Markdown files to `output`.

You can also pass custom folders:

```bash
dotnet run -- "C:\path\to\html" "C:\path\to\markdown"
```

## Conversion API

The sample uses a `ServerTextControl` instance as the conversion pipeline:

```csharp
using var tx = new ServerTextControl();
tx.Create();
tx.Load(html, StringStreamType.HTMLFormat);
var markdown = tx.SaveMarkdown();
```

The included samples cover headings, inline styles, links, blockquotes, inline code,
and tables.
