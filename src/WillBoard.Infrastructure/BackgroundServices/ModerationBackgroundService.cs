using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Entities;
using WillBoard.Core.Interfaces.Caches;

namespace WillBoard.Infrastructure.BackgroundServices
{
    public class ModerationBackgroundService : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly IBoardCache _boardCache;

        public ModerationBackgroundService(
            ILogger<ModerationBackgroundService> logger,
            IBoardCache boardCache)
        {
            _logger = logger;
            _boardCache = boardCache;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{nameof(ExecuteAsync)} in {nameof(ModerationBackgroundService)} started.");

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

                            await ModerateAsync(board);
                        }
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, $"Exception occurred during {nameof(ExecuteAsync)} in {nameof(ModerationBackgroundService)}.");
                    }

                    await periodicTimer.WaitForNextTickAsync(cancellationToken);
                }
            }
        }

        private async Task ModerateAsync(Board board)
        {
        }
    }
}
