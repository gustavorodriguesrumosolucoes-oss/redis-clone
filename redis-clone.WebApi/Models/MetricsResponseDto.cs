using redis_clone.WebApi.Models;

public class MetricsResponseDto
{
    /// <summary>
    /// Memory usage metrics
    /// </summary>
    public MemoryMetricsDto Memory { get; init; }

    /// <summary>
    /// Operations metrics
    /// </summary>
    public OperationsMetricsDto Operations { get; init; }

    /// <summary>
    /// Performance metrics
    /// </summary>
    public PerformanceMetricsDto Performance { get; init; }
}