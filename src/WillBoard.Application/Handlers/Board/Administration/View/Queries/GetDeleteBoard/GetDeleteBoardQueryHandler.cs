using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBoard
{
    public class GetDeleteBoardQueryHandler : IRequestHandler<GetDeleteBoardQueryHandlerRequest, Result<GetDeleteBoardQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetDeleteBoardQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetDeleteBoardQueryHandlerResponse, InternalError>> Handle(GetDeleteBoardQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeleteBoardQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBoardDelete) == false)
            {
                return Result<GetDeleteBoardQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getDeleteBoardViewModel = new GetDeleteBoardViewModel()
            {
                Board = board
            };

            var response = new GetDeleteBoardQueryHandlerResponse()
            {
                PageViewModel = getDeleteBoardViewModel
            };

            return Result<GetDeleteBoardQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
