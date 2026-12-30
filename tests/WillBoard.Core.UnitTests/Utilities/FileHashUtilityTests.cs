using System.IO;
using WillBoard.Core.Interfaces;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class FileHashUtilityTests
    {
        [Fact]
        public void GetMd5_ReturnsHashOfWholeFile()
        {
            var fileUpload = new ByteArrayFileUpload("a.txt", "abc"u8.ToArray());

            Assert.Equal("900150983cd24fb0d6963f7d28e17f72", FileHashUtility.SerializeMd5(FileHashUtility.GetMd5(fileUpload)));
        }

        [Theory]
        [InlineData(new byte[0], "")]
        [InlineData(new byte[] { 0x00, 0x0a, 0xff }, "000aff")]
        public void SerializeMd5_ReturnsLowercaseHexWithoutSeparators(byte[] value, string expected)
        {
            Assert.Equal(expected, FileHashUtility.SerializeMd5(value));
        }

        private class ByteArrayFileUpload : IFileUpload
        {
            private readonly byte[] _fileByteArray;

            public string FileName { get; }
            public long FileSize => _fileByteArray.Length;

            public ByteArrayFileUpload(string fileName, byte[] fileByteArray)
            {
                FileName = fileName;
                _fileByteArray = fileByteArray;
            }

            public Stream OpenReadStream()
            {
                return new MemoryStream(_fileByteArray);
            }
        }
    }
}
