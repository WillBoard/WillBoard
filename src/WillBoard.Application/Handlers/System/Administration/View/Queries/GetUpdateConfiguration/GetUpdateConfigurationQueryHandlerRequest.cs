using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateConfiguration
{
    public class GetUpdateConfigurationQueryHandlerRequest : IRequest<Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>>
    {
        public string Key { get; set; }
    }
}
