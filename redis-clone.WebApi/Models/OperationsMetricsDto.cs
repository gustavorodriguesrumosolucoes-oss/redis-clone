public class OperationsMetricsDto
{
    /// <summary>
    /// Current operations per second (OPS)
    /// </summary>
    public double OpsPerSec { get; init; }

    /// <summary>
    /// Total number of SET operations performed
    /// </summary>
    public long TotalSets { get; init; }

    /// <summary>
    /// Total number of GET operations performed
    /// </summary>
    public long TotalGets { get; init; }

    /// <summary>
    /// Total number of DELETE operations performed
    /// </summary>
    public long TotalDeletes { get; init; }
}