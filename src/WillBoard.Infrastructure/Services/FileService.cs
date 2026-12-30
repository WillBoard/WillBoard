using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly ILogger _logger;
        private readonly IStorageService _storageService;
        private readonly IEnumerable<IFileProcessor> _fileProcessorCollection;

        public FileService(ILogger<FileService> logger, IStorageService storageService, IEnumerable<IFileProcessor> fileProcessorCollection)
        {
            _logger = logger;
            _storageService = storageService;
            _fileProcessorCollection = fileProcessorCollection;
        }

        public async Task<Status<InternalError>> AddFileAsync(Board board, Post post, IFileUpload file)
        {
            var fileProcessor = GetFileProcessor(post.FileMimeType);
            if (fileProcessor is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFile : TranslationKey.ErrorReplyFieldFile));
            }

            var temporaryDirectoryInfo = Directory.CreateTempSubdirectory("willboard-");

            try
            {
                var sourcePath = Path.Combine(temporaryDirectoryInfo.FullName, "source");
                var previewPath = Path.Combine(temporaryDirectoryInfo.FullName, "preview");

                using (var inputStream = file.OpenReadStream())
                using (var outputStream = new FileStream(sourcePath, FileMode.CreateNew, FileAccess.Write))
                {
                    await inputStream.CopyToAsync(outputStream);
                }

                var processStatus = await fileProcessor.ProcessAsync(board, post, sourcePath, previewPath);
                if (processStatus.Success == false)
                {
                    return processStatus;
                }

                if (post.FilePreview == false && post.FileSpoiler == true)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, post.IsThread() == true ? TranslationKey.ErrorThreadFieldFileSpoiler : TranslationKey.ErrorReplyFieldFileSpoiler));
                }

                var name = FileNameUtility.GenerateName(post.Creation);

                post.File = true;
                post.FileNameOriginal = file.FileName;
                post.FileName = FileNameUtility.GenerateSourceName(name, file.FileName);
                post.FileSize = file.FileSize;
                post.FilePreviewName = post.FilePreview == true ? FileNameUtility.GeneratePreviewName(name) : "";

                await SaveSourceFileAsync(board.BoardId, post.FileName, sourcePath);

                if (post.FilePreview == true)
                {
                    await SavePreviewFileAsync(board.BoardId, post.FilePreviewName, previewPath);
                }

                return Status<InternalError>.SuccessStatus();
            }
            finally
            {
                DeleteTemporaryDirectory(temporaryDirectoryInfo);
            }
        }

        private IFileProcessor GetFileProcessor(string mimeType)
        {
            return _fileProcessorCollection.FirstOrDefault(fp => fp.CanProcess(mimeType));
        }

        private async Task SaveSourceFileAsync(string boardId, string fileName, string sourcePath)
        {
            using (var stream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await _storageService.SaveSourceFileAsync(boardId, fileName, stream);
            }
        }

        private async Task SavePreviewFileAsync(string boardId, string fileName, string previewPath)
        {
            using (var stream = new FileStream(previewPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await _storageService.SavePreviewFileAsync(boardId, fileName, stream);
            }
        }

        private void DeleteTemporaryDirectory(DirectoryInfo temporaryDirectoryInfo)
        {
            try
            {
                temporaryDirectoryInfo.Delete(true);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Exception occurred during deletion of \"{Path}\" temporary directory.", temporaryDirectoryInfo.FullName);
            }
        }
    }
}
