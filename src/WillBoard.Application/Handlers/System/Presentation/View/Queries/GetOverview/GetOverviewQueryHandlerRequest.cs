using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Presentation.View.Queries.GetOverview
{
    public class GetOverviewQueryHandlerRequest : IRequest<Result<GetOverviewQueryHandlerResponse, InternalError>>
    {
    }
}
