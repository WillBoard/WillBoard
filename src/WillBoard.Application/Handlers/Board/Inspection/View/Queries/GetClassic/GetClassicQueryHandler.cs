using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetClassic
{
    public class GetClassicQueryHandler : IRequestHandler<GetClassicQueryHandlerRequest, Result<GetClassicQueryHandlerResponse, InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly AccountManager _accountManager;
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;
        private readonly IVerificationService _verificationService;

        public GetClassicQueryHandler(IpManager ipManager, AccountManager accountManager, BoardManager boardManager, IPostCache postCache, IVerificationService verificationService)
        {
            _ipManager = ipManager;
            _accountManager = accountManager;
            _boardManager = boardManager;
            _postCache = postCache;
            _verificationService = verificationService;
        }

        public async ValueTask<Result<GetClassicQueryHandlerResponse, InternalError>> Handle(GetClassicQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            if (_accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardView) == false)
            {
                return Result<GetClassicQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (request.Page < 1)
            {
                return Result<GetClassicQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var pageTotal = await _postCache.GetAdaptedBoardPageTotalAsync(board);

            if (request.Page > pageTotal)
            {
                return Result<GetClassicQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var postDictionary = await _postCache.GetAdaptedBoardAsync(board, request.Page);

            var verification = await _verificationService.CheckAsync(true, _ipManager.GetIpVersion(), _ipManager.GetIpNumber(), board);

            var getClassicViewModel = new GetClassicViewModel()
            {
                Verification = verification,
                PostDictionary = postDictionary,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetClassicQueryHandlerResponse()
            {
                PageViewModel = getClassicViewModel
            };

            return Result<GetClassicQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
