using OutSystems.ExternalLibraries.SDK;

namespace OutSystems.Extension.Markitdown
{
    /// <summary>
    /// Represents the outcome of a file-to-Markdown conversion, including the converted
    /// content, source format metadata, success/error status, and processing statistics.
    /// </summary>
    [OSStructure(Description = "Represents the outcome of a file-to-Markdown conversion.")]
    public struct ConversionResult
    {
        /// <summary>The converted Markdown content, or empty string on failure.</summary>
        [OSStructureField(
            Description = "The converted Markdown content, or empty string on failure.",
            DataType = OSDataType.Text,
            IsMandatory = false)]
        public string Markdown;

        /// <summary>The original file extension or source type (e.g., '.pdf', '.docx', 'url').</summary>
        [OSStructureField(
            Description = "The original file extension or source type (e.g., '.pdf', '.docx', 'url').",
            DataType = OSDataType.Text,
            IsMandatory = false)]
        public string SourceFormat;

        /// <summary>Whether the conversion completed successfully.</summary>
        [OSStructureField(
            Description = "Whether the conversion completed successfully.",
            DataType = OSDataType.Boolean,
            IsMandatory = false)]
        public bool Success;

        /// <summary>Error details on failure; empty string when conversion succeeds.</summary>
        [OSStructureField(
            Description = "Error details on failure; empty string when conversion succeeds.",
            DataType = OSDataType.Text,
            IsMandatory = false)]
        public string ErrorMessage;

        /// <summary>Word count of the resulting Markdown content (0 if unavailable).</summary>
        [OSStructureField(
            Description = "Word count of the resulting Markdown content (0 if unavailable).",
            DataType = OSDataType.Integer,
            IsMandatory = false,
            DefaultValue = "0")]
        public int WordCount;

        /// <summary>Page count of the source document (0 if unavailable or not applicable).</summary>
        [OSStructureField(
            Description = "Page count of the source document (0 if unavailable or not applicable).",
            DataType = OSDataType.Integer,
            IsMandatory = false,
            DefaultValue = "0")]
        public int PageCount;

        /// <summary>Processing time in milliseconds.</summary>
        [OSStructureField(
            Description = "Processing time in milliseconds.",
            DataType = OSDataType.LongInteger,
            IsMandatory = false,
            DefaultValue = "0")]
        public long ProcessingTimeMs;

        /// <summary>
        /// Creates a default ConversionResult with all fields initialized to safe defaults.
        /// </summary>
        public ConversionResult()
        {
            Markdown = string.Empty;
            SourceFormat = string.Empty;
            Success = false;
            ErrorMessage = string.Empty;
            WordCount = 0;
            PageCount = 0;
            ProcessingTimeMs = 0;
        }
    }
}
