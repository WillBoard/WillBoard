using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateAccount
{
    public class CreateAccountCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string Password { get; set; }
        public AccountType Type { get; set; }
        public bool Active { get; set; }
    }
}
