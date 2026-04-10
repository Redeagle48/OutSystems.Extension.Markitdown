using System.Diagnostics;
using System.Text;
using ElBruno.MarkItDotNet;
using ElBruno.MarkItDotNet.Excel;
using ElBruno.MarkItDotNet.PowerPoint;

namespace OutSystems.Extension.Markitdown
{
    /// <summary>
    /// Implementation of <see cref="IMarkitdownExtension"/> that converts files and content
    /// to Markdown using the MarkItDotNet library with Excel and PowerPoint plugin support.
    /// </summary>
    public class MarkitdownExtension : IMarkitdownExtension
    {
        // 5 MB — leaves headroom under the 5.5 MB ODC payload limit for encoding overhead.
        private const int MaxFileSizeBytes = 5 * 1024 * 1024;

        // 2 MB for HTML strings (UTF-8 byte count, not char count).
        private const int MaxHtmlSizeBytes = 2 * 1024 * 1024;

        // Per-conversion timeout. ODC Lambda max action timeout is ~95 s; 30 s is conservative.
        private static readonly TimeSpan ConversionTimeout = TimeSpan.FromSeconds(30);

        // Explicit allowlist — defense-in-depth against the upstream library accepting unexpected
        // extensions if new converters are added in future patch releases.
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".docx", ".xlsx", ".xlsm", ".pptx",
            ".html", ".htm", ".csv", ".tsv", ".json",
            ".xml", ".yaml", ".yml", ".rtf", ".txt"
        };

        // MarkdownService is stateless after construction (holds only a ConverterRegistry of
        // stateless converters). A single shared instance avoids re-registering 11 converters
        // on every action invocation. LazyThreadSafetyMode.ExecutionAndPublication (the default)
        // ensures safe concurrent initialization across parallel Lambda cold-start invocations.
        private static readonly Lazy<MarkdownService> _service = new(CreateService);

        /// <summary>
        /// Creates and configures a <see cref="MarkdownService"/> with all built-in converters
        /// plus Excel and PowerPoint plugins registered.
        /// </summary>
        private static MarkdownService CreateService()
        {
            var registry = new ConverterRegistry();

            // Built-in converters (PDF, DOCX, HTML, CSV, JSON, XML, YAML, RTF, TXT)
            registry.Register(new ElBruno.MarkItDotNet.Converters.PdfConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.DocxConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.HtmlConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.CsvConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.JsonConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.XmlConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.YamlConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.RtfConverter());
            registry.Register(new ElBruno.MarkItDotNet.Converters.PlainTextConverter());

            // Satellite plugins for Excel and PowerPoint
            registry.RegisterPlugin(new ExcelPlugin());
            registry.RegisterPlugin(new PowerPointPlugin());

            return new MarkdownService(registry);
        }

        /// <summary>
        /// Normalizes a file extension to include the leading dot and be lowercase.
        /// </summary>
        private static string NormalizeExtension(string fileExtension)
        {
            var ext = fileExtension.Trim().ToLowerInvariant();
            if (!ext.StartsWith('.'))
                ext = "." + ext;
            return ext;
        }

        /// <summary>
        /// Maps a library <see cref="ElBruno.MarkItDotNet.ConversionResult"/> to the ODC
        /// <see cref="ConversionResult"/> structure, extracting metadata fields.
        /// </summary>
        private static ConversionResult MapResult(ElBruno.MarkItDotNet.ConversionResult libResult, long elapsedMs)
        {
            return new ConversionResult
            {
                Markdown = libResult.Markdown ?? string.Empty,
                SourceFormat = libResult.SourceFormat ?? string.Empty,
                Success = libResult.Success,
                ErrorMessage = libResult.ErrorMessage ?? string.Empty,
                WordCount = libResult.Metadata?.WordCount ?? 0,
                PageCount = libResult.Metadata?.PageCount ?? 0,
                ProcessingTimeMs = elapsedMs
            };
        }

        /// <inheritdoc />
        public void ConvertToMarkdown(byte[] fileContent, string fileExtension, out ConversionResult conversionResult)
        {
            conversionResult = new ConversionResult();

            if (fileContent is null)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "File content must not be null.";
                return;
            }

            if (fileExtension is null)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "File extension must not be null.";
                return;
            }

            if (string.IsNullOrWhiteSpace(fileExtension))
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "File extension must not be empty.";
                return;
            }

            if (fileContent.Length == 0)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "File content must not be empty.";
                return;
            }

            if (fileContent.Length > MaxFileSizeBytes)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = $"File size exceeds the maximum allowed size of {MaxFileSizeBytes / (1024 * 1024)} MB.";
                return;
            }

            var ext = NormalizeExtension(fileExtension);

            if (!AllowedExtensions.Contains(ext))
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = $"Unsupported file extension '{ext}'. Supported extensions: {string.Join(", ", AllowedExtensions)}.";
                return;
            }

            try
            {
                var sw = Stopwatch.StartNew();

                // writable: false prevents the library from modifying the caller's buffer.
                using var stream = new MemoryStream(fileContent, writable: false);

                // ODC [OSAction] methods must be synchronous. GetAwaiter().GetResult() is safe here
                // because ODC External Libraries run on ASP.NET Core (Kestrel), which has no
                // SynchronizationContext, eliminating the classic sync-over-async deadlock risk.
                using var cts = new CancellationTokenSource(ConversionTimeout);
                var libResult = _service.Value.ConvertAsync(stream, ext, cts.Token)
                    .GetAwaiter().GetResult();

                sw.Stop();
                conversionResult = MapResult(libResult, sw.ElapsedMilliseconds);
            }
            catch (OperationCanceledException)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "Conversion timed out. The file may be too complex or large to process.";
            }
            catch (Exception)
            {
                // ex.Message is intentionally not surfaced to avoid leaking internal paths or
                // library implementation details. Diagnostics should be collected server-side via logging.
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "Conversion failed. Please verify the file format and content.";
            }
        }

        /// <inheritdoc />
        public void ConvertUrlToMarkdown(string url, out ConversionResult conversionResult)
        {
            conversionResult = new ConversionResult();
            conversionResult.SourceFormat = "url";

            if (url is null)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "URL must not be null.";
                return;
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "URL must not be empty.";
                return;
            }

            // Enforce HTTP/HTTPS only to prevent SSRF via file://, ftp://, gopher://, etc.
            // DNS-rebinding / RFC-1918 SSRF is further mitigated by the upstream library's built-in
            // host validation, but this application-layer check is defense-in-depth.
            if (!Uri.TryCreate(url, UriKind.Absolute, out var parsedUri) ||
                (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps))
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "Only HTTP and HTTPS URLs are supported.";
                return;
            }

            try
            {
                var sw = Stopwatch.StartNew();

                // Known constraint: the upstream library creates a new HttpClient internally per call.
                // Under high URL-conversion throughput this can cause socket exhaustion.
                // Mitigation: apply rate limiting at the ODC application layer for high-volume use cases.
                // ODC sync constraint applies here too — safe on Kestrel (no SynchronizationContext).
                using var cts = new CancellationTokenSource(ConversionTimeout);
                var libResult = _service.Value.ConvertUrlAsync(url, cts.Token)
                    .GetAwaiter().GetResult();

                sw.Stop();
                conversionResult = MapResult(libResult, sw.ElapsedMilliseconds);
                conversionResult.SourceFormat = "url";
            }
            catch (OperationCanceledException)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "URL conversion timed out. The page may be too large or slow to respond.";
                conversionResult.SourceFormat = "url";
            }
            catch (Exception)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "URL conversion failed. Please verify the URL is accessible.";
                conversionResult.SourceFormat = "url";
            }
        }

        /// <inheritdoc />
        public void ConvertPdfToMarkdown(byte[] fileContent, out ConversionResult conversionResult)
        {
            ConvertToMarkdown(fileContent, ".pdf", out conversionResult);
        }

        /// <inheritdoc />
        public void ConvertDocxToMarkdown(byte[] fileContent, out ConversionResult conversionResult)
        {
            ConvertToMarkdown(fileContent, ".docx", out conversionResult);
        }

        /// <inheritdoc />
        public void ConvertHtmlToMarkdown(string htmlContent, out ConversionResult conversionResult)
        {
            conversionResult = new ConversionResult();

            if (htmlContent is null)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "HTML content must not be null.";
                return;
            }

            var byteCount = Encoding.UTF8.GetByteCount(htmlContent);
            if (byteCount > MaxHtmlSizeBytes)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = $"HTML content exceeds the maximum allowed size of {MaxHtmlSizeBytes / (1024 * 1024)} MB.";
                return;
            }

            try
            {
                var sw = Stopwatch.StartNew();

                byte[] htmlBytes = Encoding.UTF8.GetBytes(htmlContent);
                using var stream = new MemoryStream(htmlBytes, writable: false);

                // ODC sync constraint; safe on Kestrel — see ConvertToMarkdown for details.
                using var cts = new CancellationTokenSource(ConversionTimeout);
                var libResult = _service.Value.ConvertAsync(stream, ".html", cts.Token)
                    .GetAwaiter().GetResult();

                sw.Stop();
                conversionResult = MapResult(libResult, sw.ElapsedMilliseconds);
            }
            catch (OperationCanceledException)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "HTML conversion timed out.";
                conversionResult.SourceFormat = ".html";
            }
            catch (Exception)
            {
                conversionResult.Success = false;
                conversionResult.ErrorMessage = "HTML conversion failed. Please verify the HTML content.";
                conversionResult.SourceFormat = ".html";
            }
        }
    }
}
