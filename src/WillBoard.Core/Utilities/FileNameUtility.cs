using System;

namespace WillBoard.Core.Utilities
{
    public static class FileNameUtility
    {
        public static string GetName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) == true)
            {
                return string.Empty;
            }

            var dotIndex = fileName.LastIndexOf('.');
            if (dotIndex == -1)
            {
                return fileName;
            }

            return fileName.Substring(0, dotIndex);
        }

        public static string GetExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) == true)
            {
                return string.Empty;
            }

            var dotIndex = fileName.LastIndexOf('.');
            if (dotIndex == -1)
            {
                return string.Empty;
            }

            return fileName.Substring(dotIndex);
        }

        public static string GenerateName(DateTime creation)
        {
            var creationText = creation.ToString("yyMMddHHmmss");
            var randomText = Random.Shared.Next(0, 999999).ToString("000000");

            return creationText + randomText;
        }

        public static string GenerateSourceName(string name, string fileName)
        {
            var extension = GetExtension(fileName).ToLowerInvariant();

            return name + extension;
        }

        public static string GeneratePreviewName(string name)
        {
            return $"{name}.png";
        }
    }
}
