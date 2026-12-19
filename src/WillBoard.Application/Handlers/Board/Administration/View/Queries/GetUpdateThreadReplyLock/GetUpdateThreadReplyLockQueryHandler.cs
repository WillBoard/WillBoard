using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Consts;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadReplyLock
{
    public class GetUpdateThreadReplyLockQueryHandler : IRequestHandler<GetUpdateThreadReplyLockQueryHandlerRequest, Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetUpdateThreadReplyLockQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>> Handle(GetUpdateThreadReplyLockQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board == null)
            {
                return Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (!_accountManager.CheckPermission(request.BoardId, e => e.PermissionThreadReplyLock))
            {
                return Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post == null || post.ThreadId != null)
            {
                return Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateThreadReplyLockViewModel = new GetUpdateThreadReplyLockViewModel()
            {
                Post = post
            };

            var response = new GetUpdateThreadReplyLockQueryHandlerResponse()
            {
                PageViewModel = getUpdateThreadReplyLockViewModel
            };

            return Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
