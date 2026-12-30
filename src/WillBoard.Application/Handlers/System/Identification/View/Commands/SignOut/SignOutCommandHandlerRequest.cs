using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Commands.SignOut
{
    public class SignOutCommandHandlerRequest : IRequest<Status<InternalError>>
    {
    }
}
