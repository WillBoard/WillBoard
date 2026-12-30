using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services.FileProcessors
{
    public class MediaFileProcessor : IFileProcessor
    {
        private static readonly SemaphoreSlim ProcessSemaphoreSlim = new SemaphoreSlim(1, 1);

        private static readonly string[] VideoMimeTypeArray = { "video/webm", "video/mp4" };
        private static readonly string[] AudioMimeTypeArray = { "audio/webm", "audio/mpeg", "audio/flac" };

        private readonly ILogger _logger;
        private readonly IFFtoolService _fftoolService;

        public MediaFileProcessor(ILogger<MediaFileProcessor> logger, IFFtoolService fftoolService)
        {
            _logger = logger;
            _fftoolService = fftoolService;
        }

        public bool CanProcess(string mimeType)
        {
            return VideoMimeTypeArray.Contains(mimeType) == true || AudioMimeTypeArray.Contains(mimeType) == true;
        }

        public async Task<Status<InternalError>> ProcessAsync(Board board, Post post, string sourcePath, string previewPath)
        {
            await ProcessSemaphoreSlim.WaitAsync();

            try
            {
                return await ProcessMediaAsync(board, post, sourcePath, previewPath);
            }
            finally
            {
                ProcessSemaphoreSlim.Release();
            }
        }

        private async Task<Status<InternalError>> ProcessMediaAsync(Board board, Post post, string sourcePath, string previewPath)
        {
            var informationResult = await _fftoolService.GetInformationAsync(sourcePath, post.FileMimeType);
            if (informationResult.Success == false)
            {
                _logger.LogInformation("Error occurred during analysis of {MimeType} file of {BoardId} board: {Error}", post.FileMimeType, board.BoardId, informationResult.Error);
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            var information = informationResult.Value;

            if (post.FileMimeType == "video/webm")
            {
                if (information.StreamCollection.Any(ffis => ffis.CodecType == FFinformationStreamCodecType.Video) == false)
                {
                    post.FileMimeType = "audio/webm";
                }
            }

            if (VideoMimeTypeArray.Contains(post.FileMimeType) == true)
            {
                return await ProcessVideoAsync(board, post, sourcePath, previewPath, information);
            }

            if (AudioMimeTypeArray.Contains(post.FileMimeType) == true)
            {
                return await ProcessAudioAsync(board, post, sourcePath, previewPath, information);
            }

            return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
        }

        private async Task<Status<InternalError>> ProcessVideoAsync(Board board, Post post, string sourcePath, string previewPath, FFinformation information)
        {
            // Uncomment when want to limit to only one video stream per file
            //var videoCollection = information.StreamCollection.Where(ffis => ffis.CodecType == FFinformationStreamCodecType.Video);
            //var videoCollectionCount = videoCollection.Count();
            //if (videoCollectionCount > 1)
            //{
            //    return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            //}

            var video = information.StreamCollection.FirstOrDefault(ffis => ffis.CodecType == FFinformationStreamCodecType.Video);
            if (video is null || video.Width < 1 || video.Height < 1)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            var duration = information.Format.Duration;

            if (post.IsThread() == true)
            {
                if (duration < board.ThreadFieldFileVideoDurationMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoDurationMinimum));
                }
                if (duration > board.ThreadFieldFileVideoDurationMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoDurationMaximum));
                }
                if (video.Width < board.ThreadFieldFileVideoWidthMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoWidthMinimum));
                }
                if (video.Width > board.ThreadFieldFileVideoWidthMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoWidthMaximum));
                }
                if (video.Height < board.ThreadFieldFileVideoHeightMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoHeightMinimum));
                }
                if (video.Height > board.ThreadFieldFileVideoHeightMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileVideoHeightMaximum));
                }
            }
            else
            {
                if (duration < board.ReplyFieldFileVideoDurationMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoDurationMinimum));
                }
                if (duration > board.ReplyFieldFileVideoDurationMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoDurationMaximum));
                }
                if (video.Width < board.ReplyFieldFileVideoWidthMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoWidthMinimum));
                }
                if (video.Width > board.ReplyFieldFileVideoWidthMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoWidthMaximum));
                }
                if (video.Height < board.ReplyFieldFileVideoHeightMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoHeightMinimum));
                }
                if (video.Height > board.ReplyFieldFileVideoHeightMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileVideoHeightMaximum));
                }
            }

            var previewWidthMaximum = post.IsThread() == true ? board.ThreadFilePreviewWidthMaximum : board.ReplyFilePreviewWidthMaximum;
            var previewHeightMaximum = post.IsThread() == true ? board.ThreadFilePreviewHeightMaximum : board.ReplyFilePreviewHeightMaximum;

            FileCalculationUtility.CalculateFilePreviewDimensions(video.Width, video.Height, previewWidthMaximum, previewHeightMaximum, out int previewWidth, out int previewHeight);

            var previewStatus = await _fftoolService.CreateVideoPreviewAsync(sourcePath, post.FileMimeType, previewPath, previewWidth, previewHeight);
            if (previewStatus.Success == false)
            {
                _logger.LogInformation("Error occurred during creation of video preview of {MimeType} file of {BoardId} board: {Error}", post.FileMimeType, board.BoardId, previewStatus.Error);
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            post.FileWidth = video.Width;
            post.FileHeight = video.Height;
            post.FileDuration = duration;
            post.FilePreview = true;
            post.FilePreviewWidth = previewWidth;
            post.FilePreviewHeight = previewHeight;

            return Status<InternalError>.SuccessStatus();
        }

        private async Task<Status<InternalError>> ProcessAudioAsync(Board board, Post post, string sourcePath, string previewPath, FFinformation information)
        {
            var audio = information.StreamCollection.FirstOrDefault(ffis => ffis.CodecType == FFinformationStreamCodecType.Audio);
            if (audio is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            var duration = information.Format.Duration;

            if (post.IsThread() == true)
            {
                if (duration < board.ThreadFieldFileAudioDurationMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileAudioDurationMinimum));
                }
                if (duration > board.ThreadFieldFileAudioDurationMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileAudioDurationMaximum));
                }
            }
            else
            {
                if (duration < board.ReplyFieldFileAudioDurationMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileAudioDurationMinimum));
                }
                if (duration > board.ReplyFieldFileAudioDurationMaximum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileAudioDurationMaximum));
                }
            }

            var previewWidth = post.IsThread() == true ? board.ThreadFilePreviewWidthMaximum : board.ReplyFilePreviewWidthMaximum;
            var previewHeight = post.IsThread() == true ? board.ThreadFilePreviewHeightMaximum : board.ReplyFilePreviewHeightMaximum;

            var previewStatus = await _fftoolService.CreateAudioPreviewAsync(sourcePath, post.FileMimeType, previewPath, previewWidth, previewHeight);
            if (previewStatus.Success == false)
            {
                _logger.LogInformation("Error occurred during creation of audio preview of {MimeType} file of {BoardId} board: {Error}", post.FileMimeType, board.BoardId, previewStatus.Error);
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            post.FileDuration = duration;
            post.FilePreview = true;
            post.FilePreviewWidth = previewWidth;
            post.FilePreviewHeight = previewHeight;

            return Status<InternalError>.SuccessStatus();
        }
    }
}
