using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class FileSizeUtilityTests
    {
        [Theory]
        [InlineData(0L, "0.00 B")]
        [InlineData(1L, "1.00 B")]
        [InlineData(1023L, "1023.00 B")]
        [InlineData(1024L, "1.00 KiB")]
        [InlineData(1536L, "1.50 KiB")]
        [InlineData(1L << 20, "1.00 MiB")]
        [InlineData(1L << 30, "1.00 GiB")]
        [InlineData(1L << 40, "1.00 TiB")]
        [InlineData(1L << 50, "1.00 PiB")]
        [InlineData(1L << 60, "1.00 EiB")]
        [InlineData(long.MaxValue, "8.00 EiB")]
        public void Format_UsesLargestFittingUnit(long value, string expected)
        {
            Assert.Equal(expected, FileSizeUtility.Format(value));
        }

        [Theory]
        [InlineData(-1L, "-1.00 B")]
        [InlineData(-1536L, "-1.50 KiB")]
        public void Format_NegativeValue_KeepsSign(long value, string expected)
        {
            Assert.Equal(expected, FileSizeUtility.Format(value));
        }
    }
}
