namespace TaxAppealPlatform.Infrastructure.Caching;

/// <summary>
/// Cache service interface for application-level caching.
/// 
/// Caching strategy:
/// - Application-level: Cache frequently accessed data (e.g., agent lists, property lookups)
/// - Output caching: Cache entire HTTP responses (handled by ASP.NET Core)
/// 
/// Cache invalidation:
/// - Absolute expiration: Cache expires after a fixed time (e.g., 1 hour)
/// - Sliding expiration: Cache expires after a period of inactivity (e.g., 15 minutes)
/// - Manual invalidation: Clear cache when data changes (e.g., when appeal is filed)
/// 
/// In Clean Architecture, caching is an infrastructure concern.
/// Application layer uses this interface but doesn't know about implementation details.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a value from cache.
    /// Returns null if not found or expired.
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Sets a value in cache with absolute expiration.
    /// Absolute expiration: Cache expires after a fixed time from now.
    /// Use when data changes infrequently (e.g., reference data).
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Sets a value in cache with sliding expiration.
    /// Sliding expiration: Cache expires after a period of inactivity.
    /// Use when data is accessed frequently but can become stale (e.g., dashboard data).
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan slidingExpiration, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Removes a value from cache.
    /// Use for manual cache invalidation when data changes.
    /// </summary>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all cache entries matching a pattern.
    /// Useful for invalidating related cache entries (e.g., all appeals for a property).
    /// </summary>
    Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default);
}

