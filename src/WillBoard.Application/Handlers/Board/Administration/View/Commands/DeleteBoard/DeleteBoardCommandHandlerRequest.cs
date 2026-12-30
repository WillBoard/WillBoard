using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteBoard
{
    public class DeleteBoardCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
    }
}
