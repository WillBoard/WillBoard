using System;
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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteIpPosts
{
    public class DeleteIpPostsCommandHandler : IRequestHandler<DeleteIpPostsCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IPostService _postService;
        private readonly IStorageService _storageService;
        private readonly ISynchronizationService _synchronizationService;
        private readonly ILockManager _lockManager;

        public DeleteIpPostsCommandHandler(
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

        public async ValueTask<Status<InternalError>> Handle(DeleteIpPostsCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            if (UInt128.TryParse(request.IpNumber, out UInt128 ipNumber) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
            }

            if (ipNumber == 0)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
            }

            var boardCollection = await _boardCache.GetCollectionAsync();

            foreach (var board in boardCollection)
            {
                var postDeleteCollection = new List<Post>();

                using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
                {
                    var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

                    var postDeleteThreadCollection = postCollection.Where(p => p.IpVersion == request.IpVersion && p.IpNumber == ipNumber && p.ThreadId is null);

                    postDeleteCollection.AddRange(postDeleteThreadCollection);

                    var postDeleteReplyCollection = postCollection.Where(p => p.IpVersion == request.IpVersion && p.IpNumber == ipNumber && p.ThreadId is not null);

                    postDeleteCollection.AddRange(postDeleteReplyCollection);

                    foreach (var postDeleteThread in postDeleteThreadCollection)
                    {
                        var replyCollection = postCollection.Where(p => p.ThreadId == postDeleteThread.PostId);
                        postDeleteCollection.AddRange(replyCollection);
                    }

                    postDeleteCollection = postDeleteCollection.DistinctBy(p => p.PostId).ToList();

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
            }

            return Status<InternalError>.SuccessStatus();
        }
    }
}
