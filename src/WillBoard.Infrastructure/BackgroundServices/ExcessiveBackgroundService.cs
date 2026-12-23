using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;

namespace WillBoard.Infrastructure.BackgroundServices
{
    public class ExcessiveBackgroundService : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly ILockManager _lockManager;
        private readonly IPostRepository _postRepository;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly ISynchronizationService _synchronizationService;
        private readonly IStorageService _storageService;
        private readonly IPostService _postService;

        public ExcessiveBackgroundService(
            ILogger<ExcessiveBackgroundService> logger,
            ILockManager lockManager,
            IPostRepository postRepository,
            IBoardCache boardCache,
            IPostCache postCache,
            ISynchronizationService synchronizationService,
            IStorageService storageService,
            IPostService postService)
        {
            _logger = logger;
            _lockManager = lockManager;
            _postRepository = postRepository;
            _boardCache = boardCache;
            _postCache = postCache;
            _synchronizationService = synchronizationService;
            _storageService = storageService;
            _postService = postService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{nameof(ExecuteAsync)} in {nameof(ExcessiveBackgroundService)} started.");

            using (var periodicTimer = new PeriodicTimer(TimeSpan.FromMinutes(15)))
            {
                while (cancellationToken.IsCancellationRequested == false)
                {
                    try
                    {
                        var boardCollection = await _boardCache.GetCollectionAsync();
                        foreach (var board in boardCollection)
                        {
                            if (cancellationToken.IsCancellationRequested == true)
                            {
                                break;
                            }

                            await DeleteExpiredExcessiveAsync(board);
                        }
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, $"Exception occurred during {nameof(ExecuteAsync)} in {nameof(ExcessiveBackgroundService)}.");
                    }

                    await periodicTimer.WaitForNextTickAsync(cancellationToken);
                }
            }
        }

        private async Task DeleteExpiredExcessiveAsync(Board board)
        {
            try
            {
                var postExcessiveCollection = Enumerable.Empty<Post>();

                using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
                {
                    postExcessiveCollection = await _postRepository.ReadExpiredExcessiveCollectionAsync(board.BoardId, board.ThreadExcessiveTimeMaximum);

                    if (postExcessiveCollection.Any() == false)
                    {
                        return;
                    }

                    await _postService.DeleteCollectionAsync(postExcessiveCollection);
                    await _postCache.PurgeAdaptedCollectionAsync(board.BoardId);
                }

                foreach (var postExcessive in postExcessiveCollection)
                {
                    if (postExcessive.File == false || postExcessive.FileDeleted == true)
                    {
                        continue;
                    }

                    try
                    {
                        _storageService.DeleteSourceFile(board.BoardId, postExcessive.FileName);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, $"Exception occurred during source file deletion of {postExcessive.PostId} post of {board.BoardId} board.");
                    }

                    try
                    {
                        _storageService.DeletePreviewFile(board.BoardId, postExcessive.FilePreviewName);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, $"Exception occurred during preview file deletion of {postExcessive.PostId} post of {board.BoardId} board.");
                    }
                }

                foreach (var postExcessive in postExcessiveCollection)
                {
                    var data = new
                    {
                        boardId = postExcessive.BoardId,
                        postId = postExcessive.PostId,
                        threadId = postExcessive.ThreadId
                    };

                    var presentationSynchronizationMessage = new PresentationSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Delete,
                        Data = data
                    };

                    var inspectionSynchronizationMessage = new InspectionSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Delete,
                        Data = data
                    };

                    _synchronizationService.Notify(presentationSynchronizationMessage, board.BoardId);
                    _synchronizationService.Notify(inspectionSynchronizationMessage, board.BoardId);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $"Exception occurred during {nameof(DeleteExpiredExcessiveAsync)} of {board.BoardId} board.");
            }
        }
    }
}
