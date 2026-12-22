using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetClassicThread
{
    public class GetClassicThreadQueryHandler : IRequestHandler<GetClassicThreadQueryHandlerRequest, Result<GetClassicThreadQueryHandlerResponse, InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly AccountManager _accountManager;
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;
        private readonly IVerificationService _verificationService;

        public GetClassicThreadQueryHandler(IpManager ipManager, AccountManager accountManager, BoardManager boardManager, IPostCache postCache, IVerificationService verificationService)
        {
            _ipManager = ipManager;
            _accountManager = accountManager;
            _boardManager = boardManager;
            _postCache = postCache;
            _verificationService = verificationService;
        }

        public async ValueTask<Result<GetClassicThreadQueryHandlerResponse, InternalError>> Handle(GetClassicThreadQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            if (_accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardView) == false)
            {
                return Result<GetClassicThreadQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var thread = await _postCache.GetAdaptedBoardThreadAsync(board, request.ThreadId, request.Last);

            if (thread.Key is null)
            {
                return Result<GetClassicThreadQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var verification = await _verificationService.CheckAsync(false, _ipManager.GetIpVersion(), _ipManager.GetIpNumber(), board);

            var getClassicThreadViewModel = new GetClassicThreadViewModel()
            {
                Verification = verification,
                Thread = thread.Key,
                ReplyCollection = thread.Value,
                Last = request.Last
            };

            var response = new GetClassicThreadQueryHandlerResponse()
            {
                PageViewModel = getClassicThreadViewModel
            };

            return Result<GetClassicThreadQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
