using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteBoard
{
    public class DeleteBoardCommandHandler : IRequestHandler<DeleteBoardCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardRepository _boardRepository;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;
        private readonly IBanAppealCache _banAppealCache;
        private readonly IInvitationCache _invitationCache;
        private readonly IAuthorizationCache _authorizationCache;
        private readonly IReportCache _reportCache;
        private readonly IVerificationCache _verificationCache;
        private readonly IPostCache _postCache;
        private readonly IStorageService _storageService;

        public DeleteBoardCommandHandler(
            AccountManager accountManager,
            IBoardRepository boardRepository,
            IBoardCache boardCache,
            IBanCache banCache,
            IBanAppealCache banAppealCache,
            IInvitationCache invitationCache,
            IAuthorizationCache authorizationCache,
            IReportCache reportCache,
            IVerificationCache verificationCache,
            IPostCache postCache,
            IStorageService storageService)
        {
            _accountManager = accountManager;
            _boardRepository = boardRepository;
            _boardCache = boardCache;
            _banCache = banCache;
            _banAppealCache = banAppealCache;
            _invitationCache = invitationCache;
            _authorizationCache = authorizationCache;
            _reportCache = reportCache;
            _verificationCache = verificationCache;
            _postCache = postCache;
            _storageService = storageService;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteBoardCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBoardDelete) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            await _boardRepository.DeleteAsync(board.BoardId);

            await _storageService.DeleteBoardDirectoryAsync(board.BoardId);

            await _postCache.PurgeAdaptedCollectionAsync(board.BoardId);

            await _boardCache.RemoveCollectionAsync();

            await _authorizationCache.PurgeAccountCollectionAsync();
            await _authorizationCache.PurgeBoardAsync(board.BoardId);
            await _authorizationCache.PurgeBoardCollectionAsync(board.BoardId);
            await _authorizationCache.RemoveBoardCountAsync(board.BoardId);

            await _invitationCache.PurgeAccountAsync();
            await _invitationCache.PurgeAccountCollectionAsync();
            await _invitationCache.PurgeAccountCountAsync();
            await _invitationCache.PurgeBoardAsync(board.BoardId);
            await _invitationCache.PurgeBoardCollectionAsync(board.BoardId);
            await _invitationCache.RemoveBoardCountAsync(board.BoardId);

            await _banCache.PurgeBoardAsync(board.BoardId);
            await _banCache.PurgeBoardCollectionAsync(board.BoardId);
            await _banCache.PurgeBoardUnexpiredCollectionAsync(board.BoardId);
            await _banCache.RemoveBoardCountAsync(board.BoardId);

            await _banAppealCache.PurgeBoardAsync(board.BoardId);
            await _banAppealCache.PurgeBoardBanCollectionAsync(board.BoardId);
            await _banAppealCache.PurgeBoardCollectionAsync(board.BoardId);
            await _banAppealCache.RemoveBoardCountAsync(board.BoardId);

            await _reportCache.PurgeBoardAsync(board.BoardId);
            await _reportCache.PurgeBoardIpCollectionAsync(board.BoardId);
            await _reportCache.PurgeBoardCollectionAsync(board.BoardId);
            await _reportCache.RemoveBoardCountAsync(board.BoardId);

            await _reportCache.PurgeSystemAsync();
            await _reportCache.PurgeSystemIpCollectionAsync();
            await _reportCache.PurgeSystemCollectionAsync();
            await _reportCache.RemoveSystemCountAsync();

            await _verificationCache.PurgeBoardUnexpiredCollectionAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
