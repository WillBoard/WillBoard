using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Interfaces.Services;

namespace WillBoard.Infrastructure.Services.Instance
{
    public class InstanceStorageService : IStorageService
    {
        private readonly ILogger _logger;
        private readonly string _storagePath;

        public InstanceStorageService(ILogger<InstanceStorageService> logger, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _storagePath = Path.Combine(hostEnvironment.ContentRootPath, "wwwroot", "boards");
        }

        public async Task SaveSourceFileAsync(string boardId, string fileName, Stream stream)
        {
            var sourceFilePath = GetSourceFilePath(boardId, fileName);

            await SaveFileAsync(sourceFilePath, stream);
        }

        public async Task SavePreviewFileAsync(string boardId, string fileName, Stream stream)
        {
            var previewFilePath = GetPreviewFilePath(boardId, fileName);

            await SaveFileAsync(previewFilePath, stream);
        }

        public Task CopySourceFileAsync(string boardId, string fileName, string destinationBoardId, string destinationFileName)
        {
            var sourceFilePath = GetSourceFilePath(boardId, fileName);
            var destinationSourceFilePath = GetSourceFilePath(destinationBoardId, destinationFileName);

            CopyFile(sourceFilePath, destinationSourceFilePath);

            return Task.CompletedTask;
        }

        public Task CopyPreviewFileAsync(string boardId, string fileName, string destinationBoardId, string destinationFileName)
        {
            var previewFilePath = GetPreviewFilePath(boardId, fileName);
            var destinationPreviewFilePath = GetPreviewFilePath(destinationBoardId, destinationFileName);

            CopyFile(previewFilePath, destinationPreviewFilePath);

            return Task.CompletedTask;
        }

        public Task DeleteSourceFileAsync(string boardId, string fileName)
        {
            var sourceFilePath = GetSourceFilePath(boardId, fileName);

            DeleteFile(sourceFilePath);

            return Task.CompletedTask;
        }

        public Task DeletePreviewFileAsync(string boardId, string fileName)
        {
            var previewFilePath = GetPreviewFilePath(boardId, fileName);

            DeleteFile(previewFilePath);

            return Task.CompletedTask;
        }

        public Task CreateBoardDirectoryAsync(string boardId)
        {
            var sourceDirectoryPath = Path.Combine(_storagePath, boardId, "source");
            var previewDirectoryPath = Path.Combine(_storagePath, boardId, "preview");

            Directory.CreateDirectory(sourceDirectoryPath);
            Directory.CreateDirectory(previewDirectoryPath);

            return Task.CompletedTask;
        }

        public Task DeleteBoardDirectoryAsync(string boardId)
        {
            var boardDirectoryPath = Path.Combine(_storagePath, boardId);

            try
            {
                if (Directory.Exists(boardDirectoryPath) == false)
                {
                    _logger.LogWarning("Can not delete directory \"{Path}\" because directory does not exist.", boardDirectoryPath);
                    return Task.CompletedTask;
                }

                Directory.Delete(boardDirectoryPath, true);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Exception occurred during deletion of \"{Path}\" directory.", boardDirectoryPath);
            }

            return Task.CompletedTask;
        }

        private static async Task SaveFileAsync(string path, Stream stream)
        {
            using (var outputStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            {
                await stream.CopyToAsync(outputStream);
            }
        }

        private void CopyFile(string path, string destinationPath)
        {
            try
            {
                if (File.Exists(path) == false)
                {
                    _logger.LogWarning("Can not copy file from \"{Path}\" to \"{DestinationPath}\" because file does not exist.", path, destinationPath);
                    return;
                }

                File.Copy(path, destinationPath);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Exception occurred during copying file from \"{Path}\" to \"{DestinationPath}\".", path, destinationPath);
            }
        }

        private void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path) == false)
                {
                    _logger.LogWarning("Can not delete file \"{Path}\" because file does not exist.", path);
                    return;
                }

                File.Delete(path);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Exception occurred during deletion of \"{Path}\" file.", path);
            }
        }

        private string GetSourceFilePath(string boardId, string fileName)
        {
            return Path.Combine(_storagePath, boardId, "source", fileName);
        }

        private string GetPreviewFilePath(string boardId, string fileName)
        {
            return Path.Combine(_storagePath, boardId, "preview", fileName);
        }
    }
}
