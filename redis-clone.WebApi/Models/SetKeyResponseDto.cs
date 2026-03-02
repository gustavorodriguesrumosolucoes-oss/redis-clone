namespace redis_clone.WebApi.Models;

/// <summary>
/// Response DTO for successful SET operation (Story 3.4)
/// </summary>
public record SetKeyResponseDto
{
    /// <summary>
    /// Indicates success
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// The key that was set
    /// </summary>
    public required string Key { get; init; }
}

