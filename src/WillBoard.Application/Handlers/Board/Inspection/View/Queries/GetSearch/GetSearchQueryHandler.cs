using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetSearch
{
    public class GetSearchQueryHandler : IRequestHandler<GetSearchQueryHandlerRequest, Result<GetSearchQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetSearchQueryHandler(AccountManager accountManager, BoardManager boardManager, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetSearchQueryHandlerResponse, InternalError>> Handle(GetSearchQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            if (_accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardView) == false)
            {
                return Result<GetSearchQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (board.SearchAvailability == false)
            {
                return Result<GetSearchQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var postCollection = await _postCache.GetAdaptedSearchAsync(board, request.PostId, request.ThreadId, request.Message, request.File, request.Type, request.Order);

            var getSearchViewModel = new GetSearchViewModel()
            {
                SearchCollection = postCollection,
                PostId = request.PostId,
                ThreadId = request.ThreadId,
                Message = request.Message,
                File = request.File,
                Type = request.Type,
                Order = request.Order,
            };

            var response = new GetSearchQueryHandlerResponse()
            {
                PageViewModel = getSearchViewModel
            };

            return Result<GetSearchQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
