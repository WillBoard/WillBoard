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

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetPost
{
    public class GetPostQueryHandler : IRequestHandler<GetPostQueryHandlerRequest, Result<GetPostQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetPostQueryHandler(BoardManager boardManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetPostQueryHandlerResponse, InternalError>> Handle(GetPostQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();
            var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

            var post = postCollection.FirstOrDefault(p => p.PostId == request.PostId);

            if (post is null)
            {
                return Result<GetPostQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var postDataModel = new PostDataModel(post, board, false);

            var response = new GetPostQueryHandlerResponse()
            {
                DataApiModel = postDataModel
            };

            return Result<GetPostQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
