using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Classes;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePost
{
    public class DeletePostCommandHandler : IRequestHandler<DeletePostCommandHandlerRequest, Status<InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPostRepository _postRepository;
        private readonly IPostCache _postCache;
        private readonly IPostService _postService;
        private readonly ILockManager _lockManager;
        private readonly ISynchronizationService _synchronizationService;
        private readonly IStorageService _storageService;

        public DeletePostCommandHandler(
            BoardManager boardManager,
            IDateTimeProvider dateTimeProvider,
            IPostRepository postRepository,
            IPostCache postCache,
            IPostService postService,
            ILockManager lockManager,
            ISynchronizationService synchronizationService,
            IStorageService storageService)
        {
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _postRepository = postRepository;
            _postCache = postCache;
            _postService = postService;
            _lockManager = lockManager;
            _synchronizationService = synchronizationService;
            _storageService = storageService;
        }

        public async ValueTask<Status<InternalError>> Handle(DeletePostCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();

            var adaptedPost = await _postCache.GetAdaptedAsync(board, request.PostId);

            var adaptedValidation = Validate(request, board, adaptedPost);

            if (adaptedValidation.Success == false)
            {
                return adaptedValidation;
            }

            var postDeleteCollection = new List<Post>();

            using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
            {
                var post = await _postRepository.ReadAsync(board.BoardId, request.PostId);

                var validation = Validate(request, board, post);

                if (validation.Success == false)
                {
                    return validation;
                }

                if (post.ThreadId is null)
                {
                    var replyCollection = await _postRepository.ReadThreadReplyCollectionAsync(board.BoardId, post.PostId);
                    postDeleteCollection.Add(post);
                    postDeleteCollection.AddRange(replyCollection);
                }
                else
                {
                    postDeleteCollection.Add(post);
                }

                await _postService.DeleteCollectionAsync(postDeleteCollection);

                foreach (var postDelete in postDeleteCollection)
                {
                    if (postDelete.File == true && postDelete.FileDeleted == false)
                    {
                        await _storageService.DeleteSourceFileAsync(board.BoardId, postDelete.FileName);
                        await _storageService.DeletePreviewFileAsync(board.BoardId, postDelete.FilePreviewName);
                    }

                    await _postCache.RemoveAdaptedAsync(board, postDelete.PostId);
                }
            }

            if (board.SynchronizationBoardAvailability == true || board.SynchronizationThreadAvailability == true)
            {
                foreach (var postDelete in postDeleteCollection)
                {
                    var presentationSynchronizationMessage = new PresentationSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Delete,
                        Data = new
                        {
                            boardId = postDelete.BoardId,
                            postId = postDelete.PostId,
                            threadId = postDelete.ThreadId
                        }
                    };

                    var inspectionSynchronizationMessage = new InspectionSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Delete,
                        Data = new
                        {
                            boardId = postDelete.BoardId,
                            postId = postDelete.PostId,
                            threadId = postDelete.ThreadId
                        }
                    };

                    _synchronizationService.Notify(presentationSynchronizationMessage, board.BoardId);
                    _synchronizationService.Notify(inspectionSynchronizationMessage, board.BoardId);
                }
            }

            return Status<InternalError>.SuccessStatus();
        }

        public Status<InternalError> Validate(DeletePostCommandHandlerRequest request, Core.Entities.Board board, Post post)
        {
            if (post is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (post.ThreadId is null)
            {
                if (board.ThreadDeleteAvailability == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadDeleteAvailability));
                }

                if (_dateTimeProvider.UtcNow < post.Creation.AddSeconds(board.ThreadDeleteTimeMinimum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadDeleteTimeMinimum));
                }

                if (_dateTimeProvider.UtcNow > post.Creation.AddSeconds(board.ThreadDeleteTimeMaximum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadDeleteTimeMaximum));
                }
            }
            else
            {
                if (board.ReplyDeleteAvailability == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyDeleteAvailability));
                }

                if (_dateTimeProvider.UtcNow < post.Creation.AddSeconds(board.ReplyDeleteTimeMinimum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyDeleteTimeMinimum));
                }

                if (_dateTimeProvider.UtcNow > post.Creation.AddSeconds(board.ReplyDeleteTimeMaximum))
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyDeleteTimeMaximum));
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
