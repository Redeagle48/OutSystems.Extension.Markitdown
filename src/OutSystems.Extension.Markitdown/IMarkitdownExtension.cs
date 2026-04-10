using OutSystems.ExternalLibraries.SDK;

namespace OutSystems.Extension.Markitdown
{
    /// <summary>
    /// Converts files and content to Markdown using MarkItDotNet.
    /// Supports PDF, DOCX, XLSX, PPTX, HTML, CSV/TSV, JSON, XML, YAML, RTF, plain text, and URLs.
    /// </summary>
    [OSInterface(
        Description = "Converts files and content to Markdown. Supports PDF, DOCX, XLSX, PPTX, HTML, CSV, JSON, XML, YAML, RTF, plain text, and URLs.",
        IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png",
        Name = "Markitdown"
    )]
    public interface IMarkitdownExtension
    {
        /// <summary>
        /// Converts a file to Markdown based on its file extension.
        /// Routes internally to the correct converter. Supports: .pdf, .docx, .xlsx, .xlsm,
        /// .pptx, .html, .htm, .csv, .tsv, .json, .xml, .yaml, .yml, .rtf, .txt.
        /// </summary>
        /// <param name="fileContent">The binary content of the file to convert.</param>
        /// <param name="fileExtension">The file extension including the leading dot (e.g., '.pdf', '.docx'). Also accepts without dot.</param>
        /// <param name="conversionResult">The conversion result including Markdown content, metadata, and status.</param>
        [OSAction(
            Description = "Converts a file to Markdown based on its file extension. Supports: PDF, DOCX, XLSX, PPTX, HTML, CSV, TSV, JSON, XML, YAML, RTF, TXT.",
            IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png"
        )]
        void ConvertToMarkdown(
            [OSParameterAttribute(Description = "The binary content of the file to convert.")]
            byte[] fileContent,

            [OSParameterAttribute(Description = "The file extension including the leading dot (e.g., '.pdf', '.docx'). Also accepts without dot.")]
            string fileExtension,

            [OSParameterAttribute(Description = "The conversion result including Markdown content, metadata, and status.")]
            out ConversionResult conversionResult
        );

        /// <summary>
        /// Converts a web page at the given URL to Markdown by fetching its HTML and converting it.
        /// </summary>
        /// <param name="url">The HTTP or HTTPS URL of the web page to convert.</param>
        /// <param name="conversionResult">The conversion result including Markdown content, metadata, and status.</param>
        [OSAction(
            Description = "Converts a web page at the given URL to Markdown by fetching its HTML and converting it.",
            IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png"
        )]
        void ConvertUrlToMarkdown(
            [OSParameterAttribute(Description = "The HTTP or HTTPS URL of the web page to convert.")]
            string url,

            [OSParameterAttribute(Description = "The conversion result including Markdown content, metadata, and status.")]
            out ConversionResult conversionResult
        );

        /// <summary>
        /// Converts a PDF file to Markdown. Extracts text with heading detection and page-by-page processing.
        /// </summary>
        /// <param name="fileContent">The binary content of the PDF file.</param>
        /// <param name="conversionResult">The conversion result including Markdown content, metadata, and status.</param>
        [OSAction(
            Description = "Converts a PDF file to Markdown. Extracts text with heading detection and page-by-page processing.",
            IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png"
        )]
        void ConvertPdfToMarkdown(
            [OSParameterAttribute(Description = "The binary content of the PDF file.")]
            byte[] fileContent,

            [OSParameterAttribute(Description = "The conversion result including Markdown content, metadata, and status.")]
            out ConversionResult conversionResult
        );

        /// <summary>
        /// Converts a Word document (.docx) to Markdown. Extracts headings, paragraphs, formatting, lists, tables, and hyperlinks.
        /// </summary>
        /// <param name="fileContent">The binary content of the DOCX file.</param>
        /// <param name="conversionResult">The conversion result including Markdown content, metadata, and status.</param>
        [OSAction(
            Description = "Converts a Word document (.docx) to Markdown. Extracts headings, paragraphs, formatting, lists, tables, and hyperlinks.",
            IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png"
        )]
        void ConvertDocxToMarkdown(
            [OSParameterAttribute(Description = "The binary content of the DOCX file.")]
            byte[] fileContent,

            [OSParameterAttribute(Description = "The conversion result including Markdown content, metadata, and status.")]
            out ConversionResult conversionResult
        );

        /// <summary>
        /// Converts an HTML string to Markdown. Handles headings, paragraphs, lists, links, images, bold/italic, code blocks, and tables.
        /// </summary>
        /// <param name="htmlContent">The HTML content to convert.</param>
        /// <param name="conversionResult">The conversion result including Markdown content, metadata, and status.</param>
        [OSAction(
            Description = "Converts an HTML string to Markdown. Handles headings, paragraphs, lists, links, images, bold/italic, code blocks, and tables.",
            IconResourceName = "OutSystems.Extension.Markitdown.resources.Markitdown_icon.png"
        )]
        void ConvertHtmlToMarkdown(
            [OSParameterAttribute(Description = "The HTML content to convert.")]
            string htmlContent,

            [OSParameterAttribute(Description = "The conversion result including Markdown content, metadata, and status.")]
            out ConversionResult conversionResult
        );
    }
}
