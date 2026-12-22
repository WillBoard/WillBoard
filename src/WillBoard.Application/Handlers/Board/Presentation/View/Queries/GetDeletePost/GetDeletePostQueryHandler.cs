using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetDeletePost
{
    public class GetDeletePostQueryHandler : IRequestHandler<GetDeletePostQueryHandlerRequest, Result<GetDeletePostQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetDeletePostQueryHandler(BoardManager boardManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetDeletePostQueryHandlerResponse, InternalError>> Handle(GetDeletePostQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();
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
