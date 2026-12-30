using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateNavigation
{
    public class CreateNavigationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public int Priority { get; set; }
        public string Icon { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public bool NewTab { get; set; }
    }
}
