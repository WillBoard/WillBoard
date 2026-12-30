using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Application.Models.DataModels;
using WillBoard.Core.Classes;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Services;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.CopyThread
{
    public class CopyThreadCommandHandler : IRequestHandler<CopyThreadCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IPostService _postService;
        private readonly IStorageService _storageService;
        private readonly MarkupService _markupService;
        private readonly ISynchronizationService _synchronizationService;

        public CopyThreadCommandHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache, IPostService postService, IStorageService storageService, MarkupService markupService, ISynchronizationService synchronizationService)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
            _postService = postService;
            _storageService = storageService;
            _markupService = markupService;
            _synchronizationService = synchronizationService;
        }

        public async ValueTask<Status<InternalError>> Handle(CopyThreadCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadCopy) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

            var thread = postCollection.FirstOrDefault(p => p.PostId == request.PostId);

            if (thread is null || thread.ThreadId is not null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var destinationBoard = await _boardCache.GetAsync(request.DestinationBoardId);

            if (destinationBoard is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(destinationBoard.BoardId, a => a.PermissionThreadCopy) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (board.BoardId == destinationBoard.BoardId)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            var copyThread = new Post(thread);
            copyThread.BoardId = destinationBoard.BoardId;
            copyThread.MessageStatic = _markupService.MarkupStaticCustomEncode(_markupService.MarkupStaticEncode(copyThread.MessageRaw), destinationBoard.MarkupStaticCustomCollection);

            var threadId = await _postService.CreateAsync(copyThread);

            var insertedPostIdCollection = new List<int>();
            insertedPostIdCollection.Add(threadId);

            if (thread.File == true && thread.FileDeleted == false)
            {
                await _storageService.CopySourceFileAsync(thread.BoardId, thread.FileName, copyThread.BoardId, copyThread.FileName);
                await _storageService.CopyPreviewFileAsync(thread.BoardId, thread.FilePreviewName, copyThread.BoardId, copyThread.FilePreviewName);
            }

            var replyCollection = postCollection.Where(p => p.ThreadId == thread.PostId);

            foreach (var reply in replyCollection)
            {
                var copyReply = new Post(reply);
                copyReply.BoardId = destinationBoard.BoardId;
                copyReply.ThreadId = threadId;
                copyReply.MessageStatic = _markupService.MarkupStaticCustomEncode(_markupService.MarkupStaticEncode(copyReply.MessageRaw), destinationBoard.MarkupStaticCustomCollection);

                var copyReplyId = await _postService.CreateAsync(copyReply);
                insertedPostIdCollection.Add(copyReplyId);

                if (reply.File == true && reply.FileDeleted == false)
                {
                    await _storageService.CopySourceFileAsync(reply.BoardId, reply.FileName, copyReply.BoardId, copyReply.FileName);
                    await _storageService.CopyPreviewFileAsync(reply.BoardId, reply.FilePreviewName, copyReply.BoardId, copyReply.FilePreviewName);
                }
            }

            await _postCache.PurgeAdaptedCollectionAsync(destinationBoard.BoardId);

            foreach (var insertedPostId in insertedPostIdCollection)
            {
                var insertedPost = await _postCache.GetAdaptedAsync(destinationBoard, insertedPostId);
                if (insertedPost is not null)
                {
                    var presentationSynchronizationMessage = new PresentationSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Create,
                        Data = new PostDataModel(insertedPost, destinationBoard, false)
                    };

                    var inspectionSynchronizationMessage = new InspectionSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Create,
                        Data = new PostDataModel(insertedPost, destinationBoard, true)
                    };

                    _synchronizationService.Notify(presentationSynchronizationMessage, destinationBoard.BoardId);
                    _synchronizationService.Notify(inspectionSynchronizationMessage, destinationBoard.BoardId);
                }
            }

            return Status<InternalError>.SuccessStatus();
        }
    }
}
