namespace redis_clone.WebApi.Models;

/// <summary>
/// DTO for memory metrics (Story 3.6)
/// </summary>
public record MemoryMetricsDto
{
    /// <summary>
    /// Memory used in megabytes
    /// </summary>
    public double UsedMb { get; init; }

    /// <summary>
    /// Maximum memory limit in megabytes (500)
    /// </summary>
    public double MaxMb { get; init; }

    /// <summary>
    /// Percentage of memory used (0-100)
    /// </summary>
    public double PercentUsed { get; init; }
}

