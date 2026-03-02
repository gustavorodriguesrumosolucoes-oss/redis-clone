namespace redis_clone.Domain.Cache;

/// <summary>
/// Represents a single entry in the cache with metadata for expiration and tracking.
/// This is an immutable value object representing cached data.
/// 
/// Implements lazy deletion strategy: keys remain in memory until accessed and found expired.
/// </summary>
public sealed class CacheEntry
{
    /// <summary>
    /// The actual cached value (string only for MVP).
    /// </summary>
    public required string Value { get; init; }

    /// <summary>
    /// When this key expires (UTC). Null means the key never expires.
    /// Used for lazy deletion: checked on access, not proactively cleaned.
    /// </summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>
    /// When this entry was created (UTC). Used for observability and debugging.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Determines if this cache entry has expired.
    /// Returns true if ExpiresAt is set and the current UTC time has passed it.
    /// 
    /// This implements lazy deletion: expired keys are not removed until accessed.
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
}

