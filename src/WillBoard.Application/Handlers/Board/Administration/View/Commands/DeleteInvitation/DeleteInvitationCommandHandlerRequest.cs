using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteInvitation
{
    public class DeleteInvitationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public Guid InvitationId { get; set; }
    }
}
