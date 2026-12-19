using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCache
{
    public class GetCacheQueryHandlerRequest : IRequest<Result<GetCacheQueryHandlerResponse, InternalError>>
    {
    }
}
