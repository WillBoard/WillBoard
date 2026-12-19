using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteNavigation
{
    public class DeleteNavigationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid NavigationId { get; set; }
    }
}
