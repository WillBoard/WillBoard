using Microsoft.AspNetCore.Http;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreatePost;

namespace WillBoard.Web.Models.RequestModels
{
    public class CreatePostRequestModel
    {
        public string BoardId { get; set; }
        public int? ThreadId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Password { get; set; }
        public IFormFile File { get; set; }
        public bool OptionSpoiler { get; set; }
        public bool OptionSage { get; set; }
        public bool OptionUserId { get; set; }
        public bool OptionCountry { get; set; }
        public string VerificationKey { get; set; }
        public string VerificationValue { get; set; }

        public CreatePostRequestModel()
        {
            BoardId = "";
            ThreadId = null;
            Name = "";
            Email = "";
            Subject = "";
            Message = "";
            Password = "";
            File = null;
            OptionSpoiler = false;
            OptionSage = false;
            OptionUserId = false;
            OptionCountry = false;
            VerificationKey = "";
            VerificationValue = "";
        }

        public CreatePostCommandHandlerRequest ToCommand()
        {
            return new CreatePostCommandHandlerRequest()
            {
                BoardId = BoardId,
                ThreadId = ThreadId,
                Name = Name,
                Email = Email,
                Subject = Subject,
                Message = Message,
                Password = Password,
                File = File is null ? null : new FormFileUpload(File),
                OptionSpoiler = OptionSpoiler,
                OptionSage = OptionSage,
                OptionUserId = OptionUserId,
                OptionCountry = OptionCountry,
                VerificationKey = VerificationKey,
                VerificationValue = VerificationValue
            };
        }
    }
}
