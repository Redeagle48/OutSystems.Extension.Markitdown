using NUnit.Framework;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="MarkitdownExtension.ConvertDocxToMarkdown"/> action.
    /// Since creating valid DOCX binary content inline is complex (ZIP-based Open XML),
    /// these tests focus on error handling and null-input validation.
    /// Full DOCX conversion tests with real files are categorized as Integration tests.
    /// </summary>
    [TestFixture]
    public class MarkitdownConvertDocxToMarkdownTests
    {
        private readonly MarkitdownExtension _sut = new();

        #region Error Handling Tests

        [Test]
        public void ConvertDocxToMarkdown_NullInput_ReturnsError()
        {
            _sut.ConvertDocxToMarkdown(null!, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertDocxToMarkdown_EmptyBytes_ReturnsError()
        {
            _sut.ConvertDocxToMarkdown(Array.Empty<byte>(), out ConversionResult result);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void ConvertDocxToMarkdown_InvalidDocxBytes_ReturnsError()
        {
            byte[] invalidDocx = System.Text.Encoding.UTF8.GetBytes("This is not a DOCX");
            _sut.ConvertDocxToMarkdown(invalidDocx, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertDocxToMarkdown_OversizedContent_ReturnsError()
        {
            byte[] oversized = new byte[5 * 1024 * 1024 + 1];
            _sut.ConvertDocxToMarkdown(oversized, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("maximum allowed size"));
            });
        }

        #endregion
    }
}
