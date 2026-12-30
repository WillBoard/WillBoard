using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBoards
{
    public class GetBoardsQueryHandlerRequest : IRequest<Result<GetBoardsQueryHandlerResponse, InternalError>>
    {
        public int Page { get; set; }
    }
}
