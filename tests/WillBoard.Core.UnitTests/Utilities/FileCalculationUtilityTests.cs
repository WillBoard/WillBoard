using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class FileCalculationUtilityTests
    {
        [Theory]
        [InlineData(100, 50, 100, 50)]
        [InlineData(256, 256, 256, 256)]
        [InlineData(512, 256, 256, 128)]
        [InlineData(256, 512, 128, 256)]
        [InlineData(1920, 1080, 256, 144)]
        [InlineData(794, 794, 256, 256)]
        [InlineData(700, 933, 192, 256)]
        [InlineData(1000, 667, 256, 171)]
        [InlineData(10000, 1, 256, 1)]
        [InlineData(1, 10000, 1, 256)]
        public void CalculateFilePreviewDimensions_FitsMaximumAndKeepsAtLeastOnePixel(int width, int height, int expectedWidth, int expectedHeight)
        {
            FileCalculationUtility.CalculateFilePreviewDimensions(width, height, 256, 256, out int previewWidth, out int previewHeight);

            Assert.Equal(expectedWidth, previewWidth);
            Assert.Equal(expectedHeight, previewHeight);
        }

        [Theory]
        [InlineData(1000, 1000, 100, 100)]
        [InlineData(1000, 100, 200, 20)]
        [InlineData(1000, 500, 200, 100)]
        [InlineData(150, 200, 75, 100)]
        [InlineData(int.MaxValue, int.MaxValue, 100, 100)]
        public void CalculateFilePreviewDimensions_DifferentMaximumWidthAndHeight_FitsBoth(int width, int height, int expectedWidth, int expectedHeight)
        {
            FileCalculationUtility.CalculateFilePreviewDimensions(width, height, 200, 100, out int previewWidth, out int previewHeight);

            Assert.Equal(expectedWidth, previewWidth);
            Assert.Equal(expectedHeight, previewHeight);
        }
    }
}
