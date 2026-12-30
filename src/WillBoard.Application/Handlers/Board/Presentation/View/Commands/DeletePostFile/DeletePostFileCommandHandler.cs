using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePostFile
{
    public class DeletePostFileCommandHandler : IRequestHandler<DeletePostFileCommandHandlerRequest, Status<InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPostRepository _postRepository;
        private readonly IPostCache _postCache;
        private readonly ILockManager _lockManager;
        private readonly IStorageService _storageService;

        public DeletePostFileCommandHandler(BoardManager boardManager, IDateTimeProvider dateTimeProvider, IPostRepository postRepository, IPostCache postCache, ILockManager lockManager, IStorageService storageService)
        {
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _postRepository = postRepository;
            _postCache = postCache;
            _lockManager = lockManager;
            _storageService = storageService;
        }

        public async ValueTask<Status<InternalError>> Handle(DeletePostFileCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            var adaptedPost = await _postCache.GetAdaptedAsync(board, request.PostId);

            var adaptedValidation = Validate(request, board, adaptedPost);

            if (adaptedValidation.Success == false)
            {
                return adaptedValidation;
            }

            using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
            {
                var post = await _postRepository.ReadAsync(board.BoardId, request.PostId);

                var validation = Validate(request, board, post);

                if (validation.Success == false)
                {
                    return validation;
                }

                await _postRepository.UpdateFileDeletedAsync(board.BoardId, adaptedPost.PostId, true);

                await _storageService.DeleteSourceFileAsync(board.BoardId, adaptedPost.FileName);
                await _storageService.DeletePreviewFileAsync(board.BoardId, adaptedPost.FilePreviewName);

                await _postCache.UpdateAdaptedFileDeletedAsync(board, adaptedPost.PostId, true);

                return Status<InternalError>.SuccessStatus();
            }
        }

        public Status<InternalError> Validate(DeletePostFileCommandHandlerRequest request, Core.Entities.Board board, Post post)
        {
            if (post is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (post.File == false || post.FileDeleted == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorNotFoundDeleteFile));
            }

            if (post.IsThread() == true)
            {
                if (board.ThreadFileDeleteAvailability == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFileDeleteAvailability));
                }

                if (_dateTimeProvider.UtcNow < post.Creation.AddSeconds(board.ThreadFileDeleteTimeMinimum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFileDeleteTimeMinimum));
                }

                if (_dateTimeProvider.UtcNow > post.Creation.AddSeconds(board.ThreadFileDeleteTimeMaximum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFileDeleteTimeMaximum));
                }
            }
            else
            {
                if (board.ReplyFileDeleteAvailability == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFileDeleteAvailability));
                }

                if (_dateTimeProvider.UtcNow < post.Creation.AddSeconds(board.ReplyFileDeleteTimeMinimum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFileDeleteTimeMinimum));
                }

                if (_dateTimeProvider.UtcNow > post.Creation.AddSeconds(board.ReplyFileDeleteTimeMaximum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFileDeleteTimeMaximum));
                }
            }

            if (post.Password != request.Password)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorPassword));
            }

            return Status<InternalError>.SuccessStatus();
        }
    }
}
