![Tests Status](https://github.com/AntonioDPereira/OutSystems.Extension.Markitdown/actions/workflows/test.yml/badge.svg)

# OutSystems.Extension.Markitdown

An OutSystems Developer Cloud (ODC) External Library that converts files and content to Markdown. Built on top of [ElBruno.MarkItDotNet](https://www.nuget.org/packages/ElBruno.MarkItDotNet/) v0.3.1 with Excel and PowerPoint plugin support.

**Supported formats:** PDF, DOCX, XLSX/XLSM, PPTX, HTML, CSV/TSV, JSON, XML, YAML/YML, RTF, TXT, and URLs.

## Structures

### ConversionResult

Represents the outcome of a file-to-Markdown conversion.

| Field | Type | Description |
|-------|------|-------------|
| Markdown | Text | The converted Markdown content, or empty string on failure. |
| SourceFormat | Text | The original file extension or source type (e.g., `.pdf`, `.docx`, `url`). |
| Success | Boolean | Whether the conversion completed successfully. |
| ErrorMessage | Text | Error details on failure; empty string when conversion succeeds. |
| WordCount | Integer | Word count of the resulting Markdown content (0 if unavailable). |
| PageCount | Integer | Page count of the source document (0 if unavailable). |
| ProcessingTimeMs | Long Integer | Processing time in milliseconds. |

## Actions

### ConvertToMarkdown

Converts a file to Markdown based on its file extension. Routes internally to the correct converter.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | fileContent | Binary Data | The binary content of the file to convert. |
| Input | fileExtension | Text | The file extension including the leading dot (e.g., `.pdf`, `.docx`). Also accepts without dot. |
| Output | conversionResult | ConversionResult | The conversion result including Markdown content, metadata, and status. |

### ConvertUrlToMarkdown

Converts a web page at the given URL to Markdown by fetching its HTML and converting it.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | url | Text | The HTTP or HTTPS URL of the web page to convert. |
| Output | conversionResult | ConversionResult | The conversion result including Markdown content, metadata, and status. |

### ConvertPdfToMarkdown

Converts a PDF file to Markdown with heading detection and page-by-page processing.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | fileContent | Binary Data | The binary content of the PDF file. |
| Output | conversionResult | ConversionResult | The conversion result including Markdown content, metadata, and status. |

### ConvertDocxToMarkdown

Converts a Word document (.docx) to Markdown, extracting headings, paragraphs, formatting, lists, tables, and hyperlinks.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | fileContent | Binary Data | The binary content of the DOCX file. |
| Output | conversionResult | ConversionResult | The conversion result including Markdown content, metadata, and status. |

### ConvertHtmlToMarkdown

Converts an HTML string to Markdown, handling headings, paragraphs, lists, links, images, bold/italic, code blocks, and tables.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | htmlContent | Text | The HTML content to convert. |
| Output | conversionResult | ConversionResult | The conversion result including Markdown content, metadata, and status. |

## Usage Notes

- **File extension handling:** The `ConvertToMarkdown` action accepts extensions with or without the leading dot (e.g., both `.pdf` and `pdf` work). Extensions are case-insensitive.
- **Error handling:** All actions return a `ConversionResult` with `Success = false` and a descriptive `ErrorMessage` on failure, rather than throwing exceptions. Null inputs throw `ArgumentNullException`.
- **Payload limit:** ODC has a 5.5 MB combined payload limit. For large files, consider chunking or using pre-signed URLs.
- **URL conversion:** The `ConvertUrlToMarkdown` action fetches the page HTML over the network. The Lambda execution environment must have outbound internet access (default in ODC).
- **Supported extensions by ConvertToMarkdown:**
  - Documents: `.pdf`, `.docx`
  - Spreadsheets: `.xlsx`, `.xlsm`
  - Presentations: `.pptx`
  - Web: `.html`, `.htm`
  - Data: `.csv`, `.tsv`, `.json`, `.xml`, `.yaml`, `.yml`
  - Text: `.rtf`, `.txt`

## Build and Deploy

### Prerequisites

- .NET 8.0 SDK
- PowerShell (for packaging script) or `dotnet publish` directly

### Build

```bash
cd src/OutSystems.Extension.Markitdown
dotnet build
```

### Test

```bash
# Run unit tests only (no network or file dependencies)
dotnet test tests/OutSystems.Extension.Markitdown.Tests --filter "Category!=Integration"

# Run all tests including integration
dotnet test tests/OutSystems.Extension.Markitdown.Tests
```

### Package for ODC

```bash
cd src/OutSystems.Extension.Markitdown
dotnet publish -c Release -r linux-x64 --self-contained false -o ../../publish
cd ../../publish
zip -r ../Markitdown_Asset.zip .
```

Or on Windows using the PowerShell script:

```powershell
cd src\OutSystems.Extension.Markitdown
.\generate_upload_package.ps1
```

### Upload to ODC Portal

1. Open ODC Portal and navigate to **External Libraries**
2. Click **Upload new library** (or **Upload new revision** for updates)
3. Upload the `Markitdown_Asset.zip` file
4. ODC validates the package and exposes the Server Actions
5. In ODC Studio, add the external library as a dependency to your app
6. The five Server Actions become available in your logic flows

## Technical Details

- **Library:** ElBruno.MarkItDotNet v0.3.1 + Excel and PowerPoint plugins
- **Target:** .NET 8.0, linux-x64 (framework-dependent)
- **ODC SDK:** OutSystems.ExternalLibraries.SDK v1.5.0
- **License:** BSD-3-Clause
