using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetVerification
{
    public class GetVerificationQueryHandler : IRequestHandler<GetVerificationQueryHandlerRequest, Result<GetVerificationQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IpManager _ipManager;
        private readonly IVerificationService _verificationService;

        public GetVerificationQueryHandler(BoardManager boardManager, IpManager ipManager, IVerificationService verificationService)
        {
            _boardManager = boardManager;
            _ipManager = ipManager;
            _verificationService = verificationService;
        }

        public async ValueTask<Result<GetVerificationQueryHandlerResponse, InternalError>> Handle(GetVerificationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var verification = await _verificationService.CheckAsync(request.Thread, _ipManager.GetIpVersion(), _ipManager.GetIpNumber(), _boardManager.GetBoard());

            var response = new GetVerificationQueryHandlerResponse()
            {
                DataApiModel = verification
            };

            return Result<GetVerificationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
