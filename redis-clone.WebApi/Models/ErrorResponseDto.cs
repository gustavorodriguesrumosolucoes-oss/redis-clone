namespace redis_clone.WebApi.Models;

/// <summary>
/// DTO for error responses (Story 3.3, 3.4, 3.5)
/// </summary>
public record ErrorResponseDto
{
    /// <summary>
    /// Error message
    /// </summary>
    public required string Error { get; init; }
}

