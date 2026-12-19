using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBoard
{
    public class GetDeleteBoardQueryHandlerRequest : IRequest<Result<GetDeleteBoardQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
    }
}
