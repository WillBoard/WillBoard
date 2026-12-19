using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBoard
{
    public class GetCreateBoardQueryHandlerRequest : IRequest<Result<GetCreateBoardQueryHandlerResponse, InternalError>>
    {
    }
}
