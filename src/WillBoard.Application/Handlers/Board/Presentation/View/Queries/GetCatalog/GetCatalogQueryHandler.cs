using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCatalog
{
    public class GetCatalogQueryHandler : IRequestHandler<GetCatalogQueryHandlerRequest, Result<GetCatalogQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetCatalogQueryHandler(BoardManager boardManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetCatalogQueryHandlerResponse, InternalError>> Handle(GetCatalogQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            if (board.CatalogAvailability == false)
            {
                return Result<GetCatalogQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            IEnumerable<Post> postCollection = await _postCache.GetAdaptedCollectionAsync(board);

            var threadCollection = postCollection.Where(p => p.ThreadId is null).OrderByDescending(p => p.Pin).ThenByDescending(p => p.Bump);

            var getCatalogViewModel = new GetCatalogViewModel()
            {
                ThreadCollection = threadCollection
            };

            var response = new GetCatalogQueryHandlerResponse()
            {
                PageViewModel = getCatalogViewModel
            };

            return Result<GetCatalogQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
