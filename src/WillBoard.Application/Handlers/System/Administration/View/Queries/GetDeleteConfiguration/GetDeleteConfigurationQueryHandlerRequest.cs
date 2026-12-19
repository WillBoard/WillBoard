using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteConfiguration
{
    public class GetDeleteConfigurationQueryHandlerRequest : IRequest<Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>>
    {
        public string Key { get; set; }
    }
}
