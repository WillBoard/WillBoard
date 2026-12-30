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

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeletePostFile
{
    public class DeletePostFileCommandHandler : IRequestHandler<DeletePostFileCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IPostRepository _postRepository;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IStorageService _storageService;

        public DeletePostFileCommandHandler(AccountManager accountManager, IPostRepository postRepository, IBoardCache boardCache, IPostCache postCache, IStorageService storageService)
        {
            _accountManager = accountManager;
            _postRepository = postRepository;
            _boardCache = boardCache;
            _postCache = postCache;
            _storageService = storageService;
        }

        public async ValueTask<Status<InternalError>> Handle(DeletePostFileCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionPostDeleteFile) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (post.File == false || post.FileDeleted == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorNotFoundDeleteFile));
            }

            await _postRepository.UpdateFileDeletedAsync(board.BoardId, post.PostId, true);

            await _storageService.DeleteSourceFileAsync(board.BoardId, post.FileName);
            await _storageService.DeletePreviewFileAsync(board.BoardId, post.FilePreviewName);

            await _postCache.UpdateAdaptedFileDeletedAsync(board, post.PostId, true);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
