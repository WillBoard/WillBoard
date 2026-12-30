using System.Threading.Tasks;
using WillBoard.Core.Classes;
using WillBoard.Core.Results;

namespace WillBoard.Core.Interfaces.Services
{
    public interface IFFtoolService
    {
        Task<Result<FFinformation, string>> GetInformationAsync(string sourcePath, string mimeType);
        Task<Status<string>> CreateVideoPreviewAsync(string sourcePath, string mimeType, string previewPath, int width, int height);
        Task<Status<string>> CreateAudioPreviewAsync(string sourcePath, string mimeType, string previewPath, int width, int height);
    }
}
