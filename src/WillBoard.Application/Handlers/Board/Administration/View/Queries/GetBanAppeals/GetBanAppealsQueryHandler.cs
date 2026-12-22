using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsQueryHandler : IRequestHandler<GetBanAppealsQueryHandlerRequest, Result<GetBanAppealsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IBanAppealCache _banAppealCache;

        public GetBanAppealsQueryHandler(AccountManager accountManager, IBoardCache boardCache, IBanAppealCache banAppealCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _banAppealCache = banAppealCache;
        }

        public async ValueTask<Result<GetBanAppealsQueryHandlerResponse, InternalError>> Handle(GetBanAppealsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanAppealRead) == false)
            {
                return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var banAppealLocalCount = await _banAppealCache.GetBoardCountAsync(board.BoardId);
            var pageTotal = 1;

            if (banAppealLocalCount > 0)
            {
                pageTotal = ((banAppealLocalCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var banAppealCollection = await _banAppealCache.GetBoardCollectionAsync(board.BoardId, (request.Page - 1) * 100, 100);

            var getBanAppealsViewModel = new GetBanAppealsViewModel()
            {
                Board = board,
                BanAppealCollection = banAppealCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetBanAppealsQueryHandlerResponse()
            {
                PageViewModel = getBanAppealsViewModel
            };

            return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
