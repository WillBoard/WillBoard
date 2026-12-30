using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeactivateAccountAuthentication
{
    public class DeactivateAccountAuthenticationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid AccountId { get; set; }
        public Guid AuthenticationId { get; set; }
    }
}
