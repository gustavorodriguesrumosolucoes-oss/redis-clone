namespace redis_clone.Domain.Cache;

/// <summary>
/// Represents memory usage information for the cache.
/// Immutable model for reporting cache memory consumption.
/// 
/// Story 2.4: Memory Usage Tracking
/// </summary>
public sealed class MemoryInfo
{
    /// <summary>
    /// Maximum allowed cache size in bytes (500 MB).
    /// </summary>
    private const long MaxBytesConstant = 500 * 1024 * 1024; // 500 MB

    /// <summary>
    /// Approximate bytes used by cache entries.
    /// Calculated as: sum of ((keyLength * 2) + (valueLength * 2) + 64) for each entry.
    /// </summary>
    public long UsedBytes { get; init; }

    /// <summary>
    /// Approximate megabytes used by cache entries.
    /// </summary>
    public double UsedMb => UsedBytes / (1024.0 * 1024.0);

    /// <summary>
    /// Maximum allowed cache size in bytes (500 MB).
    /// </summary>
    public long MaxBytes => MaxBytesConstant;

    /// <summary>
    /// Maximum allowed cache size in megabytes (500).
    /// </summary>
    public double MaxMb => MaxBytes / (1024.0 * 1024.0);

    /// <summary>
    /// Percentage of maximum capacity used (0-100).
    /// Formula: (UsedBytes / MaxBytes) * 100
    /// </summary>
    public double PercentUsed => (UsedBytes / (double)MaxBytes) * 100.0;
}

