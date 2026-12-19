using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Consts;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetAuthorizations
{
    public class GetAuthorizationsQueryHandler : IRequestHandler<GetAuthorizationsQueryHandlerRequest, Result<GetAuthorizationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IAuthorizationCache _authorizationCache;

        public GetAuthorizationsQueryHandler(AccountManager accountManager, IBoardCache boardCache, IAuthorizationCache authorizationCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _authorizationCache = authorizationCache;
        }

        public async ValueTask<Result<GetAuthorizationsQueryHandlerResponse, InternalError>> Handle(GetAuthorizationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board == null)
            {
                return Result<GetAuthorizationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (!_accountManager.CheckPermission(request.BoardId, e => e.PermissionAuthorizationRead))
            {
                return Result<GetAuthorizationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var authorizationCount = await _authorizationCache.GetBoardCountAsync(board.BoardId);
            var pageMax = 1;

            if (authorizationCount > 0)
            {
                pageMax = ((authorizationCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageMax)
            {
                return Result<GetAuthorizationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var authorizationCollection = await _authorizationCache.GetBoardCollectionAsync(board.BoardId, (request.Page - 1) * 100, 100);

            var getAuthorizationsViewModel = new GetAuthorizationsViewModel()
            {
                Board = board,
                AuthorizationCollection = authorizationCollection,
                Page = request.Page,
                PageMax = pageMax
            };

            var response = new GetAuthorizationsQueryHandlerResponse()
            {
                PageViewModel = getAuthorizationsViewModel
            };

            return Result<GetAuthorizationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
