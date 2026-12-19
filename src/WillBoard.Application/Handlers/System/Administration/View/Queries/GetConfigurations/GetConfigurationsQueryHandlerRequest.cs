using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetConfigurations
{
    public class GetConfigurationsQueryHandlerRequest : IRequest<Result<GetConfigurationsQueryHandlerResponse, InternalError>>
    {
    }
}
