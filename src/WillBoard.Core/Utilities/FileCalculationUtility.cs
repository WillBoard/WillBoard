using System;

namespace WillBoard.Core.Utilities
{
    public static class FileCalculationUtility
    {
        public static void CalculateFilePreviewDimensions(int width, int height, int widthMaximum, int heightMaximum, out int previewWidth, out int previewHeight)
        {
            if (width <= widthMaximum && height <= heightMaximum)
            {
                previewWidth = width;
                previewHeight = height;
                return;
            }

            var scaleWidth = (double)widthMaximum / width;
            var scaleHeight = (double)heightMaximum / height;
            var scale = Math.Min(scaleWidth, scaleHeight);

            var scaledWidth = (int)Math.Round(width * scale);
            var scaledHeight = (int)Math.Round(height * scale);

            previewWidth = Math.Max(1, scaledWidth);
            previewHeight = Math.Max(1, scaledHeight);
        }
    }
}
