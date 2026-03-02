namespace redis_clone.WebApi.Models;

/// <summary>
/// DTO for listing cache keys (Story 3.2)
/// </summary>
public record KeySummaryDto
{
    /// <summary>
    /// The cache key
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// Time to live in seconds (null if never expires)
    /// </summary>
    public double? Ttl { get; init; }

    /// <summary>
    /// When the key was created (UTC)
    /// </summary>
    public DateTime CreatedAt { get; init; }
}

