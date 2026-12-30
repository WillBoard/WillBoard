using System;
using System.Globalization;
using System.Net;
using WillBoard.Core.Enums;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class IpConversionUtilityTests
    {
        [Theory]
        [InlineData("0.0.0.0", 0u)]
        [InlineData("1.2.3.4", 16909060u)]
        [InlineData("192.168.1.130", 3232235906u)]
        [InlineData("255.255.255.255", 4294967295u)]
        public void IpVersion4_ConvertsInBothDirections(string address, uint number)
        {
            var ipAddress = IPAddress.Parse(address);

            Assert.Equal(number, IpConversionUtility.IpVersion4AddressToIpVersion4Number(ipAddress));
            Assert.Equal(ipAddress, IpConversionUtility.IpVersion4NumberToIpVersion4Address(number));
            Assert.Equal(address, IpConversionUtility.IpVersion4NumberToIpVersion4AddressString(number));
        }

        [Theory]
        [InlineData("::", "00000000000000000000000000000000")]
        [InlineData("::1", "00000000000000000000000000000001")]
        [InlineData("2001:db8:85a3:8d3:1319:8a2e:370:7344", "20010db885a308d313198a2e03707344")]
        [InlineData("ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff", "ffffffffffffffffffffffffffffffff")]
        public void IpVersion6_ConvertsInBothDirections(string address, string hexadecimalNumber)
        {
            var ipAddress = IPAddress.Parse(address);
            var number = ParseHexadecimal(hexadecimalNumber);

            Assert.Equal(number, IpConversionUtility.IpVersion6AddressToIpVersion6Number(ipAddress));
            Assert.Equal(ipAddress, IpConversionUtility.IpVersion6NumberToIpVersion6Address(number));
        }

        [Theory]
        [InlineData("00000000000000000000000000000001", true, "0:0:0:0:0:0:0:1")]
        [InlineData("00000000000000000000000000000001", false, "0000:0000:0000:0000:0000:0000:0000:0001")]
        [InlineData("20010db885a308d313198a2e03707344", true, "2001:DB8:85A3:8D3:1319:8A2E:370:7344")]
        [InlineData("20010db885a308d313198a2e03707344", false, "2001:0DB8:85A3:08D3:1319:8A2E:0370:7344")]
        [InlineData("ffffffffffffffffffffffffffffffff", true, "FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF")]
        public void IpVersion6NumberToIpVersion6AddressString_FormatsLeadingZeros(string hexadecimalNumber, bool omitLeadingZeros, string expected)
        {
            var number = ParseHexadecimal(hexadecimalNumber);

            Assert.Equal(expected, IpConversionUtility.IpVersion6NumberToIpVersion6AddressString(number, omitLeadingZeros));
        }

        [Theory]
        [InlineData(IpVersion.IpVersion4, "1.2.3.4", "1.2.3.4")]
        [InlineData(IpVersion.IpVersion6, "::102:304", "0:0:0:0:0:0:102:304")]
        public void IpNumberToIpAddress_UsesIpVersion(IpVersion ipVersion, string expectedAddress, string expectedAddressString)
        {
            var number = (UInt128)16909060u;

            Assert.Equal(IPAddress.Parse(expectedAddress), IpConversionUtility.IpNumberToIpAddress(ipVersion, number));
            Assert.Equal(expectedAddressString, IpConversionUtility.IpNumberToIpAddressString(ipVersion, number));
        }

        [Fact]
        public void IpNumberToIpAddress_NoIpVersion_ReturnsPlaceholder()
        {
            Assert.Null(IpConversionUtility.IpNumberToIpAddress(IpVersion.None, UInt128.One));
            Assert.Equal("-", IpConversionUtility.IpNumberToIpAddressString(IpVersion.None, UInt128.One));
        }

        private static UInt128 ParseHexadecimal(string value)
        {
            return UInt128.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }
    }
}
