using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.AcceptAccountInvitation
{
    public class AcceptAccountInvitationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid AccountId { get; set; }
        public Guid InvitationId { get; set; }
    }
}
