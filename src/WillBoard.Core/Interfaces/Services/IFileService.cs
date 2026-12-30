using System.Threading.Tasks;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Core.Interfaces.Services
{
    public interface IFileService
    {
        Task<Status<InternalError>> AddFileAsync(Board board, Post post, IFileUpload file);
    }
}
