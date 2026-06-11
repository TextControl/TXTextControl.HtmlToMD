# Converting HTML to Markdown

The console sample reads every `.html` file from the input folder and writes a matching `.md` file to the output folder.

## Basic flow

Read the source HTML, call the TX Text Control Markdown converter, and persist the generated Markdown. The central API call is `tx.SaveMarkdown()`.

The converter also keeps common inline elements such as **bold**, *italic*, `code`, and [documentation links](https://www.textcontrol.com/documentation/).
