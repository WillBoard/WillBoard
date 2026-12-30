using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetInvitations
{
    public class GetInvitationsQueryHandler : IRequestHandler<GetInvitationsQueryHandlerRequest, Result<GetInvitationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IInvitationCache _invitationCache;

        public GetInvitationsQueryHandler(AccountManager accountManager, IBoardCache boardCache, IInvitationCache invitationCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _invitationCache = invitationCache;
        }

        public async ValueTask<Result<GetInvitationsQueryHandlerResponse, InternalError>> Handle(GetInvitationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionInvitationRead) == false)
            {
                return Result<GetInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var invitationCount = await _invitationCache.GetBoardCountAsync(board.BoardId);
            var pageTotal = 1;

            if (invitationCount > 0)
            {
                pageTotal = ((invitationCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var invitationCollection = await _invitationCache.GetBoardCollectionAsync(board.BoardId, (request.Page - 1) * 100, 100);

            var getInvitationsViewModel = new GetInvitationsViewModel()
            {
                Board = board,
                InvitationCollection = invitationCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetInvitationsQueryHandlerResponse()
            {
                PageViewModel = getInvitationsViewModel
            };

            return Result<GetInvitationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
