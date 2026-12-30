using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeletePost
{
    public class GetDeletePostQueryHandler : IRequestHandler<GetDeletePostQueryHandlerRequest, Result<GetDeletePostQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetDeletePostQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetDeletePostQueryHandlerResponse, InternalError>> Handle(GetDeletePostQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeletePostQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionPostDelete) == false)
            {
                return Result<GetDeletePostQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null)
            {
                return Result<GetDeletePostQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeletePostViewModel = new GetDeletePostViewModel()
            {
                Post = post
            };

            var response = new GetDeletePostQueryHandlerResponse()
            {
                PageViewModel = getDeletePostViewModel
            };

            return Result<GetDeletePostQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
