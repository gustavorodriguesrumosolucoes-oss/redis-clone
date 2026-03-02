public class PerformanceMetricsDto
{
    /// <summary>
    /// Cache hit rate as a percentage (0-100)
    /// </summary>
    public double HitRate { get; init; }

    /// <summary>
    /// Total number of cache hits
    /// </summary>
    public long Hits { get; init; }

    /// <summary>
    /// Total number of cache misses
    /// </summary>
    public long Misses { get; init; }
}