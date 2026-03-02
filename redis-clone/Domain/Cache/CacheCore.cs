using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace redis_clone.Domain.Cache;

/// <summary>
/// Core cache implementation using ConcurrentDictionary for thread-safe in-memory caching.
/// 
/// Architecture: ARCH-1 - ConcurrentDictionary as core data structure
/// Uses segment-based locking internally, no explicit locks needed.
/// 
/// Supports:
/// - String key-value pairs (MVP)
/// - TTL (Time-To-Live) with expiration
/// - Lazy deletion strategy (keys expire on access, not proactively)
/// - Thread-safe concurrent access
/// </summary>
public class CacheCore
{
    /// <summary>
    /// The core cache storage: thread-safe dictionary with segment-based locking.
    /// Keys are cache keys (strings), values are CacheEntry objects with metadata.
    /// </summary>
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();

    /// <summary>
    /// Logger for operation logging and debugging.
    /// </summary>
    private readonly ILogger<CacheCore> _logger;

    /// <summary>
    /// Statistics tracker for hits, misses, and operation counts (Story 2.2).
    /// </summary>
    private readonly CacheStats _stats;

    /// <summary>
    /// Creates a new instance of CacheCore.
    /// </summary>
    /// <param name="logger">Logger instance for operation logging</param>
    /// <param name="stats">Statistics tracker for cache operations</param>
    public CacheCore(ILogger<CacheCore> logger, CacheStats stats)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _stats = stats ?? throw new ArgumentNullException(nameof(stats));
        _logger.LogInformation("CacheCore initialized");
    }

    /// <summary>
    /// Stores a value in the cache with an optional TTL (Time-To-Live).
    /// 
    /// Thread-safe: Uses ConcurrentDictionary.AddOrUpdate internally.
    /// If the key already exists, it is overwritten with the new value and TTL.
    /// </summary>
    /// <param name="key">The cache key (required, non-empty)</param>
    /// <param name="value">The value to store (required)</param>
    /// <param name="ttl">Optional Time-To-Live duration. If null, key never expires.</param>
    public void Set(string key, string value, TimeSpan? ttl = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or empty", nameof(key));

        if (value == null)
            throw new ArgumentNullException(nameof(value));

        var entry = new CacheEntry
        {
            Value = value,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = ttl.HasValue ? DateTime.UtcNow.Add(ttl.Value) : null
        };

        _cache.AddOrUpdate(key, entry, (_, _) => entry);
        _logger.LogDebug("SET {Key} (TTL: {TTL}ms)", key, ttl?.TotalMilliseconds ?? 0);
        _stats.RecordSet();
        _stats.RecordOperation();
    }

    /// <summary>
    /// Retrieves a value from the cache by key.
    /// 
    /// Implements lazy deletion: if the key exists but is expired, it is removed and null is returned.
    /// Thread-safe: TryGetValue and TryRemove are atomic operations in ConcurrentDictionary.
    /// </summary>
    /// <param name="key">The cache key to retrieve</param>
    /// <returns>The cached value if found and not expired; null otherwise</returns>
    public string? Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        if (_cache.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                // Lazy deletion: remove the expired key
                _cache.TryRemove(key, out _);
                _logger.LogDebug("GET {Key} -> MISS (expired on access)", key);
                _stats.RecordMiss();
                _stats.RecordOperation();
                return null;
            }

            _logger.LogDebug("GET {Key} -> HIT", key);
            _stats.RecordHit();
            _stats.RecordOperation();
            return entry.Value;
        }

        _logger.LogDebug("GET {Key} -> MISS (not found)", key);
        _stats.RecordMiss();
        _stats.RecordOperation();
        return null;
    }

    /// <summary>
    /// Removes a key from the cache immediately.
    /// 
    /// Thread-safe: TryRemove is an atomic operation in ConcurrentDictionary.
    /// </summary>
    /// <param name="key">The cache key to delete</param>
    /// <returns>True if the key was found and deleted; false if the key did not exist</returns>
    public bool Delete(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        var deleted = _cache.TryRemove(key, out _);
        _logger.LogDebug("DELETE {Key} -> {Result}", key, deleted ? "OK" : "NOT FOUND");
        if (deleted)
        {
            _stats.RecordDelete();
            _stats.RecordOperation();
        }
        return deleted;
    }

    /// <summary>
    /// Gets all keys currently in the cache (expired or not).
    /// Note: Expired keys are still returned; lazy deletion only happens on access.
    /// </summary>
    /// <returns>IEnumerable of all cache keys</returns>
    public IEnumerable<string> GetAllKeys() => _cache.Keys;

    /// <summary>
    /// Gets the current count of keys in the cache (including expired ones not yet accessed).
    /// </summary>
    public int KeyCount => _cache.Count;

    /// <summary>
    /// Gets the cache entry for a specific key without triggering lazy deletion.
    /// Used by API endpoints to access metadata (Story 3.2, 3.3).
    /// Returns null if key doesn't exist.
    /// </summary>
    /// <param name="key">The cache key</param>
    /// <returns>CacheEntry if key exists, null otherwise</returns>
    public CacheEntry? GetKeyEntry(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        return _cache.TryGetValue(key, out var entry) ? entry : null;
    }

    /// <summary>
    /// Calculates approximate memory usage of the cache.
    /// Story 2.4: Memory Usage Tracking
    /// 
    /// Formula for each entry: (keyLength * 2) + (valueLength * 2) + 64 bytes overhead
    /// Where: key/value strings are 2 bytes per character (UTF-16), 64 bytes for CacheEntry object
    /// </summary>
    /// <returns>MemoryInfo with current memory usage and limits</returns>
    public MemoryInfo GetMemoryUsage()
    {
        long usedBytes = 0;

        // Iterate through all entries and calculate memory usage
        foreach (var kvp in _cache)
        {
            var key = kvp.Key;
            var value = kvp.Value.Value;

            // Calculate bytes: 2 bytes per char for strings (UTF-16) + 64 bytes overhead per entry
            long entryBytes = (key.Length * 2) + (value.Length * 2) + 64;
            usedBytes += entryBytes;
        }

        return new MemoryInfo { UsedBytes = usedBytes };
    }
}
