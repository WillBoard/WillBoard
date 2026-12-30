using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBan
{
    public class GetUpdateBanQueryHandler : IRequestHandler<GetUpdateBanQueryHandlerRequest, Result<GetUpdateBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;

        public GetUpdateBanQueryHandler(AccountManager accountManager, IBoardCache boardCache, IBanCache banCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetUpdateBanQueryHandlerResponse, InternalError>> Handle(GetUpdateBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanUpdate) == false)
            {
                return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetBoardAsync(request.BoardId, request.BanId);

            if (ban is null || ban.BoardId != request.BoardId)
            {
                return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateBanViewModel = new GetUpdateBanViewModel()
            {
                Ban = ban
            };

            var response = new GetUpdateBanQueryHandlerResponse()
            {
                PageViewModel = getUpdateBanViewModel
            };

            return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
