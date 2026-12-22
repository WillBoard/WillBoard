using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBan
{
    public class GetDeleteBanQueryHandler : IRequestHandler<GetDeleteBanQueryHandlerRequest, Result<GetDeleteBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;

        public GetDeleteBanQueryHandler(AccountManager accountManager, IBoardCache boardCache, IBanCache banCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetDeleteBanQueryHandlerResponse, InternalError>> Handle(GetDeleteBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanDelete) == false)
            {
                return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetBoardAsync(request.BoardId, request.BanId);

            if (ban is null || ban.BoardId != request.BoardId)
            {
                return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteBanViewModel = new GetDeleteBanViewModel()
            {
                Ban = ban
            };

            var response = new GetDeleteBanQueryHandlerResponse()
            {
                PageViewModel = getDeleteBanViewModel
            };

            return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
