using NUnit.Framework;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="MarkitdownExtension.ConvertHtmlToMarkdown"/> action.
    /// Validates HTML-to-Markdown conversion including headings, paragraphs, lists,
    /// links, bold/italic formatting, tables, and error handling.
    /// </summary>
    [TestFixture]
    public class MarkitdownConvertHtmlToMarkdownTests
    {
        private readonly MarkitdownExtension _sut = new();

        #region Helper Methods

        private ConversionResult ConvertHtml(string html)
        {
            _sut.ConvertHtmlToMarkdown(html, out ConversionResult result);
            return result;
        }

        #endregion

        #region Successful Conversion Tests

        [Test]
        public void ConvertHtmlToMarkdown_SimpleHeading_ProducesMarkdownHeading()
        {
            var result = ConvertHtml("<h1>Welcome</h1><p>This is a test.</p>");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Welcome"));
                Assert.That(result.Markdown, Does.Contain("#"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_BoldAndItalic_ProducesFormatting()
        {
            var result = ConvertHtml("<p><strong>Bold</strong> and <em>italic</em> text.</p>");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Bold"));
                Assert.That(result.Markdown, Does.Contain("italic"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_UnorderedList_ProducesMarkdownList()
        {
            var result = ConvertHtml("<ul><li>Item 1</li><li>Item 2</li><li>Item 3</li></ul>");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Item 1"));
                Assert.That(result.Markdown, Does.Contain("Item 2"));
                Assert.That(result.Markdown, Does.Contain("Item 3"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_Hyperlink_ProducesMarkdownLink()
        {
            var result = ConvertHtml("<p>Visit <a href=\"https://outsystems.com\">OutSystems</a></p>");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("OutSystems"));
                Assert.That(result.Markdown, Does.Contain("https://outsystems.com"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_Table_ProducesMarkdownTable()
        {
            const string html = @"
                <table>
                    <tr><th>Name</th><th>Age</th></tr>
                    <tr><td>Alice</td><td>30</td></tr>
                    <tr><td>Bob</td><td>25</td></tr>
                </table>";

            var result = ConvertHtml(html);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Name"));
                Assert.That(result.Markdown, Does.Contain("Alice"));
                Assert.That(result.Markdown, Does.Contain("|"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_FullDocument_HandlesDoctypeAndHead()
        {
            const string html = @"
                <!DOCTYPE html>
                <html>
                <head><title>Test</title></head>
                <body><h1>Title</h1><p>Content here.</p></body>
                </html>";

            var result = ConvertHtml(html);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Markdown, Does.Contain("Title"));
                Assert.That(result.Markdown, Does.Contain("Content here"));
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_EmptyHtml_Succeeds()
        {
            var result = ConvertHtml("");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Empty);
            });
        }

        #endregion

        #region Input Validation Tests

        [Test]
        public void ConvertHtmlToMarkdown_NullInput_ReturnsError()
        {
            _sut.ConvertHtmlToMarkdown(null!, out ConversionResult result);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertHtmlToMarkdown_OversizedContent_ReturnsError()
        {
            // 2 MB + 1 byte (single-byte ASCII chars, so byte count == char count)
            var oversized = new string('a', 2 * 1024 * 1024 + 1);
            var result = ConvertHtml(oversized);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("maximum allowed size"));
            });
        }

        #endregion

        #region Metadata Tests

        [Test]
        public void ConvertHtmlToMarkdown_Success_PopulatesMetadata()
        {
            var result = ConvertHtml("<p>Test paragraph for metadata.</p>");

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ProcessingTimeMs, Is.GreaterThanOrEqualTo(0));
                Assert.That(result.ErrorMessage, Is.Empty);
            });
        }

        #endregion
    }
}
