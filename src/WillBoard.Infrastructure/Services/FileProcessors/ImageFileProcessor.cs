using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services.FileProcessors
{
    public class ImageFileProcessor : IFileProcessor
    {
        private static readonly SemaphoreSlim ProcessSemaphoreSlim = new SemaphoreSlim(1, 1);

        private static readonly string[] MimeTypeArray = { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };

        public bool CanProcess(string mimeType)
        {
            return MimeTypeArray.Contains(mimeType);
        }

        public async Task<Status<InternalError>> ProcessAsync(Board board, Post post, string sourcePath, string previewPath)
        {
            await ProcessSemaphoreSlim.WaitAsync();

            try
            {
                return Process(board, post, sourcePath, previewPath);
            }
            finally
            {
                ProcessSemaphoreSlim.Release();
            }
        }

        private static Status<InternalError> Process(Board board, Post post, string sourcePath, string previewPath)
        {
            using (var inputData = SKData.Create(sourcePath))
            using (var inputImage = SKImage.FromEncodedData(inputData))
            {
                if (inputImage is null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
                }

                if (post.IsThread() == true)
                {
                    if (inputImage.Width < board.ThreadFieldFileImageWidthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileImageWidthMinimum));
                    }
                    if (inputImage.Width > board.ThreadFieldFileImageWidthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileImageWidthMaximum));
                    }
                    if (inputImage.Height < board.ThreadFieldFileImageHeightMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileImageHeightMinimum));
                    }
                    if (inputImage.Height > board.ThreadFieldFileImageHeightMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileImageHeightMaximum));
                    }
                }
                else
                {
                    if (inputImage.Width < board.ReplyFieldFileImageWidthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileImageWidthMinimum));
                    }
                    if (inputImage.Width > board.ReplyFieldFileImageWidthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileImageWidthMaximum));
                    }
                    if (inputImage.Height < board.ReplyFieldFileImageHeightMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileImageHeightMinimum));
                    }
                    if (inputImage.Height > board.ReplyFieldFileImageHeightMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileImageHeightMaximum));
                    }
                }

                var previewWidthMaximum = post.IsThread() == true ? board.ThreadFilePreviewWidthMaximum : board.ReplyFilePreviewWidthMaximum;
                var previewHeightMaximum = post.IsThread() == true ? board.ThreadFilePreviewHeightMaximum : board.ReplyFilePreviewHeightMaximum;

                FileCalculationUtility.CalculateFilePreviewDimensions(inputImage.Width, inputImage.Height, previewWidthMaximum, previewHeightMaximum, out int previewWidth, out int previewHeight);

                var outputSkImageInfo = new SKImageInfo(previewWidth, previewHeight, SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
                using (var outputImage = SKImage.Create(outputSkImageInfo))
                using (var outputPixmap = outputImage.PeekPixels())
                {
                    var outputSamplingOptions = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
                    var isResized = inputImage.ScalePixels(outputPixmap, outputSamplingOptions, SKImageCachingHint.Disallow);

                    if (isResized == false)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
                    }

                    using (var outputData = outputImage.Encode(SKEncodedImageFormat.Png, 100))
                    using (var outputStream = new FileStream(previewPath, FileMode.CreateNew, FileAccess.Write))
                    {
                        outputData.SaveTo(outputStream);
                    }
                }

                post.FileWidth = inputImage.Width;
                post.FileHeight = inputImage.Height;
                post.FilePreview = true;
                post.FilePreviewWidth = previewWidth;
                post.FilePreviewHeight = previewHeight;

                return Status<InternalError>.SuccessStatus();
            }
        }
    }
}
