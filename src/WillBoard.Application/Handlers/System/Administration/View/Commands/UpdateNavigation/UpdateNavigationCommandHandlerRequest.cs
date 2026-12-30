using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateNavigation
{
    public class UpdateNavigationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid NavigationId { get; set; }
        public int Priority { get; set; }
        public string Icon { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public bool NewTab { get; set; }
    }
}
