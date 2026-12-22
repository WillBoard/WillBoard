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

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetReplies
{
    public class GetRepliesQueryHandler : IRequestHandler<GetRepliesQueryHandlerRequest, Result<GetRepliesQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetRepliesQueryHandler(BoardManager boardManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetRepliesQueryHandlerResponse, InternalError>> Handle(GetRepliesQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();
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
                var lastPostDataModelCollection = replyCollection.TakeLast(request.Last.Value).Select(p => new PostDataModel(p, board, false));

                var lastResponse = new GetRepliesQueryHandlerResponse()
                {
                    DataApiModelCollection = lastPostDataModelCollection
                };

                return Result<GetRepliesQueryHandlerResponse, InternalError>.ValueResult(lastResponse);
            }

            var postDataModelCollection = replyCollection.Select(p => new PostDataModel(p, board, false));

            var response = new GetRepliesQueryHandlerResponse()
            {
                DataApiModelCollection = postDataModelCollection
            };

            return Result<GetRepliesQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
