using System;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class NetworkByteOrderUtilityTests
    {
        [Fact]
        public void UInt16_IsBigEndian()
        {
            var bufferByteArray = new byte[2];

            NetworkByteOrderUtility.WriteUInt16(bufferByteArray, 0x0102);

            Assert.Equal(new byte[] { 0x01, 0x02 }, bufferByteArray);
            Assert.Equal((ushort)0x0102, NetworkByteOrderUtility.ReadUInt16(bufferByteArray));
        }

        [Fact]
        public void UInt32_IsBigEndian()
        {
            var bufferByteArray = new byte[4];

            NetworkByteOrderUtility.WriteUInt32(bufferByteArray, 0x01020304u);

            Assert.Equal(new byte[] { 0x01, 0x02, 0x03, 0x04 }, bufferByteArray);
            Assert.Equal(0x01020304u, NetworkByteOrderUtility.ReadUInt32(bufferByteArray));
        }

        [Fact]
        public void UInt64_IsBigEndian()
        {
            var bufferByteArray = new byte[8];

            NetworkByteOrderUtility.WriteUInt64(bufferByteArray, 0x0102030405060708ul);

            Assert.Equal(Convert.FromHexString("0102030405060708"), bufferByteArray);
            Assert.Equal(0x0102030405060708ul, NetworkByteOrderUtility.ReadUInt64(bufferByteArray));
        }

        [Fact]
        public void UInt128_IsBigEndian()
        {
            var value = new UInt128(0x0102030405060708ul, 0x090a0b0c0d0e0f10ul);
            var bufferByteArray = new byte[16];

            NetworkByteOrderUtility.WriteUInt128(bufferByteArray, value);

            Assert.Equal(Convert.FromHexString("0102030405060708090a0b0c0d0e0f10"), bufferByteArray);
            Assert.Equal(value, NetworkByteOrderUtility.ReadUInt128(bufferByteArray));
        }

        [Fact]
        public void Uuid_KeepsOrderOfTextForm()
        {
            var value = Guid.Parse("00112233-4455-6677-8899-aabbccddeeff");
            var bufferByteArray = new byte[16];

            NetworkByteOrderUtility.WriteUuid(bufferByteArray, value);

            Assert.Equal(Convert.FromHexString("00112233445566778899aabbccddeeff"), bufferByteArray);
            Assert.Equal(value, NetworkByteOrderUtility.ReadUuid(bufferByteArray));
        }
    }
}
