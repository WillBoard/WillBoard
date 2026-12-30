using System;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class FileNameUtilityTests
    {
        [Theory]
        [InlineData("a.png", "a")]
        [InlineData("a.tar.gz", "a.tar")]
        [InlineData("png", "png")]
        [InlineData(".png", "")]
        [InlineData("a.", "a")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void GetName_ReturnsPartBeforeLastDot(string? fileName, string expected)
        {
            Assert.Equal(expected, FileNameUtility.GetName(fileName));
        }

        [Theory]
        [InlineData("a.png", ".png")]
        [InlineData("a.PNG", ".PNG")]
        [InlineData("a.tar.gz", ".gz")]
        [InlineData("png", "")]
        [InlineData(".png", ".png")]
        [InlineData("a.", ".")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void GetExtension_ReturnsPartFromLastDot(string? fileName, string expected)
        {
            Assert.Equal(expected, FileNameUtility.GetExtension(fileName));
        }

        [Fact]
        public void GenerateName_StartsWithCreation()
        {
            Assert.Matches("^260102030405[0-9]{6}$", FileNameUtility.GenerateName(new DateTime(2026, 1, 2, 3, 4, 5)));
        }

        [Theory]
        [InlineData("a.PNG", "1.png")]
        [InlineData("a.tar.gz", "1.gz")]
        [InlineData("a", "1")]
        public void GenerateSourceName_KeepsLowercaseExtension(string fileName, string expected)
        {
            Assert.Equal(expected, FileNameUtility.GenerateSourceName("1", fileName));
        }

        [Fact]
        public void GeneratePreviewName_HasPngExtension()
        {
            Assert.Equal("1.png", FileNameUtility.GeneratePreviewName("1"));
        }
    }
}
