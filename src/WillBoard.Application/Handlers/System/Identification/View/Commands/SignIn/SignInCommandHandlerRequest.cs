using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Commands.SignIn
{
    public class SignInCommandHandlerRequest : IRequest<Result<SignInCommandHandlerResponse, InternalError>>
    {
        public Guid AccountId { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string VerificationKey { get; set; }
        public string VerificationValue { get; set; }
    }
}
