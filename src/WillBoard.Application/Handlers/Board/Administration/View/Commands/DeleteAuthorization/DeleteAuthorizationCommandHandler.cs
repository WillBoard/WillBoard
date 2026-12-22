using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteAuthorization
{
    public class DeleteAuthorizationCommandHandler : IRequestHandler<DeleteAuthorizationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IAuthorizationRepository _authorizationRepository;
        private readonly IBoardCache _boardCache;
        private readonly IAuthorizationCache _authorizationCache;

        public DeleteAuthorizationCommandHandler(AccountManager accountManager, IAuthorizationRepository authorizationRepository, IBoardCache boardCache, IAuthorizationCache authorizationCache)
        {
            _accountManager = accountManager;
            _authorizationRepository = authorizationRepository;
            _boardCache = boardCache;
            _authorizationCache = authorizationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteAuthorizationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);
            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionAuthorizationDelete) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var authorization = await _authorizationCache.GetBoardAsync(request.BoardId, request.AuthorizationId);
            if (authorization is null || authorization.BoardId != request.BoardId)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _authorizationRepository.DeleteAsync(authorization.AuthorizationId);

            await _authorizationCache.RemoveAccountCollectionAsync(authorization.AccountId);
            await _authorizationCache.RemoveBoardAsync(board.BoardId, authorization.AuthorizationId);
            await _authorizationCache.PurgeBoardCollectionAsync(board.BoardId);
            await _authorizationCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
