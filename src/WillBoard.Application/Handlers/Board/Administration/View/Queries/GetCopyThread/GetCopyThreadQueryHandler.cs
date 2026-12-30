using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCopyThread
{
    public class GetCopyThreadQueryHandler : IRequestHandler<GetCopyThreadQueryHandlerRequest, Result<GetCopyThreadQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetCopyThreadQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetCopyThreadQueryHandlerResponse, InternalError>> Handle(GetCopyThreadQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetCopyThreadQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadCopy) == false)
            {
                return Result<GetCopyThreadQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null || post.ThreadId is not null)
            {
                return Result<GetCopyThreadQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var boardCollection = await _boardCache.GetCollectionAsync();

            var getCopyThreadViewModel = new GetCopyThreadViewModel()
            {
                Post = post,
                BoardCollection = boardCollection
            };

            var response = new GetCopyThreadQueryHandlerResponse()
            {
                PageViewModel = getCopyThreadViewModel
            };

            return Result<GetCopyThreadQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
