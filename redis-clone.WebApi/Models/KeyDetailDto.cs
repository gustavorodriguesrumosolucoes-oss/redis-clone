namespace redis_clone.WebApi.Models;

/// <summary>
/// DTO for individual key details (Story 3.3)
/// </summary>
public record KeyDetailDto
{
    /// <summary>
    /// The cache key
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// The cached value
    /// </summary>
    public required string Value { get; init; }

    /// <summary>
    /// Time to live in seconds (null if never expires)
    /// </summary>
    public double? Ttl { get; init; }

    /// <summary>
    /// When the key was created (UTC)
    /// </summary>
    public DateTime CreatedAt { get; init; }
}

