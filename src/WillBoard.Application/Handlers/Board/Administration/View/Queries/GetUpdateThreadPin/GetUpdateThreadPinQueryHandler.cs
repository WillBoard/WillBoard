using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadPin
{
    public class GetUpdateThreadPinQueryHandler : IRequestHandler<GetUpdateThreadPinQueryHandlerRequest, Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetUpdateThreadPinQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>> Handle(GetUpdateThreadPinQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadPin) == false)
            {
                return Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null || post.ThreadId is not null)
            {
                return Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateThreadPinViewModel = new GetUpdateThreadPinViewModel()
            {
                Post = post
            };

            var response = new GetUpdateThreadPinQueryHandlerResponse()
            {
                PageViewModel = getUpdateThreadPinViewModel
            };

            return Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
