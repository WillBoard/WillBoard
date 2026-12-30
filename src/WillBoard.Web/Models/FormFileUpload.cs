using System.IO;
using Microsoft.AspNetCore.Http;
using WillBoard.Core.Interfaces;

namespace WillBoard.Web.Models
{
    public sealed class FormFileUpload : IFileUpload
    {
        private readonly IFormFile _formFile;

        public string FileName => _formFile.FileName;
        public long FileSize => _formFile.Length;

        public FormFileUpload(IFormFile formFile)
        {
            _formFile = formFile;
        }

        public Stream OpenReadStream()
        {
            return _formFile.OpenReadStream();
        }
    }
}
