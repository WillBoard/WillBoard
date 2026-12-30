using System.Linq;
using System.Threading.Tasks;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;

namespace WillBoard.Infrastructure.Services.FileProcessors
{
    public class PlainFileProcessor : IFileProcessor
    {
        private static readonly string[] MimeTypeArray = { "application/pdf", "audio/ogg", "audio/midi", "audio/wav" };

        public bool CanProcess(string mimeType)
        {
            return MimeTypeArray.Contains(mimeType);
        }

        public Task<Status<InternalError>> ProcessAsync(Board board, Post post, string sourcePath, string previewPath)
        {
            var status = Status<InternalError>.SuccessStatus();

            return Task.FromResult(status);
        }
    }
}
