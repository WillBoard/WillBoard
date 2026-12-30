using System.Collections.Generic;
using System.Linq;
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
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeletePost
{
    public class DeletePostCommandHandler : IRequestHandler<DeletePostCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IPostService _postService;
        private readonly IStorageService _storageService;
        private readonly ISynchronizationService _synchronizationService;
        private readonly ILockManager _lockManager;

        public DeletePostCommandHandler(
            AccountManager accountManager,
            IBoardCache boardCache,
            IPostCache postCache,
            IPostService postService,
            IStorageService storageService,
            ISynchronizationService synchronizationService,
            ILockManager lockManager)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
            _postService = postService;
            _storageService = storageService;
            _synchronizationService = synchronizationService;
            _lockManager = lockManager;
        }

        public async ValueTask<Status<InternalError>> Handle(DeletePostCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionPostDelete) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var postDeleteCollection = new List<Post>();

            using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
            {
                var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

                var thread = postCollection.FirstOrDefault(p => p.PostId == request.PostId);

                if (thread is null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
                }

                postDeleteCollection.Add(thread);

                var replyCollection = postCollection.Where(p => p.ThreadId == request.PostId);

                postDeleteCollection.AddRange(replyCollection);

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
    }
}
