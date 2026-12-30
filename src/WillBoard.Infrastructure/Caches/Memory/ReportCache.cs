using System;
using System.Collections.Generic;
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
    public class ReportCache : IReportCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IReportRepository _reportRepository;
        private readonly ILockManager _lockManager;
        private readonly ICancellationTokenManager _cancellationTokenManager;

        public ReportCache(IMemoryCache memoryCache, IReportRepository reportRepository, ILockManager lockManager, ICancellationTokenManager cancellationTokenManager)
        {
            _memoryCache = memoryCache;
            _reportRepository = reportRepository;
            _lockManager = lockManager;
            _cancellationTokenManager = cancellationTokenManager;
        }

        public async Task<Report> GetSystemAsync(Guid reportId)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_System_{reportId}", out Report report) == true)
            {
                return report;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetSystem_{reportId}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_System_{reportId}", out report) == true)
                    {
                        return report;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource("Cache_GetSystem");

                    report = await _reportRepository.ReadSystemAsync(reportId);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(15)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_System_{reportId}", report, memoryCacheEntryOptions);

                    return report;
                }
            }
        }

        public async Task RemoveSystemAsync(Guid reportId)
        {
            using (await _lockManager.GetReportLockAsync($"Cache_GetSystem_{reportId}"))
            {
                _memoryCache.Remove($"{nameof(Report)}_System_{reportId}");
            }
        }

        public async Task PurgeSystemAsync()
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource("Cache_GetSystem");
        }

        public async Task<IEnumerable<Report>> GetSystemIpCollectionAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemIpCollection_{ipVersion}_{ipNumber}", out IEnumerable<Report> reportCollection) == true)
            {
                return reportCollection;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetSystemIpCollection_{ipVersion}_{ipNumber}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemIpCollection_{ipVersion}_{ipNumber}", out reportCollection) == true)
                    {
                        return reportCollection;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource("Cache_GetSystemIpCollection");

                    reportCollection = await _reportRepository.ReadSystemIpCollectionAsync(ipVersion, ipNumber);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_SystemIpCollection_{ipVersion}_{ipNumber}", reportCollection, memoryCacheEntryOptions);

                    return reportCollection;
                }
            }
        }

        public async Task RemoveSystemIpCollectionAsync(IpVersion ipVersion, UInt128 ipNumber)
        {
            using (await _lockManager.GetReportLockAsync($"Cache_GetSystemIpCollection_{ipVersion}_{ipNumber}"))
            {
                _memoryCache.Remove($"{nameof(Report)}_SystemIpCollection_{ipVersion}_{ipNumber}");
            }
        }

        public async Task PurgeSystemIpCollectionAsync()
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource("Cache_GetSystemIpCollection");
        }

        public async Task<IEnumerable<Report>> GetSystemCollectionAsync(int skip, int take)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemCollection_{skip}_{take}", out IEnumerable<Report> reportCollection) == true)
            {
                return reportCollection;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetSystemCollection_{skip}_{take}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemCollection_{skip}_{take}", out reportCollection) == true)
                    {
                        return reportCollection;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource("Cache_GetSystemCollection");

                    reportCollection = await _reportRepository.ReadSystemCollectionAsync(skip, take);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_SystemCollection_{skip}_{take}", reportCollection, memoryCacheEntryOptions);

                    return reportCollection;
                }
            }
        }

        public async Task PurgeSystemCollectionAsync()
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource("Cache_GetSystemCollection");
        }

        public async Task<int> GetSystemCountAsync()
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemCount", out int count) == true)
            {
                return count;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync("Cache_GetSystemCount"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_SystemCount", out count) == true)
                    {
                        return count;
                    }

                    count = await _reportRepository.ReadSystemCountAsync();

                    _memoryCache.Set($"{nameof(Report)}_SystemCount", count, new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    });

                    return count;
                }
            }
        }

        public async Task RemoveSystemCountAsync()
        {
            using (await _lockManager.GetReportLockAsync("Cache_GetSystemCount"))
            {
                _memoryCache.Remove($"{nameof(Report)}_SystemCount");
            }
        }

        public async Task<Report> GetBoardAsync(string boardId, Guid reportId)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_Board_{boardId}_{reportId}", out Report report) == true)
            {
                return report;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetBoard_{boardId}_{reportId}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_Board_{boardId}_{reportId}", out report) == true)
                    {
                        return report;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource($"Cache_GetBoard_{boardId}");

                    report = await _reportRepository.ReadBoardAsync(boardId, reportId);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(15)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_Board_{boardId}_{reportId}", report, memoryCacheEntryOptions);

                    return report;
                }
            }
        }

        public async Task RemoveBoardAsync(string boardId, Guid reportId)
        {
            using (await _lockManager.GetReportLockAsync($"Cache_GetBoard_{boardId}_{reportId}"))
            {
                _memoryCache.Remove($"{nameof(Report)}_Board_{boardId}_{reportId}");
            }
        }

        public async Task PurgeBoardAsync(string boardId)
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource($"Cache_GetBoard_{boardId}");
        }

        public async Task<IEnumerable<Report>> GetBoardIpCollectionAsync(string boardId, IpVersion ipVersion, UInt128 ipNumber)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardIpCollection_{boardId}_{ipVersion}_{ipNumber}", out IEnumerable<Report> reportCollection) == true)
            {
                return reportCollection;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetBoardIpCollection_{boardId}_{ipVersion}_{ipNumber}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardIpCollection_{boardId}_{ipVersion}_{ipNumber}", out reportCollection) == true)
                    {
                        return reportCollection;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource($"Cache_GetBoardIpCollection_{boardId}");

                    reportCollection = await _reportRepository.ReadBoardIpCollectionAsync(boardId, ipVersion, ipNumber);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_BoardIpCollection_{boardId}_{ipVersion}_{ipNumber}", reportCollection, memoryCacheEntryOptions);

                    return reportCollection;
                }
            }
        }

        public async Task RemoveBoardIpCollectionAsync(string boardId, IpVersion ipVersion, UInt128 ipNumber)
        {
            using (await _lockManager.GetReportLockAsync($"Cache_GetBoardIpCollection_{boardId}_{ipVersion}_{ipNumber}"))
            {
                _memoryCache.Remove($"{nameof(Report)}_BoardIpCollection_{boardId}_{ipVersion}_{ipNumber}");
            }
        }

        public async Task PurgeBoardIpCollectionAsync(string boardId)
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource($"Cache_GetBoardIpCollection_{boardId}");
        }

        public async Task<IEnumerable<Report>> GetBoardCollectionAsync(string boardId, int skip, int take)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardCollection_{boardId}_{skip}_{take}", out IEnumerable<Report> reportCollection) == true)
            {
                return reportCollection;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetBoardCollection_{boardId}_{skip}_{take}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardCollection_{boardId}_{skip}_{take}", out reportCollection) == true)
                    {
                        return reportCollection;
                    }

                    var cancellationTokenSource = _cancellationTokenManager.GetReportCancellationTokenSource($"Cache_GetBoardCollection_{boardId}");

                    reportCollection = await _reportRepository.ReadBoardCollectionAsync(boardId, skip, take);

                    var memoryCacheEntryOptions = new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    };

                    memoryCacheEntryOptions.AddExpirationToken(new CancellationChangeToken(cancellationTokenSource.Token));

                    _memoryCache.Set($"{nameof(Report)}_BoardCollection_{boardId}_{skip}_{take}", reportCollection, memoryCacheEntryOptions);

                    return reportCollection;
                }
            }
        }

        public async Task PurgeBoardCollectionAsync(string boardId)
        {
            _cancellationTokenManager.RemoveReportCancellationTokenSource($"Cache_GetBoardCollection_{boardId}");
        }

        public async Task<int> GetBoardCountAsync(string boardId)
        {
            if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardCount_{boardId}", out int count) == true)
            {
                return count;
            }
            else
            {
                using (await _lockManager.GetReportLockAsync($"Cache_GetBoardCount_{boardId}"))
                {
                    if (_memoryCache.TryGetValue($"{nameof(Report)}_BoardCount_{boardId}", out count) == true)
                    {
                        return count;
                    }

                    count = await _reportRepository.ReadBoardCountAsync(boardId);

                    _memoryCache.Set($"{nameof(Report)}_BoardCount_{boardId}", count, new MemoryCacheEntryOptions()
                    {
                        Priority = CacheItemPriority.Normal,
                        AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5)
                    });

                    return count;
                }
            }
        }

        public async Task RemoveBoardCountAsync(string boardId)
        {
            using (await _lockManager.GetReportLockAsync($"Cache_GetBoardCount_{boardId}"))
            {
                _memoryCache.Remove($"{nameof(Report)}_BoardCount_{boardId}");
            }
        }
    }
}
