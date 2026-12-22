using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeletePostFile
{
    public class GetDeletePostFileQueryHandler : IRequestHandler<GetDeletePostFileQueryHandlerRequest, Result<GetDeletePostFileQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetDeletePostFileQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetDeletePostFileQueryHandlerResponse, InternalError>> Handle(GetDeletePostFileQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeletePostFileQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionPostDeleteFile) == false)
            {
                return Result<GetDeletePostFileQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null)
            {
                return Result<GetDeletePostFileQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (post.File == false || post.FileDeleted == true)
            {
                return Result<GetDeletePostFileQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeletePostFileViewModel = new GetDeletePostFileViewModel()
            {
                Post = post
            };

            var response = new GetDeletePostFileQueryHandlerResponse()
            {
                PageViewModel = getDeletePostFileViewModel
            };

            return Result<GetDeletePostFileQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
