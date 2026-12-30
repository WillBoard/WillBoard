using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateInvitation
{
    public class GetCreateInvitationQueryHandler : IRequestHandler<GetCreateInvitationQueryHandlerRequest, Result<GetCreateInvitationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetCreateInvitationQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetCreateInvitationQueryHandlerResponse, InternalError>> Handle(GetCreateInvitationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetCreateInvitationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionInvitationCreate) == false)
            {
                return Result<GetCreateInvitationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateInvitationViewModel = new GetCreateInvitationViewModel()
            {
                Board = board
            };

            var response = new GetCreateInvitationQueryHandlerResponse()
            {
                PageViewModel = getCreateInvitationViewModel
            };

            return Result<GetCreateInvitationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
