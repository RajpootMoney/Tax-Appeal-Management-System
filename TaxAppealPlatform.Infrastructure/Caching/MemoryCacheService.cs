using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace TaxAppealPlatform.Infrastructure.Caching;

/// <summary>
/// In-memory cache implementation using IMemoryCache.
/// 
/// This is suitable for single-server deployments.
/// For distributed scenarios (multiple servers), use a distributed cache (Redis, SQL Server cache).
/// 
/// Performance considerations:
/// - Memory pressure: Monitor cache size to avoid out-of-memory errors
/// - Cache hit ratio: Measure how often cache is used vs. database queries
/// - Eviction policy: LRU (Least Recently Used) is the default
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly JsonSerializerOptions _jsonOptions;

    public MemoryCacheService(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        if (_memoryCache.TryGetValue(key, out var cachedValue))
        {
            if (cachedValue is string jsonString)
            {
                var value = JsonSerializer.Deserialize<T>(jsonString, _jsonOptions);
                return Task.FromResult(value);
            }
            return Task.FromResult(cachedValue as T);
        }

        return Task.FromResult<T?>(null);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpiration
        };

        // Serialize to JSON for consistency
        var jsonString = JsonSerializer.Serialize(value, _jsonOptions);
        _memoryCache.Set(key, jsonString, options);

        return Task.CompletedTask;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan slidingExpiration, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) where T : class
    {
        var options = new MemoryCacheEntryOptions
        {
            SlidingExpiration = slidingExpiration
        };

        if (absoluteExpiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration.Value;
        }

        var jsonString = JsonSerializer.Serialize(value, _jsonOptions);
        _memoryCache.Set(key, jsonString, options);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    public Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        // Note: IMemoryCache doesn't support pattern-based removal out of the box.
        // In a production system, you'd maintain a registry of cache keys or use a distributed cache.
        // For this example, we'll log a warning.
        // In a real implementation, you might use a wrapper that tracks keys.
        
        // This is a limitation of IMemoryCache - consider using IDistributedCache with Redis for pattern removal
        return Task.CompletedTask;
    }
}

