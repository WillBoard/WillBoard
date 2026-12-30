using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreatePost
{
    public class CreatePostCommandHandlerRequest : IRequest<Result<CreatePostCommandHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int? ThreadId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Password { get; set; }
        public IFileUpload File { get; set; }
        public bool OptionSpoiler { get; set; }
        public bool OptionSage { get; set; }
        public bool OptionUserId { get; set; }
        public bool OptionCountry { get; set; }
        public string UserAgent { get; set; }
        public string VerificationKey { get; set; }
        public string VerificationValue { get; set; }

        public CreatePostCommandHandlerRequest()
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
            UserAgent = "";
            VerificationKey = "";
            VerificationValue = "";
        }
    }
}
