using System;
using System.IO;
using WillBoard.Core.Interfaces;

namespace WillBoard.Core.Utilities
{
    public static class FileMimeTypeUtility
    {
        public static string GetMimeType(IFileUpload file)
        {
            using (var stream = file.OpenReadStream())
            {
                return GetMimeType(stream, file.FileName);
            }
        }

        public static string GetMimeType(Stream stream, string fileName)
        {
            Span<byte> bufferByteSpan = stackalloc byte[128];

            stream.ReadAtLeast(bufferByteSpan, bufferByteSpan.Length, throwOnEndOfStream: false);

            return GetMimeType(bufferByteSpan, fileName);
        }

        public static string GetMimeType(ReadOnlySpan<byte> fileByteSpan, string fileName)
        {
            var mime = "application/octet-stream";

            var extension = FileNameUtility.GetExtension(fileName).TrimStart('.').ToLowerInvariant();

            if (extension == "bmp")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-image-type-pattern
                if (fileByteSpan[0] == 0x42 && fileByteSpan[1] == 0x4D)
                {
                    mime = "image/bmp";
                }
            }
            else if (extension == "gif")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-image-type-pattern
                if (fileByteSpan[0] == 0x47 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x38 && fileByteSpan[4] == 0x37 && fileByteSpan[5] == 0x61 ||
                    fileByteSpan[0] == 0x47 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x38 && fileByteSpan[4] == 0x39 && fileByteSpan[5] == 0x61)
                {
                    mime = "image/gif";
                }
            }
            else if (extension == "jpg" || extension == "jpeg")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-image-type-pattern
                if (fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF)
                {
                    mime = "image/jpeg";
                }
            }
            else if (extension == "png")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-image-type-pattern
                if (fileByteSpan[0] == 0x89 && fileByteSpan[1] == 0x50 && fileByteSpan[2] == 0x4E && fileByteSpan[3] == 0x47 && fileByteSpan[4] == 0x0D && fileByteSpan[5] == 0x0A && fileByteSpan[6] == 0x1A && fileByteSpan[7] == 0x0A)
                {
                    mime = "image/png";
                }
            }
            else if (extension == "webp")
            {
                // https://www.rfc-editor.org/rfc/rfc9649.html#name-webp-file-header
                if (fileByteSpan[0] == 0x52 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x46 && fileByteSpan[8] == 0x57 && fileByteSpan[9] == 0x45 && fileByteSpan[10] == 0x42 && fileByteSpan[11] == 0x50)
                {
                    mime = "image/webp";
                }
            }
            else if (extension == "pdf")
            {
                // https://mimesniff.spec.whatwg.org/#identifying-a-resource-with-an-unknown-mime-type
                if (fileByteSpan[0] == 0x25 && fileByteSpan[1] == 0x50 && fileByteSpan[2] == 0x44 && fileByteSpan[3] == 0x46 && fileByteSpan[4] == 0x2D)
                {
                    mime = "application/pdf";
                }
            }
            else if (extension == "mid" || extension == "midi")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-audio-or-video-type-pattern
                if (fileByteSpan[0] == 0x4D && fileByteSpan[1] == 0x54 && fileByteSpan[2] == 0x68 && fileByteSpan[3] == 0x64)
                {
                    mime = "audio/midi";
                }
            }
            else if (extension == "mp3")
            {
                // With ID3v2 tag.
                // https://mimesniff.spec.whatwg.org/#matching-an-audio-or-video-type-pattern
                if (fileByteSpan[0] == 0x49 && fileByteSpan[1] == 0x44 && fileByteSpan[2] == 0x33)
                {
                    mime = "audio/mpeg";
                }

                // Without ID3v2 tag.
                // https://mimesniff.spec.whatwg.org/#signature-for-mp3-without-id3
                if (fileByteSpan[0] == 0xFF && (fileByteSpan[1] & 0xE6) == 0xE2)
                {
                    mime = "audio/mpeg";
                }
            }
            else if (extension == "flac")
            {
                // https://www.rfc-editor.org/rfc/rfc9639.html#name-format-layout-overview
                if (fileByteSpan[0] == 0x66 && fileByteSpan[1] == 0x4C && fileByteSpan[2] == 0x61 && fileByteSpan[3] == 0x43)
                {
                    mime = "audio/flac";
                }
            }
            else if (extension == "wav")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-audio-or-video-type-pattern
                if (fileByteSpan[0] == 0x52 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x46 && fileByteSpan[8] == 0x57 && fileByteSpan[9] == 0x41 && fileByteSpan[10] == 0x56 && fileByteSpan[11] == 0x45)
                {
                    mime = "audio/wav";
                }
            }
            else if (extension == "ogg" || extension == "oga")
            {
                // https://mimesniff.spec.whatwg.org/#matching-an-audio-or-video-type-pattern
                if (fileByteSpan[0] == 0x4F && fileByteSpan[1] == 0x67 && fileByteSpan[2] == 0x67 && fileByteSpan[3] == 0x53)
                {
                    mime = "audio/ogg";
                }
            }
            else if (extension == "webm")
            {
                // https://mimesniff.spec.whatwg.org/#signature-for-webm
                if (fileByteSpan[0] == 0x1A && fileByteSpan[1] == 0x45 && fileByteSpan[2] == 0xDF && fileByteSpan[3] == 0xA3)
                {
                    mime = "video/webm";
                }
            }
            else if (extension == "mp4")
            {
                // https://mimesniff.spec.whatwg.org/#signature-for-mp4
                if (fileByteSpan[4] == 0x66 && fileByteSpan[5] == 0x74 && fileByteSpan[6] == 0x79 && fileByteSpan[7] == 0x70)
                {
                    // Brands: mp41, mp42.
                    // https://mimesniff.spec.whatwg.org/#signature-for-mp4
                    if (fileByteSpan[8] == 0x6D && fileByteSpan[9] == 0x70 && fileByteSpan[10] == 0x34)
                    {
                        mime = "video/mp4";
                    }

                    // Brands: isom, iso2, iso3, iso4, iso5, iso6, iso7, iso8, iso9, isoa, isob, isoc, isod.
                    // https://mp4ra.org/registered-types/brands
                    if (fileByteSpan[8] == 0x69 && fileByteSpan[9] == 0x73 && fileByteSpan[10] == 0x6F)
                    {
                        mime = "video/mp4";
                    }

                    // Brands: avc1.
                    // https://mp4ra.org/registered-types/brands
                    if (fileByteSpan[8] == 0x61 && fileByteSpan[9] == 0x76 && fileByteSpan[10] == 0x63 && fileByteSpan[11] == 0x31)
                    {
                        mime = "video/mp4";
                    }
                }
            }

            return mime;
        }
    }
}
