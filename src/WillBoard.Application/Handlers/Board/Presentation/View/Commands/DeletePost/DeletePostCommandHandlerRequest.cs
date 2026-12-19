using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePost
{
    public class DeletePostCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
        public string Password { get; set; }
    }
}
