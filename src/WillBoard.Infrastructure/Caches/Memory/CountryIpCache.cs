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
    public class CountryIpCache : ICountryIpCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ICountryIpRepository _countryIpRepository;
        private readonly ILockManager _lockManager;
        private readonly ICancellationTokenManager _cancellationTokenManager;

        public CountryIpCache(IMemoryCache memoryCache, ICountryIpRepository countryIpRepository, ILockManager lockManager, ICancellationTokenManager cancellationTokenManager)
        {
            _memoryCache = memoryCache;
            _countryIpRepository = countryIpRepository;
            _lockManager = lockManager;
            _cancellationTokenManager = cancellationTokenManager;
        }

        public async Task<CountryIp> GetAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            if (_memoryCache.TryGetValue($"{nameof(CountryIp)}_{ipVersion}_{ipNumber}", out CountryIp countryIp) == true)
            {
                return countryIp;
            }
            else
            {
                using (await _lockManager.GetCountryIpLockAsync($"Cache_Get_{ipVersion}_{ipNumber}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(CountryIp)}_{ipVersion}_{ipNumber}", out countryIp) == true)
                    {
                        return countryIp;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetCountryIpCancellationTokenSource("Cache_Get");

                    countryIp = await _countryIpRepository.ReadAsync(ipVersion, ipNumber);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.High,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(3)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(CountryIp)}_{ipVersion}_{ipNumber}", countryIp, memoryCacheEntryOptions);

                    return countryIp;
                }
            }
        }

        public async Task RemoveAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            using (await _lockManager.GetCountryIpLockAsync($"Cache_Get_{ipVersion}_{ipNumber}"))
            {
                _memoryCache.Remove($"{nameof(CountryIp)}_{ipVersion}_{ipNumber}");
            }
        }

        public async Task PurgeAsync()
        {
            _cancellationTokenManager.RemoveCountryIpCancellationTokenSource("Cache_Get");
        }
    }
}
