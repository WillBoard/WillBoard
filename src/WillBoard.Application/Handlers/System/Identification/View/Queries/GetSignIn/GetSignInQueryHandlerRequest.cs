using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Queries.GetSignIn
{
    public class GetSignInQueryHandlerRequest : IRequest<Result<GetSignInQueryHandlerResponse, InternalError>>
    {
    }
}
