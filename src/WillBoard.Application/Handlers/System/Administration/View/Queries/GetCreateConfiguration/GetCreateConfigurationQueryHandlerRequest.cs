using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateConfiguration
{
    public class GetCreateConfigurationQueryHandlerRequest : IRequest<Result<GetCreateConfigurationQueryHandlerResponse, InternalError>>
    {
    }
}
