using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces;

namespace OpsFlow.Infrastructure.Caching;

public sealed class CachedAnalyticsRepository : IAnalyticsRepository
{
    private readonly IAnalyticsRepository _inner;
    private readonly IDistributedCache _cache;
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public CachedAnalyticsRepository(IAnalyticsRepository inner, IDistributedCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public Task<IReadOnlyList<CategoryTreeDto>> GetCategoryTreeAsync(CancellationToken ct = default)
        => GetOrSetAsync("opsflow:analytics:category-tree", () => _inner.GetCategoryTreeAsync(ct), ct);

    public Task<IReadOnlyList<MonthlyRevenueDto>> GetMonthlyRevenueAsync(CancellationToken ct = default)
        => GetOrSetAsync("opsflow:analytics:monthly-revenue", () => _inner.GetMonthlyRevenueAsync(ct), ct);

    private async Task<IReadOnlyList<T>> GetOrSetAsync<T>(
        string key,
        Func<Task<IReadOnlyList<T>>> factory,
        CancellationToken ct)
    {
        var cached = await _cache.GetStringAsync(key, ct);
        if (!string.IsNullOrEmpty(cached))
        {
            var deserialized = JsonSerializer.Deserialize<List<T>>(cached);
            if (deserialized is not null)
                return deserialized;
        }

        var fresh = await factory();
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(fresh), CacheOptions, ct);
        return fresh;
    }
}
