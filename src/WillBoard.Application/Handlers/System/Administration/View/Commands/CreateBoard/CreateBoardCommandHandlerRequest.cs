using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateBoard
{
    public class CreateBoardCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
    }
}
