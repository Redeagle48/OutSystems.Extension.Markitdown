using NUnit.Framework;
using System.Text;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="MarkitdownExtension.ConvertToMarkdown"/> action,
    /// which routes conversion by file extension. Covers text-based formats
    /// (HTML, CSV, TSV, JSON, XML, YAML, RTF, TXT) using inline test data.
    /// Binary formats (PDF, DOCX, XLSX, PPTX) are covered in integration tests.
    /// </summary>
    [TestFixture]
    public class MarkitdownConvertToMarkdownTests
    {
        private readonly MarkitdownExtension _sut = new();

        #region Helper Methods

        private ConversionResult ConvertText(string text, string extension)
        {
            byte[] content = Encoding.UTF8.GetBytes(text);
            _sut.ConvertToMarkdown(content, extension, out ConversionResult result);
            return result;
        }

        #endregion

        #region Extension Normalization Tests

        [TestCase(".txt")]
        [TestCase("txt")]
        [TestCase(".TXT")]
        [TestCase("TXT")]
        public void ConvertToMarkdown_ExtensionNormalization_HandlesAllFormats(string extension)
        {
            var result = ConvertText("Hello world", extension);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Hello world"));
            });
        }

        [Test]
        public void ConvertToMarkdown_EmptyExtension_ReturnsError()
        {
            byte[] content = Encoding.UTF8.GetBytes("test");
            _sut.ConvertToMarkdown(content, "", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertToMarkdown_WhitespaceExtension_ReturnsError()
        {
            byte[] content = Encoding.UTF8.GetBytes("test");
            _sut.ConvertToMarkdown(content, "   ", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertToMarkdown_NullFileContent_ReturnsError()
        {
            _sut.ConvertToMarkdown(null!, ".txt", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertToMarkdown_NullExtension_ReturnsError()
        {
            byte[] content = Encoding.UTF8.GetBytes("test");
            _sut.ConvertToMarkdown(content, null!, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        #endregion

        #region Input Validation Tests

        [Test]
        public void ConvertToMarkdown_EmptyFileContent_ReturnsError()
        {
            _sut.ConvertToMarkdown(Array.Empty<byte>(), ".txt", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertToMarkdown_FileTooLarge_ReturnsError()
        {
            // 5 MB + 1 byte exceeds the limit
            byte[] oversized = new byte[5 * 1024 * 1024 + 1];
            _sut.ConvertToMarkdown(oversized, ".txt", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("maximum allowed size"));
            });
        }

        [Test]
        public void ConvertToMarkdown_DisallowedExtension_ReturnsError()
        {
            var result = ConvertText("binary data", ".xyz");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("Unsupported file extension"));
            });
        }

        #endregion

        #region Plain Text Conversion Tests

        [Test]
        public void ConvertToMarkdown_PlainText_ReturnsContent()
        {
            var result = ConvertText("Hello, this is a plain text document.", ".txt");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Hello, this is a plain text document."));
                Assert.That(result.ErrorMessage, Is.Empty);
                Assert.That(result.ProcessingTimeMs, Is.GreaterThanOrEqualTo(0));
            });
        }

        #endregion

        #region CSV/TSV Conversion Tests

        [Test]
        public void ConvertToMarkdown_Csv_ReturnsMarkdownTable()
        {
            const string csv = "Name,Age,City\nAlice,30,London\nBob,25,Paris";
            var result = ConvertText(csv, ".csv");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Name"));
                Assert.That(result.Markdown, Does.Contain("Alice"));
                Assert.That(result.Markdown, Does.Contain("|"));
            });
        }

        [Test]
        public void ConvertToMarkdown_Tsv_ReturnsMarkdownTable()
        {
            const string tsv = "Name\tAge\tCity\nAlice\t30\tLondon\nBob\t25\tParis";
            var result = ConvertText(tsv, ".tsv");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Name"));
                Assert.That(result.Markdown, Does.Contain("|"));
            });
        }

        #endregion

        #region JSON Conversion Tests

        [Test]
        public void ConvertToMarkdown_Json_ReturnsFencedCodeBlock()
        {
            const string json = "{\"name\": \"OutSystems\", \"type\": \"platform\"}";
            var result = ConvertText(json, ".json");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("```"));
                Assert.That(result.Markdown, Does.Contain("OutSystems"));
            });
        }

        #endregion

        #region XML Conversion Tests

        [Test]
        public void ConvertToMarkdown_Xml_ReturnsFencedCodeBlock()
        {
            const string xml = "<?xml version=\"1.0\"?><root><item>Hello</item></root>";
            var result = ConvertText(xml, ".xml");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("```"));
                Assert.That(result.Markdown, Does.Contain("Hello"));
            });
        }

        #endregion

        #region YAML Conversion Tests

        [TestCase(".yaml")]
        [TestCase(".yml")]
        public void ConvertToMarkdown_Yaml_ReturnsFencedCodeBlock(string extension)
        {
            const string yaml = "name: OutSystems\ntype: platform\nversion: 1.0";
            var result = ConvertText(yaml, extension);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("```"));
                Assert.That(result.Markdown, Does.Contain("OutSystems"));
            });
        }

        #endregion

        #region RTF Conversion Tests

        [Test]
        public void ConvertToMarkdown_Rtf_ConvertsToMarkdown()
        {
            const string rtf = @"{\rtf1\ansi{\fonttbl\f0\fswiss Helvetica;}\f0\pard Hello from RTF!\par}";
            var result = ConvertText(rtf, ".rtf");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Hello from RTF!"));
            });
        }

        #endregion

        #region Plugin Routing Tests (XLSX, PPTX)

        [Test]
        public void ConvertToMarkdown_XlsxExtension_IsRecognized()
        {
            // Verifies the XLSX extension is routed to the ExcelPlugin converter,
            // not rejected as unsupported. Invalid bytes will cause a conversion error,
            // but the error must not be "Unsupported file extension".
            var result = ConvertText("not valid xlsx content", ".xlsx");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Not.Contain("Unsupported file extension"));
            });
        }

        [Test]
        public void ConvertToMarkdown_PptxExtension_IsRecognized()
        {
            // Verifies the PPTX extension is routed to the PowerPointPlugin converter,
            // not rejected as unsupported.
            var result = ConvertText("not valid pptx content", ".pptx");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Not.Contain("Unsupported file extension"));
            });
        }

        [Test]
        public void ConvertToMarkdown_XlsmExtension_IsRecognized()
        {
            var result = ConvertText("not valid xlsm content", ".xlsm");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Not.Contain("Unsupported file extension"));
            });
        }

        #endregion

        #region Metadata Tests

        [Test]
        public void ConvertToMarkdown_SuccessfulConversion_PopulatesProcessingTime()
        {
            var result = ConvertText("Some text content for timing.", ".txt");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ProcessingTimeMs, Is.GreaterThanOrEqualTo(0));
            });
        }

        [Test]
        public void ConvertToMarkdown_SuccessfulConversion_PopulatesSourceFormat()
        {
            var result = ConvertText("test", ".txt");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.SourceFormat, Is.Not.Empty);
            });
        }

        #endregion
    }
}
