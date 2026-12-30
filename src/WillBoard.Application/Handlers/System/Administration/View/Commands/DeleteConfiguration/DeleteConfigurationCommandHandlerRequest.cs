using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteConfiguration
{
    public class DeleteConfigurationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string Key { get; set; }
    }
}
