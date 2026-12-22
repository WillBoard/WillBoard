using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Application.Models.DataModels;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Inspection.Api.Queries.GetReplies
{
    public class GetRepliesQueryHandler : IRequestHandler<GetRepliesQueryHandlerRequest, Result<GetRepliesQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly AccountManager _accountManager;
        private readonly IPostCache _postCache;

        public GetRepliesQueryHandler(BoardManager boardManager, AccountManager accountManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _accountManager = accountManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetRepliesQueryHandlerResponse, InternalError>> Handle(GetRepliesQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            if (_accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardView) == false)
            {
                return Result<GetRepliesQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

            var thread = postCollection.FirstOrDefault(p => p.PostId == request.ThreadId);

            if (thread is null)
            {
                return Result<GetRepliesQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (thread.IsThread() == false)
            {
                return Result<GetRepliesQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var replyCollection = postCollection.Where(p => p.ThreadId == request.ThreadId).OrderBy(p => p.Creation);

            if (request.Last is not null)
            {
                var lastPostDataModelCollection = replyCollection.TakeLast(request.Last.Value).Select(p => new PostDataModel(p, board, true));

                var lastResponse = new GetRepliesQueryHandlerResponse()
                {
                    DataApiModelCollection = lastPostDataModelCollection
                };

                return Result<GetRepliesQueryHandlerResponse, InternalError>.ValueResult(lastResponse);
            }

            var postDataModelCollection = replyCollection.Select(p => new PostDataModel(p, board, true));

            var response = new GetRepliesQueryHandlerResponse()
            {
                DataApiModelCollection = postDataModelCollection
            };

            return Result<GetRepliesQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
