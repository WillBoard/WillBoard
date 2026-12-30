using System;
using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateAccount
{
    public class UpdateAccountCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid AccountId { get; set; }
        public AccountType Type { get; set; }
        public bool Active { get; set; }
    }
}
