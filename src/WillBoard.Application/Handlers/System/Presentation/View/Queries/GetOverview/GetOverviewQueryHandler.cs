using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Presentation.View.Queries.GetOverview
{
    public class GetOverviewQueryHandler : IRequestHandler<GetOverviewQueryHandlerRequest, Result<GetOverviewQueryHandlerResponse, InternalError>>
    {
        public ValueTask<Result<GetOverviewQueryHandlerResponse, InternalError>> Handle(GetOverviewQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var response = new GetOverviewQueryHandlerResponse();

            return ValueTask.FromResult(Result<GetOverviewQueryHandlerResponse, InternalError>.ValueResult(response));
        }
    }
}
