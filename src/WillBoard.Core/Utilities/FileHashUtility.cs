using System;
using System.Security.Cryptography;
using WillBoard.Core.Interfaces;

namespace WillBoard.Core.Utilities
{
    public static class FileHashUtility
    {
        public static byte[] GetMd5(IFileUpload file)
        {
            using (var stream = file.OpenReadStream())
            {
                return MD5.HashData(stream);
            }
        }

        public static string SerializeMd5(byte[] hashByteArray)
        {
            return Convert.ToHexStringLower(hashByteArray);
        }
    }
}
