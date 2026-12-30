using System;
using System.IO;
using WillBoard.Core.Interfaces;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class FileMimeTypeUtilityTests
    {
        private const string UnknownMimeType = "application/octet-stream";

        [Theory]
        [InlineData("424D", "a.bmp", "image/bmp")]
        [InlineData("474946383761", "a.gif", "image/gif")]
        [InlineData("474946383961", "a.gif", "image/gif")]
        [InlineData("FFD8FFDB", "a.jpg", "image/jpeg")]
        [InlineData("FFD8FFE000104A4649460001", "a.jpg", "image/jpeg")]
        [InlineData("FFD8FFE000104A4649460001", "a.jpeg", "image/jpeg")]
        [InlineData("89504E470D0A1A0A", "a.png", "image/png")]
        [InlineData("524946462400000057454250", "a.webp", "image/webp")]
        [InlineData("255044462D", "a.pdf", "application/pdf")]
        [InlineData("4D546864", "a.mid", "audio/midi")]
        [InlineData("4D546864", "a.midi", "audio/midi")]
        [InlineData("FFFB", "a.mp3", "audio/mpeg")]
        [InlineData("FFFA", "a.mp3", "audio/mpeg")]
        [InlineData("FFF3", "a.mp3", "audio/mpeg")]
        [InlineData("FFF2", "a.mp3", "audio/mpeg")]
        [InlineData("FFE3", "a.mp3", "audio/mpeg")]
        [InlineData("FFE2", "a.mp3", "audio/mpeg")]
        [InlineData("494433", "a.mp3", "audio/mpeg")]
        [InlineData("664C6143", "a.flac", "audio/flac")]
        [InlineData("524946462400000057415645", "a.wav", "audio/wav")]
        [InlineData("4F676753", "a.ogg", "audio/ogg")]
        [InlineData("4F676753", "a.oga", "audio/ogg")]
        [InlineData("1A45DFA3", "a.webm", "video/webm")]
        [InlineData("00000018667479706D703432", "a.mp4", "video/mp4")]
        [InlineData("000000186674797069736F6D", "a.mp4", "video/mp4")]
        [InlineData("000000186674797069736F36", "a.mp4", "video/mp4")]
        [InlineData("000000186674797061766331", "a.mp4", "video/mp4")]
        public void GetMimeType_SignatureOfExtension_ReturnsMimeType(string signature, string fileName, string expected)
        {
            Assert.Equal(expected, FileMimeTypeUtility.GetMimeType(CreateFileByteArray(signature), fileName));
        }

        [Theory]
        [InlineData("474946383861", "a.gif")]
        [InlineData("FFD800", "a.jpg")]
        [InlineData("89504E470D0A1A00", "a.png")]
        [InlineData("2550444600", "a.pdf")]
        [InlineData("FFFD", "a.mp3")]
        [InlineData("000000186674797068656963", "a.mp4")]
        [InlineData("00000018667479704D534E56", "a.mp4")]
        [InlineData("000000186674797064617368", "a.mp4")]
        [InlineData("4F675053", "a.ogg")]
        [InlineData("52494646240057454250", "a.webp")]
        [InlineData("524946462400000057415645", "a.webp")]
        [InlineData("524946462400000057454250", "a.wav")]
        public void GetMimeType_InvalidSignature_ReturnsUnknown(string signature, string fileName)
        {
            Assert.Equal(UnknownMimeType, FileMimeTypeUtility.GetMimeType(CreateFileByteArray(signature), fileName));
        }

        [Theory]
        [InlineData("a.PNG")]
        [InlineData("a.jpg.png")]
        [InlineData(".png")]
        public void GetMimeType_UsesLastExtensionIgnoringCase(string fileName)
        {
            Assert.Equal("image/png", FileMimeTypeUtility.GetMimeType(CreateFileByteArray("89504E470D0A1A0A"), fileName));
        }

        [Theory]
        [InlineData("a.jpg")]
        [InlineData("a.png.exe")]
        [InlineData("a.svg")]
        [InlineData("a.")]
        [InlineData("png")]
        [InlineData("")]
        [InlineData(null)]
        public void GetMimeType_ExtensionNotMatchingSignature_ReturnsUnknown(string? fileName)
        {
            Assert.Equal(UnknownMimeType, FileMimeTypeUtility.GetMimeType(CreateFileByteArray("89504E470D0A1A0A"), fileName));
        }

        [Theory]
        [InlineData("a.bmp")]
        [InlineData("a.gif")]
        [InlineData("a.jpg")]
        [InlineData("a.jpeg")]
        [InlineData("a.png")]
        [InlineData("a.webp")]
        [InlineData("a.pdf")]
        [InlineData("a.mid")]
        [InlineData("a.midi")]
        [InlineData("a.mp3")]
        [InlineData("a.flac")]
        [InlineData("a.wav")]
        [InlineData("a.ogg")]
        [InlineData("a.oga")]
        [InlineData("a.webm")]
        [InlineData("a.mp4")]
        public void GetMimeType_HtmlNamedAsAnotherType_ReturnsUnknown(string fileName)
        {
            Assert.Equal(UnknownMimeType, FileMimeTypeUtility.GetMimeType(CreateFileByteArray("3C68746D6C3E"), fileName));
        }

        [Theory]
        [InlineData("89504E470D0A1A0A", "image/png")]
        [InlineData("8950", UnknownMimeType)]
        [InlineData("", UnknownMimeType)]
        public void GetMimeType_StreamShorterThanBuffer_IsRead(string content, string expected)
        {
            using (var stream = new MemoryStream(Convert.FromHexString(content)))
            {
                Assert.Equal(expected, FileMimeTypeUtility.GetMimeType(stream, "a.png"));
            }
        }

        [Fact]
        public void GetMimeType_StreamReturningSingleBytes_IsRead()
        {
            using (var stream = new SingleByteMemoryStream(CreateFileByteArray("89504E470D0A1A0A")))
            {
                Assert.Equal("image/png", FileMimeTypeUtility.GetMimeType(stream, "a.png"));
            }
        }

        [Theory]
        [InlineData("a.png", "image/png")]
        [InlineData("a.jpg", UnknownMimeType)]
        public void GetMimeType_FileUpload_UsesContentAndFileName(string fileName, string expected)
        {
            var fileUpload = new ByteArrayFileUpload(fileName, CreateFileByteArray("89504E470D0A1A0A"));

            Assert.Equal(expected, FileMimeTypeUtility.GetMimeType(fileUpload));
        }

        private static byte[] CreateFileByteArray(string signature)
        {
            var fileByteArray = new byte[128];
            Convert.FromHexString(signature).CopyTo(fileByteArray, 0);
            return fileByteArray;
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

        private class SingleByteMemoryStream : MemoryStream
        {
            public SingleByteMemoryStream(byte[] bufferByteArray) : base(bufferByteArray)
            {
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return base.Read(buffer, offset, Math.Min(count, 1));
            }
        }
    }
}
