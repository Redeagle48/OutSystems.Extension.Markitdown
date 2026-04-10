using NUnit.Framework;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="MarkitdownExtension.ConvertUrlToMarkdown"/> action.
    /// Network-dependent tests are categorized as Integration tests.
    /// Unit tests focus on input validation and error handling.
    /// </summary>
    [TestFixture]
    public class MarkitdownConvertUrlToMarkdownTests
    {
        private readonly MarkitdownExtension _sut = new();

        #region Input Validation Tests

        [Test]
        public void ConvertUrlToMarkdown_NullUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown(null!, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
                Assert.That(result.SourceFormat, Is.EqualTo("url"));
            });
        }

        [Test]
        public void ConvertUrlToMarkdown_EmptyUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown("", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("empty"));
            });
        }

        [Test]
        public void ConvertUrlToMarkdown_WhitespaceUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown("   ", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertUrlToMarkdown_RelativeUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown("not-a-valid-url", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
                Assert.That(result.SourceFormat, Is.EqualTo("url"));
            });
        }

        [Test]
        public void ConvertUrlToMarkdown_FileSchemeUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown("file:///etc/passwd", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("HTTP and HTTPS"));
                Assert.That(result.SourceFormat, Is.EqualTo("url"));
            });
        }

        [Test]
        public void ConvertUrlToMarkdown_FtpSchemeUrl_ReturnsError()
        {
            _sut.ConvertUrlToMarkdown("ftp://files.example.com/data.txt", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("HTTP and HTTPS"));
            });
        }

        #endregion

        #region Integration Tests (require network access)

        [Test]
        [Category("Integration")]
        public void ConvertUrlToMarkdown_RealUrl_ReturnsMarkdown()
        {
            _sut.ConvertUrlToMarkdown("https://example.com", out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Is.Not.Empty);
                Assert.That(result.SourceFormat, Is.EqualTo("url"));
                Assert.That(result.ProcessingTimeMs, Is.GreaterThanOrEqualTo(0));
            });
        }

        #endregion
    }
}
