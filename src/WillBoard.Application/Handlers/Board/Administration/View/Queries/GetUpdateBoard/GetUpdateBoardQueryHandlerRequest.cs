using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBoard
{
    public class GetUpdateBoardQueryHandlerRequest : IRequest<Result<GetUpdateBoardQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
    }
}
