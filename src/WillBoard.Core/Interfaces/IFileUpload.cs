using System.IO;

namespace WillBoard.Core.Interfaces
{
    public interface IFileUpload
    {
        string FileName { get; }
        long FileSize { get; }

        Stream OpenReadStream();
    }
}
