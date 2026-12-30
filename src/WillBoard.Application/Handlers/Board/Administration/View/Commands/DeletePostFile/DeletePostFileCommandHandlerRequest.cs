using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeletePostFile
{
    public class DeletePostFileCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
    }
}
