using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBans
{
    public class GetBansQueryHandler : IRequestHandler<GetBansQueryHandlerRequest, Result<GetBansQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;

        public GetBansQueryHandler(AccountManager accountManager, IBoardCache boardCache, IBanCache banCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetBansQueryHandlerResponse, InternalError>> Handle(GetBansQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetBansQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanRead) == false)
            {
                return Result<GetBansQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var banCount = await _banCache.GetBoardCountAsync(board.BoardId);
            var pageTotal = 1;

            if (banCount > 0)
            {
                pageTotal = ((banCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetBansQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var banCollection = await _banCache.GetBoardCollectionAsync(board.BoardId, (request.Page - 1) * 100, 100);

            var getBansViewModel = new GetBansViewModel()
            {
                Board = board,
                BanCollection = banCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetBansQueryHandlerResponse()
            {
                PageViewModel = getBansViewModel
            };

            return Result<GetBansQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
