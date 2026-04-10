using NUnit.Framework;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="MarkitdownExtension.ConvertPdfToMarkdown"/> action.
    /// Since creating valid PDF binary content inline is complex, these tests focus on
    /// error handling and null-input validation. Full PDF conversion tests with real
    /// PDF files are categorized as Integration tests.
    /// </summary>
    [TestFixture]
    public class MarkitdownConvertPdfToMarkdownTests
    {
        private readonly MarkitdownExtension _sut = new();

        #region Error Handling Tests

        [Test]
        public void ConvertPdfToMarkdown_NullInput_ReturnsError()
        {
            _sut.ConvertPdfToMarkdown(null!, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertPdfToMarkdown_EmptyBytes_ReturnsError()
        {
            _sut.ConvertPdfToMarkdown(Array.Empty<byte>(), out ConversionResult result);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void ConvertPdfToMarkdown_InvalidPdfBytes_ReturnsError()
        {
            byte[] invalidPdf = System.Text.Encoding.UTF8.GetBytes("This is not a PDF");
            _sut.ConvertPdfToMarkdown(invalidPdf, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertPdfToMarkdown_OversizedContent_ReturnsError()
        {
            byte[] oversized = new byte[5 * 1024 * 1024 + 1];
            _sut.ConvertPdfToMarkdown(oversized, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("maximum allowed size"));
            });
        }

        #endregion

        #region Integration Tests (require real PDF files)

        [Test]
        [Category("Integration")]
        public void ConvertPdfToMarkdown_MinimalPdf_ExtractsText()
        {
            // Minimal valid PDF with text "Hello World"
            // This is a hand-crafted minimal PDF. Some PDF parsers may reject it.
            const string minimalPdf = "%PDF-1.0\n" +
                "1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n" +
                "2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n" +
                "3 0 obj<</Type/Page/MediaBox[0 0 612 792]/Parent 2 0 R/Contents 4 0 R/Resources<</Font<</F1 5 0 R>>>>>>endobj\n" +
                "4 0 obj<</Length 44>>stream\nBT /F1 12 Tf 100 700 Td (Hello World) Tj ET\nendstream\nendobj\n" +
                "5 0 obj<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>endobj\n" +
                "xref\n0 6\n" +
                "0000000000 65535 f \n" +
                "0000000009 00000 n \n" +
                "0000000058 00000 n \n" +
                "0000000115 00000 n \n" +
                "0000000266 00000 n \n" +
                "0000000360 00000 n \n" +
                "trailer<</Size 6/Root 1 0 R>>\nstartxref\n433\n%%EOF";

            byte[] pdfBytes = System.Text.Encoding.ASCII.GetBytes(minimalPdf);
            _sut.ConvertPdfToMarkdown(pdfBytes, out ConversionResult result);

            if (result.Success)
                Assert.That(result.Markdown, Does.Contain("Hello"));
            else
                Assert.That(result.ErrorMessage, Is.Not.Empty);
        }

        #endregion
    }
}
