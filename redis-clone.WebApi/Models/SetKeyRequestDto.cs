namespace redis_clone.WebApi.Models;

/// <summary>
/// Request DTO for creating/updating a key (Story 3.4)
/// </summary>
public record SetKeyRequestDto
{
    /// <summary>
    /// The cache key (required)
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// The value to store (required)
    /// </summary>
    public required string Value { get; init; }

    /// <summary>
    /// Time to live in seconds (optional, null = no expiration)
    /// </summary>
    public int? TtlSeconds { get; init; }
}

