using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadBumpLock
{
    public class GetUpdateThreadBumpLockQueryHandler : IRequestHandler<GetUpdateThreadBumpLockQueryHandlerRequest, Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetUpdateThreadBumpLockQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>> Handle(GetUpdateThreadBumpLockQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadBumpLock) == false)
            {
                return Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null || post.ThreadId is not null)
            {
                return Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateThreadBumpLockViewModel = new GetUpdateThreadBumpLockViewModel()
            {
                Post = post
            };

            var response = new GetUpdateThreadBumpLockQueryHandlerResponse()
            {
                PageViewModel = getUpdateThreadBumpLockViewModel
            };

            return Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
