using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBoard
{
    public class GetUpdateBoardQueryHandler : IRequestHandler<GetUpdateBoardQueryHandlerRequest, Result<GetUpdateBoardQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetUpdateBoardQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetUpdateBoardQueryHandlerResponse, InternalError>> Handle(GetUpdateBoardQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetUpdateBoardQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBoardUpdate) == false)
            {
                return Result<GetUpdateBoardQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getUpdateBoardViewModel = new GetUpdateBoardViewModel()
            {
                Board = board
            };

            var response = new GetUpdateBoardQueryHandlerResponse()
            {
                PageViewModel = getUpdateBoardViewModel
            };

            return Result<GetUpdateBoardQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
