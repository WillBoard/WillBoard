using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetNavigations
{
    public class GetNavigationsQueryHandlerRequest : IRequest<Result<GetNavigationsQueryHandlerResponse, InternalError>>
    {
    }
}
