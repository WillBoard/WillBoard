using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateNavigation
{
    public class GetCreateNavigationQueryHandlerRequest : IRequest<Result<GetCreateNavigationQueryHandlerResponse, InternalError>>
    {
    }
}
