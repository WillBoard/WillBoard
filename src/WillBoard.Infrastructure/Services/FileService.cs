using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SkiaSharp;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;

namespace WillBoard.Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly IStorageService _storageService;
        private readonly IFFtoolService _fftoolService;

        public FileService(IStorageService storageService, IFFtoolService fftoolService)
        {
            _storageService = storageService;
            _fftoolService = fftoolService;
        }

        public byte[] GetMd5(in IFormFile file)
        {
            using (var md5 = MD5.Create())
            using (var stream = file.OpenReadStream())
            {
                return md5.ComputeHash(stream);
            }
        }

        public async Task<Status<string>> AddFileAsync(Board board, Post post, IFormFile file)
        {
            post.File = true;

            var fileName = post.Creation.ToString("yyMMddHHmmss") + Random.Shared.Next(0, 999999).ToString("000000");

            post.FileNameOriginal = file.FileName;

            var fileNameExtension = Path.GetExtension(post.FileNameOriginal);
            if (string.IsNullOrEmpty(fileNameExtension) == true)
            {
                post.FileName = $"{fileName}";
            }
            else
            {
                post.FileName = $"{fileName}.{GetFileNameExtension(post.FileNameOriginal)}";
            }

            post.FileSize = file.Length;
            post.FilePreviewName = fileName + ".png";
            post.FilePreview = true;

            var sourcePath = _storageService.GetSourceFilePath(board.BoardId, post.FileName);
            var previewPath = _storageService.GetPreviewFilePath(board.BoardId, post.FilePreviewName);

            var previewWidthMaximum = post.IsThread() == true ? board.ThreadFilePreviewWidthMaximum : board.ReplyFilePreviewWidthMaximum;
            var previewHeightMaximum = post.IsThread() == true ? board.ThreadFilePreviewHeightMaximum : board.ReplyFilePreviewHeightMaximum;

            if (post.FileMimeType == "image/jpeg" || post.FileMimeType == "image/png" || post.FileMimeType == "image/gif" || post.FileMimeType == "image/bmp")
            {
                using (var inputStream = file.OpenReadStream())
                using (var inputData = SKData.Create(inputStream))
                using (var inputImage = SKImage.FromEncodedData(inputData))
                {
                    if (inputImage is null)
                    {
                        return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
                    }

                    if (post.IsThread() == true)
                    {
                        if (inputImage.Width < board.ThreadFieldFileImageWidthMinimum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileImageWidthMinimum);
                        }
                        if (inputImage.Width > board.ThreadFieldFileImageWidthMaximum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileImageWidthMaximum);
                        }
                        if (inputImage.Height < board.ThreadFieldFileImageHeightMinimum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileImageHeightMinimum);
                        }
                        if (inputImage.Height > board.ThreadFieldFileImageHeightMaximum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileImageHeightMaximum);
                        }
                    }
                    else
                    {
                        if (inputImage.Width < board.ReplyFieldFileImageWidthMinimum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileImageWidthMinimum);
                        }
                        if (inputImage.Width > board.ReplyFieldFileImageWidthMaximum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileImageWidthMaximum);
                        }
                        if (inputImage.Height < board.ReplyFieldFileImageHeightMinimum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileImageHeightMinimum);
                        }
                        if (inputImage.Height > board.ReplyFieldFileImageHeightMaximum)
                        {
                            return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileImageHeightMaximum);
                        }
                    }

                    post.FileWidth = inputImage.Width;
                    post.FileHeight = inputImage.Height;

                    CalculatePreviewDimensions(inputImage.Width, inputImage.Height, previewWidthMaximum, previewHeightMaximum, out int previewWidth, out int previewHeight);

                    post.FilePreviewWidth = previewWidth;
                    post.FilePreviewHeight = previewHeight;

                    var outputSkImageInfo = new SKImageInfo(previewWidth, previewHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
                    using (var outputImage = SKImage.Create(outputSkImageInfo))
                    {
                        var outputPixmap = outputImage.PeekPixels();
                        var outputSamplingOptions = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
                        var resized = inputImage.ScalePixels(outputPixmap, outputSamplingOptions, SKImageCachingHint.Disallow);

                        inputImage.Dispose();

                        if (resized == false)
                        {
                            return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
                        }

                        using (var outputData = outputImage.Encode(SKEncodedImageFormat.Png, 100))
                        using (var outputStream = File.OpenWrite(previewPath))
                        {
                            outputData.SaveTo(outputStream);
                        }
                    }

                    using (var fileStream = new FileStream(sourcePath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    return Status<string>.SuccessStatus();
                }
            }

            if (post.FileMimeType == "video/webm" || post.FileMimeType == "audio/webm" || post.FileMimeType == "video/mp4" || post.FileMimeType == "audio/mpeg")
            {
                using (var inputStream = file.OpenReadStream())
                {
                    var result = await _fftoolService.FFprobeAsync(inputStream);

                    if (result.Success == false)
                    {
                        return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
                    }

                    if (result.Value.Format.Name == "matroska,webm" || result.Value.Format.Name == "mov,mp4,m4a,3gp,3g2,mj2")
                    {
                        // Uncomment when want to limit to only one video stream per file
                        //var videoCollection = result.Value.StreamCollection.Where(ffis => ffis.CodecType == FFinformationStreamCodecType.Video);
                        //var videoCollectionCount = videoCollection.Count();
                        //if (videoCollectionCount > 1)
                        //{
                        //    return Status<string>.ErrorStatus();
                        //}

                        var video = result.Value.StreamCollection.FirstOrDefault(ffis => ffis.CodecType == FFinformationStreamCodecType.Video);
                        if (video is not null)
                        {
                            if (post.IsThread() == true)
                            {
                                if (result.Value.Format.Duration < board.ThreadFieldFileVideoDurationMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoDurationMinimum);
                                }
                                if (result.Value.Format.Duration > board.ThreadFieldFileVideoDurationMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoDurationMaximum);
                                }
                                if (video.Width < board.ThreadFieldFileVideoWidthMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoWidthMinimum);
                                }
                                if (video.Width > board.ThreadFieldFileVideoWidthMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoWidthMaximum);
                                }
                                if (video.Height < board.ThreadFieldFileVideoHeightMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoHeightMinimum);
                                }
                                if (video.Height > board.ThreadFieldFileVideoHeightMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileVideoHeightMaximum);
                                }
                            }
                            else
                            {
                                if (result.Value.Format.Duration < board.ReplyFieldFileVideoDurationMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoDurationMinimum);
                                }
                                if (result.Value.Format.Duration > board.ReplyFieldFileVideoDurationMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoDurationMaximum);
                                }
                                if (video.Width < board.ReplyFieldFileVideoWidthMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoWidthMinimum);
                                }
                                if (video.Width > board.ReplyFieldFileVideoWidthMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoWidthMaximum);
                                }
                                if (video.Height < board.ReplyFieldFileVideoHeightMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoHeightMinimum);
                                }
                                if (video.Height > board.ReplyFieldFileVideoHeightMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileVideoHeightMaximum);
                                }
                            }

                            post.FileWidth = video.Width;
                            post.FileHeight = video.Height;
                            post.FileDuration = result.Value.Format.Duration;

                            CalculatePreviewDimensions(video.Width, video.Height, previewWidthMaximum, previewHeightMaximum, out int previewWidth, out int previewHeight);

                            post.FilePreviewWidth = previewWidth;
                            post.FilePreviewHeight = previewHeight;

                            var previewResult = await GeneratePreviewVideoAsync(file, previewPath, previewWidth, previewHeight);

                            if (previewResult == false)
                            {
                                return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
                            }

                            using (var stream = new FileStream(sourcePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            return Status<string>.SuccessStatus();
                        }
                    }

                    if (result.Value.Format.Name == "matroska,webm" || result.Value.Format.Name == "mp3")
                    {
                        var audio = result.Value.StreamCollection.FirstOrDefault(ffis => ffis.CodecType == FFinformationStreamCodecType.Audio);
                        if (audio is not null)
                        {
                            if (post.IsThread() == true)
                            {
                                if (result.Value.Format.Duration < board.ThreadFieldFileAudioDurationMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileAudioDurationMinimum);
                                }
                                if (result.Value.Format.Duration > board.ThreadFieldFileAudioDurationMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorThreadFieldFileAudioDurationMaximum);
                                }
                            }
                            else
                            {
                                if (result.Value.Format.Duration < board.ReplyFieldFileAudioDurationMinimum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileAudioDurationMinimum);
                                }
                                if (result.Value.Format.Duration > board.ReplyFieldFileAudioDurationMaximum)
                                {
                                    return Status<string>.ErrorStatus(TranslationKey.ErrorReplyFieldFileAudioDurationMaximum);
                                }
                            }

                            post.FilePreviewWidth = previewWidthMaximum;
                            post.FilePreviewHeight = previewHeightMaximum;
                            post.FileDuration = result.Value.Format.Duration;

                            if (post.FileMimeType == "video/webm")
                            {
                                post.FileMimeType = "audio/webm";
                            }

                            var previewResult = await GeneratePreviewAudioAsync(file, previewPath, previewWidthMaximum, previewHeightMaximum);

                            if (previewResult == false)
                            {
                                return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
                            }

                            using (var stream = new FileStream(sourcePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            return Status<string>.SuccessStatus();
                        }
                    }
                }
            }

            return Status<string>.ErrorStatus(post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile);
        }

        private void CalculatePreviewDimensions(int width, int height, int widthMaximum, int heightMaximum, out int previewWidth, out int previewHeight)
        {
            if (width > widthMaximum || height > heightMaximum)
            {
                float scaleWidth = (float)widthMaximum / (float)width;
                float scaleHeight = (float)heightMaximum / (float)height;
                float scale = Math.Min(scaleWidth, scaleHeight);
                previewWidth = (int)(width * scale);
                previewHeight = (int)(height * scale);
            }
            else
            {
                previewWidth = width;
                previewHeight = height;
            }
        }

        private async Task<bool> GeneratePreviewVideoAsync(IFormFile formFile, string previewPath, int previewWidthMaximum, int previewHeightMaximum)
        {
            using (var inputStream = formFile.OpenReadStream())
            {
                var outputArguments = $"-loglevel error -vframes 1 -filter:v scale=\"{previewWidthMaximum}:{previewHeightMaximum}\" \"{previewPath}\"";

                var result = await _fftoolService.FFmpegAsync(inputStream, outputArguments);

                if (result.Success == false)
                {
                    _storageService.DeleteFile(previewPath);
                    return false;
                }

                return true;
            }
        }

        private async Task<bool> GeneratePreviewAudioAsync(IFormFile formFile, string previewPath, int previewWidthMaximum, int previewHeightMaximum)
        {
            using (var inputStream = formFile.OpenReadStream())
            {
                var outputArguments = $"-loglevel error -filter_complex \"aformat=channel_layouts=mono,showwavespic=s={previewWidthMaximum}x{previewHeightMaximum}:colors=000000\" -frames:v 1 \"{previewPath}\"";

                var result = await _fftoolService.FFmpegAsync(inputStream, outputArguments);

                if (result.Success == false)
                {
                    _storageService.DeleteFile(previewPath);
                    return false;
                }

                return true;
            }
        }

        public string GetMimeType(in IFormFile formFile)
        {
            using (var stream = formFile.OpenReadStream())
            {
                return GetMimeType(stream, formFile.FileName);
            }
        }

        public string GetMimeType(Stream stream, string fileName)
        {
            Span<byte> bufferByteSpan = stackalloc byte[128];

            stream.ReadAtLeast(bufferByteSpan, bufferByteSpan.Length, throwOnEndOfStream: false);

            return GetMimeType(bufferByteSpan, fileName);
        }

        public string GetMimeType(ReadOnlySpan<byte> fileByteSpan, string fileName)
        {
            var mime = "application/octet-stream";

            var extension = GetFileNameExtension(fileName);

            if (extension == "bmp")
            {
                if (fileByteSpan[0] == 0x42 && fileByteSpan[1] == 0x4D)
                {
                    mime = "image/bmp";
                }
            }
            else if (extension == "gif")
            {
                if (fileByteSpan[0] == 0x47 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x38 && fileByteSpan[4] == 0x37 && fileByteSpan[5] == 0x61 ||
                    fileByteSpan[0] == 0x47 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x38 && fileByteSpan[4] == 0x39 && fileByteSpan[5] == 0x61)
                {
                    mime = "image/gif";
                }
            }
            else if (extension == "jpg" || extension == "jpeg")
            {
                if (fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xDB ||
                    fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xE2 ||
                    fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xE3 ||
                    fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xE0 && fileByteSpan[6] == 0x4A && fileByteSpan[7] == 0x46 && fileByteSpan[8] == 0x49 && fileByteSpan[9] == 0x46 && fileByteSpan[10] == 0x00 && fileByteSpan[11] == 0x01 ||
                    fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xE1 && fileByteSpan[6] == 0x45 && fileByteSpan[7] == 0x78 && fileByteSpan[8] == 0x69 && fileByteSpan[9] == 0x66 && fileByteSpan[10] == 0x00 && fileByteSpan[11] == 0x00 ||
                    fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xD8 && fileByteSpan[2] == 0xFF && fileByteSpan[3] == 0xE8 && fileByteSpan[6] == 0x53 && fileByteSpan[7] == 0x50 && fileByteSpan[8] == 0x49 && fileByteSpan[9] == 0x46 && fileByteSpan[10] == 0x46 && fileByteSpan[11] == 0x00)
                {
                    mime = "image/jpeg";
                }
            }
            else if (extension == "png")
            {
                if (fileByteSpan[0] == 0x89 && fileByteSpan[1] == 0x50 && fileByteSpan[2] == 0x4E && fileByteSpan[3] == 0x47 && fileByteSpan[4] == 0x0D && fileByteSpan[5] == 0x0A && fileByteSpan[6] == 0x1A && fileByteSpan[7] == 0x0A)
                {
                    mime = "image/png";
                }
            }
            else if (extension == "webp")
            {
                if (fileByteSpan[0] == 0x52 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x46 && fileByteSpan[6] == 0x57 && fileByteSpan[7] == 0x45 && fileByteSpan[8] == 0x42 && fileByteSpan[9] == 0x50)
                {
                    mime = "image/webp";
                }
            }
            else if (extension == "psd")
            {
                if (fileByteSpan[0] == 0x38 && fileByteSpan[1] == 0x42 && fileByteSpan[2] == 0x50 && fileByteSpan[3] == 0x53)
                {
                    mime = "image/x-photoshop";
                }
            }
            else if (extension == "mid" || extension == "midi")
            {
                if (fileByteSpan[0] == 0x4D && fileByteSpan[1] == 0x54 && fileByteSpan[2] == 0x68 && fileByteSpan[3] == 0x64)
                {
                    mime = "audio/midi";
                }
            }
            else if (extension == "mp3")
            {
                if (fileByteSpan[0] == 0xFF && fileByteSpan[1] == 0xFB || fileByteSpan[0] == 0x49 && fileByteSpan[1] == 0x44 && fileByteSpan[2] == 0x33)
                {
                    mime = "audio/mpeg";
                }
            }
            else if (extension == "flac")
            {
                if (fileByteSpan[0] == 0x66 && fileByteSpan[1] == 0x4C && fileByteSpan[2] == 0x61 && fileByteSpan[3] == 0x43)
                {
                    mime = "audio/flac";
                }
            }
            else if (extension == "wav")
            {
                if (fileByteSpan[0] == 0x52 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x46 && fileByteSpan[6] == 0x57 && fileByteSpan[7] == 0x41 && fileByteSpan[8] == 0x56 && fileByteSpan[9] == 0x45)
                {
                    mime = "audio/wav";
                }
            }
            else if (extension == "ogg" || extension == "oga" || extension == "ogv")
            {
                if (fileByteSpan[0] == 0x4F && fileByteSpan[1] == 0x67 && fileByteSpan[2] == 0x50 && fileByteSpan[3] == 0x53)
                {
                    if (extension == "ogg")
                    {
                        mime = "audio/ogg";
                    }
                    else if (extension == "oga")
                    {
                        mime = "audio/ogg";
                    }
                    else if (extension == "ogv")
                    {
                        mime = "video/ogg";
                    }
                }
            }
            else if (extension == "webm")
            {
                if (fileByteSpan[0] == 0x1A && fileByteSpan[1] == 0x45 && fileByteSpan[2] == 0xDF && fileByteSpan[3] == 0xA3)
                {
                    mime = "video/webm";
                }
            }
            else if (extension == "mp4")
            {
                if (fileByteSpan[4] == 0x66 && fileByteSpan[5] == 0x74 && fileByteSpan[6] == 0x79 && fileByteSpan[7] == 0x70 && fileByteSpan[8] == 0x6D && fileByteSpan[9] == 0x70 && fileByteSpan[10] == 0x34 && fileByteSpan[11] == 0x32 ||
                    fileByteSpan[4] == 0x66 && fileByteSpan[5] == 0x74 && fileByteSpan[6] == 0x79 && fileByteSpan[7] == 0x70 && fileByteSpan[8] == 0x69 && fileByteSpan[9] == 0x73 && fileByteSpan[10] == 0x6F && fileByteSpan[11] == 0x6D ||
                    fileByteSpan[4] == 0x66 && fileByteSpan[5] == 0x74 && fileByteSpan[6] == 0x79 && fileByteSpan[7] == 0x70 && fileByteSpan[8] == 0x4D && fileByteSpan[9] == 0x53 && fileByteSpan[10] == 0x4E && fileByteSpan[11] == 0x56)
                {
                    mime = "video/mp4";
                }
            }
            else if (extension == "avi")
            {
                if (fileByteSpan[0] == 0x52 && fileByteSpan[1] == 0x49 && fileByteSpan[2] == 0x46 && fileByteSpan[3] == 0x46 && fileByteSpan[6] == 0x41 && fileByteSpan[7] == 0x56 && fileByteSpan[8] == 0x49 && fileByteSpan[9] == 0x20)
                {
                    mime = "video/avi";
                }
            }
            else if (extension == "wasm")
            {
                if (fileByteSpan[0] == 0x00 && fileByteSpan[1] == 0x61 && fileByteSpan[2] == 0x73 && fileByteSpan[3] == 0x6D)
                {
                    mime = "application/wasm";
                }
            }

            return mime;
        }

        private string GetFileNameExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) == true)
            {
                return string.Empty;
            }

            var dotIndex = fileName.LastIndexOf(".");
            if (dotIndex == -1)
            {
                return string.Empty;
            }

            return fileName.Substring(dotIndex).Replace(".", "").ToLowerInvariant();
        }
    }
}
