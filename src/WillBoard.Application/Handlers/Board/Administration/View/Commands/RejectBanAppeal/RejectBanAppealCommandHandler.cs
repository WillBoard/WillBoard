using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.RejectBanAppeal
{
    public class RejectBanAppealCommandHandler : IRequestHandler<RejectBanAppealCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanAppealRepository _banAppealRepository;
        private readonly IBoardCache _boardCache;
        private readonly IBanAppealCache _banAppealCache;

        public RejectBanAppealCommandHandler(AccountManager accountManager, IBanAppealRepository banAppealRepository, IBoardCache boardCache, IBanAppealCache banAppealCache)
        {
            _accountManager = accountManager;
            _banAppealRepository = banAppealRepository;
            _boardCache = boardCache;
            _banAppealCache = banAppealCache;
        }

        public async ValueTask<Status<InternalError>> Handle(RejectBanAppealCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);
            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanAppealReject) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var banAppeal = await _banAppealCache.GetBoardAsync(board.BoardId, request.BanAppealId);
            if (banAppeal is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _banAppealRepository.DeleteAsync(banAppeal.BanAppealId);

            await _banAppealCache.RemoveBoardAsync(board.BoardId, banAppeal.BanAppealId);
            await _banAppealCache.RemoveBoardBanCollectionAsync(board.BoardId, banAppeal.BanId);
            await _banAppealCache.PurgeBoardCollectionAsync(board.BoardId);
            await _banAppealCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
