using System.Threading.Tasks;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Core.Interfaces.Services
{
    public interface IFileProcessor
    {
        bool CanProcess(string mimeType);

        Task<Status<InternalError>> ProcessAsync(Board board, Post post, string sourcePath, string previewPath);
    }
}
