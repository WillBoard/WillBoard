using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Queries.GetSignIn
{
    public class GetSignInQueryHandler : IRequestHandler<GetSignInQueryHandlerRequest, Result<GetSignInQueryHandlerResponse, InternalError>>
    {
        public ValueTask<Result<GetSignInQueryHandlerResponse, InternalError>> Handle(GetSignInQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var response = new GetSignInQueryHandlerResponse();

            return ValueTask.FromResult(Result<GetSignInQueryHandlerResponse, InternalError>.ValueResult(response));
        }
    }
}
