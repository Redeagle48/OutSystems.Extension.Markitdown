using NUnit.Framework;

namespace OutSystems.Extension.Markitdown.Tests
{
    /// <summary>
    /// Tests for the <see cref="ConversionResult"/> struct to verify correct default
    /// initialization and field behavior.
    /// </summary>
    [TestFixture]
    public class MarkitdownConversionResultTests
    {
        #region Default Initialization Tests

        [Test]
        public void ConversionResult_DefaultConstructor_InitializesAllFieldsToDefaults()
        {
            var result = new ConversionResult();

            Assert.Multiple(() =>
            {
                Assert.That(result.Markdown, Is.EqualTo(string.Empty));
                Assert.That(result.SourceFormat, Is.EqualTo(string.Empty));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(string.Empty));
                Assert.That(result.WordCount, Is.EqualTo(0));
                Assert.That(result.PageCount, Is.EqualTo(0));
                Assert.That(result.ProcessingTimeMs, Is.EqualTo(0L));
            });
        }

        [Test]
        public void ConversionResult_FieldAssignment_RoundTripsCorrectly()
        {
            var result = new ConversionResult
            {
                Markdown = "# Title",
                SourceFormat = ".pdf",
                Success = true,
                ErrorMessage = "",
                WordCount = 42,
                PageCount = 3,
                ProcessingTimeMs = 150
            };

            Assert.Multiple(() =>
            {
                Assert.That(result.Markdown, Is.EqualTo("# Title"));
                Assert.That(result.SourceFormat, Is.EqualTo(".pdf"));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Empty);
                Assert.That(result.WordCount, Is.EqualTo(42));
                Assert.That(result.PageCount, Is.EqualTo(3));
                Assert.That(result.ProcessingTimeMs, Is.EqualTo(150L));
            });
        }

        #endregion
    }
}
