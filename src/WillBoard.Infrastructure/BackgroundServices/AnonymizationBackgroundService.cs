using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Entities;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Repositories;

namespace WillBoard.Infrastructure.BackgroundServices
{
    public class AnonymizationBackgroundService : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly ILockManager _lockManager;
        private readonly IPostRepository _postRepository;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public AnonymizationBackgroundService(
            ILogger<AnonymizationBackgroundService> logger,
            ILockManager lockManager,
            IPostRepository postRepository,
            IBoardCache boardCache,
            IPostCache postCache)
        {
            _logger = logger;
            _lockManager = lockManager;
            _postRepository = postRepository;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{nameof(ExecuteAsync)} in {nameof(AnonymizationBackgroundService)} started.");

            using (var periodicTimer = new PeriodicTimer(TimeSpan.FromHours(1)))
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

                            if (board.AnonymizationAvailability == false)
                            {
                                continue;
                            }

                            await AnonymizeBoardAsync(board);
                        }
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, $"Exception occurred during {nameof(ExecuteAsync)} in {nameof(AnonymizationBackgroundService)}.");
                    }

                    await periodicTimer.WaitForNextTickAsync(cancellationToken);
                }
            }
        }

        private async Task AnonymizeBoardAsync(Board board)
        {
            try
            {
                using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
                {
                    var postCollection = await _postRepository.ReadUnanonymizedCollectionAsync(board.BoardId, board.AnonymizationTimeMaximum);

                    if (postCollection.Any() == true)
                    {
                        await _postRepository.AnonymizeCollectionAsync(postCollection);
                        await _postCache.PurgeAdaptedCollectionAsync(board.BoardId);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $"Exception occurred during {nameof(AnonymizeBoardAsync)} of {board.BoardId} board.");
            }
        }
    }
}
