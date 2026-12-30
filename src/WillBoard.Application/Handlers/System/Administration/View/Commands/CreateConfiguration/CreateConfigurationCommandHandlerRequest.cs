using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateConfiguration
{
    public class CreateConfigurationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public ConfigurationType Type { get; set; }
    }
}
