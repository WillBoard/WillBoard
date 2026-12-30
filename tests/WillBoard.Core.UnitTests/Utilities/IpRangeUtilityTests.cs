using System;
using System.Globalization;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class IpRangeUtilityTests
    {
        [Theory]
        [InlineData(0, 0u, 4294967295u)]
        [InlineData(1, 2147483648u, 4294967295u)]
        [InlineData(24, 3232235776u, 3232236031u)]
        [InlineData(31, 3232235906u, 3232235907u)]
        [InlineData(32, 3232235906u, 3232235906u)]
        public void IpVersion4NumberWithCidrToRange_ValidCidr_ReturnsFirstAndLastNumber(byte cidr, uint expectedStart, uint expectedEnd)
        {
            var rangeArray = IpRangeUtility.IpVersion4NumberWithCidrToRange(3232235906u, cidr);

            Assert.Equal(new uint[] { expectedStart, expectedEnd }, rangeArray);
        }

        [Theory]
        [InlineData(33)]
        [InlineData(255)]
        public void IpVersion4NumberWithCidrToRange_CidrAbove32_Throws(byte cidr)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IpRangeUtility.IpVersion4NumberWithCidrToRange(0u, cidr));
        }

        [Theory]
        [InlineData(0, "00000000000000000000000000000000", "ffffffffffffffffffffffffffffffff")]
        [InlineData(1, "00000000000000000000000000000000", "7fffffffffffffffffffffffffffffff")]
        [InlineData(32, "20010db8000000000000000000000000", "20010db8ffffffffffffffffffffffff")]
        [InlineData(64, "20010db885a308d30000000000000000", "20010db885a308d3ffffffffffffffff")]
        [InlineData(127, "20010db885a308d313198a2e03707344", "20010db885a308d313198a2e03707345")]
        [InlineData(128, "20010db885a308d313198a2e03707344", "20010db885a308d313198a2e03707344")]
        public void IpVersion6NumberWithCidrToRange_ValidCidr_ReturnsFirstAndLastNumber(byte cidr, string expectedStart, string expectedEnd)
        {
            var ipNumber = ParseHexadecimal("20010db885a308d313198a2e03707344");

            var rangeArray = IpRangeUtility.IpVersion6NumberWithCidrToRange(ipNumber, cidr);

            Assert.Equal(new UInt128[] { ParseHexadecimal(expectedStart), ParseHexadecimal(expectedEnd) }, rangeArray);
        }

        [Theory]
        [InlineData(129)]
        [InlineData(255)]
        public void IpVersion6NumberWithCidrToRange_CidrAbove128_Throws(byte cidr)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IpRangeUtility.IpVersion6NumberWithCidrToRange(UInt128.Zero, cidr));
        }

        private static UInt128 ParseHexadecimal(string value)
        {
            return UInt128.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }
    }
}
