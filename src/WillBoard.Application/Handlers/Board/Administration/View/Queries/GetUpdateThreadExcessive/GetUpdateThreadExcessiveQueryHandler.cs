using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadExcessive
{
    public class GetUpdateThreadExcessiveQueryHandler : IRequestHandler<GetUpdateThreadExcessiveQueryHandlerRequest, Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public GetUpdateThreadExcessiveQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>> Handle(GetUpdateThreadExcessiveQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadExcessive) == false)
            {
                return Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null || post.ThreadId is not null)
            {
                return Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateThreadExcessiveViewModel = new GetUpdateThreadExcessiveViewModel()
            {
                Post = post
            };

            var response = new GetUpdateThreadExcessiveQueryHandlerResponse()
            {
                PageViewModel = getUpdateThreadExcessiveViewModel
            };

            return Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
