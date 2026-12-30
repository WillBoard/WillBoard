using System.IO;
using System.Threading.Tasks;

namespace WillBoard.Core.Interfaces.Services
{
    public interface IStorageService
    {
        Task SaveSourceFileAsync(string boardId, string fileName, Stream stream);
        Task SavePreviewFileAsync(string boardId, string fileName, Stream stream);

        Task CopySourceFileAsync(string boardId, string fileName, string destinationBoardId, string destinationFileName);
        Task CopyPreviewFileAsync(string boardId, string fileName, string destinationBoardId, string destinationFileName);

        Task DeleteSourceFileAsync(string boardId, string fileName);
        Task DeletePreviewFileAsync(string boardId, string fileName);

        Task CreateBoardDirectoryAsync(string boardId);
        Task DeleteBoardDirectoryAsync(string boardId);
    }
}
