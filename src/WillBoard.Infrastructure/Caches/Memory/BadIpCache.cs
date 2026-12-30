using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Repositories;

namespace WillBoard.Infrastructure.Caches.Memory
{
    public class BadIpCache : IBadIpCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IBadIpRepository _badIpRepository;
        private readonly ILockManager _lockManager;
        private readonly ICancellationTokenManager _cancellationTokenManager;

        public BadIpCache(IMemoryCache memoryCache, IBadIpRepository badIpRepository, ILockManager lockManager, ICancellationTokenManager cancellationTokenManager)
        {
            _memoryCache = memoryCache;
            _badIpRepository = badIpRepository;
            _lockManager = lockManager;
            _cancellationTokenManager = cancellationTokenManager;
        }

        public async Task<BadIp> GetAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            if (_memoryCache.TryGetValue($"{nameof(BadIp)}_{ipVersion}_{ipNumber}", out BadIp badIp) == true)
            {
                return badIp;
            }
            else
            {
                using (await _lockManager.GetBadIpLockAsync($"Cache_Get_{ipVersion}_{ipNumber}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(BadIp)}_{ipVersion}_{ipNumber}", out badIp) == true)
                    {
                        return badIp;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetBadIpCancellationTokenSource("Cache_Get");

                    badIp = await _badIpRepository.ReadAsync(ipVersion, ipNumber);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.High,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(3)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(BadIp)}_{ipVersion}_{ipNumber}", badIp, memoryCacheEntryOptions);

                    return badIp;
                }
            }
        }

        public async Task RemoveAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            using (await _lockManager.GetBadIpLockAsync($"Cache_Get_{ipVersion}_{ipNumber}"))
            {
                _memoryCache.Remove($"{nameof(BadIp)}_{ipVersion}_{ipNumber}");
            }
        }

        public async Task PurgeAsync()
        {
            _cancellationTokenManager.RemoveBadIpCancellationTokenSource("Cache_Get");
        }
    }
}
