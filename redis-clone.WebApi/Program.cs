using Microsoft.AspNetCore.Cors;
using redis_clone.Domain.Cache;
using redis_clone.WebApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Information);
});

// Register cache services as singletons (Story 2.2 & 2.3 & 2.4)
builder.Services.AddSingleton<CacheStats>();
builder.Services.AddSingleton<CacheCore>();

// Add CORS configuration (AC-4)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularUI", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Add API documentation (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Apply CORS policy (AC-4)
app.UseCors("AllowAngularUI");

// Health check endpoint (AC-5)
app.MapGet("/health", () =>
{
    var response = new HealthCheckResponse
    {
        Status = "OK",
        Timestamp = DateTime.UtcNow
    };
    return Results.Ok(response);
})
.WithName("Health")
.WithOpenApi()
.Produces<HealthCheckResponse>(StatusCodes.Status200OK);

// GET /api/keys endpoint (Story 3.2) - List all non-expired keys
app.MapGet("/api/keys", (CacheCore cache) =>
{
    var keys = cache.GetAllKeys()
        .Select(key => new { Key = key, Entry = cache.GetKeyEntry(key) })
        .Where(x => x.Entry != null && !x.Entry.IsExpired)
        .Select(x => new KeySummaryDto
        {
            Key = x.Key,
            Ttl = x.Entry!.ExpiresAt.HasValue 
                ? (x.Entry.ExpiresAt.Value - DateTime.UtcNow).TotalSeconds 
                : null,
            CreatedAt = x.Entry.CreatedAt
        })
        .ToList();

    return Results.Ok(keys);
})
.WithName("GetAllKeys")
.WithOpenApi()
.Produces<List<KeySummaryDto>>(StatusCodes.Status200OK);

// GET /api/keys/{key} endpoint (Story 3.3) - Get specific key details
app.MapGet("/api/keys/{key}", (string key, CacheCore cache) =>
{
    var entry = cache.GetKeyEntry(key);

    if (entry == null)
    {
        return Results.NotFound(new ErrorResponseDto { Error = "Key not found" });
    }

    if (entry.IsExpired)
    {
        // Trigger lazy deletion
        cache.Delete(key);
        return Results.NotFound(new ErrorResponseDto { Error = "Key not found (expired)" });
    }

    var response = new KeyDetailDto
    {
        Key = key,
        Value = entry.Value,
        Ttl = entry.ExpiresAt.HasValue 
            ? (entry.ExpiresAt.Value - DateTime.UtcNow).TotalSeconds 
            : null,
        CreatedAt = entry.CreatedAt
    };

    return Results.Ok(response);
})
.WithName("GetKeyDetail")
.WithOpenApi()
.Produces<KeyDetailDto>(StatusCodes.Status200OK)
.Produces<ErrorResponseDto>(StatusCodes.Status404NotFound);

// POST /api/keys endpoint (Story 3.4) - Create/update key
app.MapPost("/api/keys", (SetKeyRequestDto request, CacheCore cache) =>
{
    // Validate request (AC-4)
    if (string.IsNullOrWhiteSpace(request.Key) || string.IsNullOrWhiteSpace(request.Value))
    {
        return Results.BadRequest(new ErrorResponseDto 
        { 
            Error = "Validation failed: key and value are required" 
        });
    }

    // Check memory usage (AC-3)
    var memoryInfo = cache.GetMemoryUsage();
    if (memoryInfo.PercentUsed > 95.0)
    {
        return Results.Json(
            new
            {
                error = "Memory limit exceeded",
                memoryUsed = $"{memoryInfo.UsedMb:F2}MB",
                memoryMax = $"{memoryInfo.MaxMb:F2}MB"
            },
            statusCode: 507
        );
    }

    // Convert TTL (AC-1, AC-2)
    TimeSpan? ttl = request.TtlSeconds.HasValue 
        ? TimeSpan.FromSeconds(request.TtlSeconds.Value) 
        : null;

    // Store key (AC-1)
    cache.Set(request.Key, request.Value, ttl);

    // Return 201 Created (AC-1)
    var response = new SetKeyResponseDto
    {
        Success = true,
        Key = request.Key
    };

    return Results.Created($"/api/keys/{request.Key}", response);
})
.WithName("SetKey")
.WithOpenApi()
.Produces<SetKeyResponseDto>(StatusCodes.Status201Created)
.Produces<ErrorResponseDto>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status507InsufficientStorage);

// DELETE /api/keys/{key} endpoint (Story 3.5) - Delete key
app.MapDelete("/api/keys/{key}", (string key, CacheCore cache) =>
{
    // Attempt to delete key (AC-1)
    var deleted = cache.Delete(key);

    if (deleted)
    {
        // Return 200 OK with success response (AC-1)
        var response = new SetKeyResponseDto
        {
            Success = true,
            Key = key
        };
        return Results.Ok(response);
    }

    // Return 404 for non-existent key (AC-2)
    return Results.NotFound(new ErrorResponseDto { Error = "Key not found" });
})
.WithName("DeleteKey")
.WithOpenApi()
.Produces<SetKeyResponseDto>(StatusCodes.Status200OK)
.Produces<ErrorResponseDto>(StatusCodes.Status404NotFound);

// GET /api/metrics endpoint (Story 3.6) - Cache metrics
app.MapGet("/api/metrics", (CacheCore cache, CacheStats stats) =>
{
    // Get memory metrics (AC-3)
    var memoryInfo = cache.GetMemoryUsage();
    var memoryMetrics = new MemoryMetricsDto
    {
        UsedMb = memoryInfo.UsedMb,
        MaxMb = memoryInfo.MaxMb,
        PercentUsed = memoryInfo.PercentUsed
    };

    // Get operations metrics (AC-4)
    var operationsMetrics = new OperationsMetricsDto
    {
        OpsPerSec = stats.GetOperationsPerSecond(),
        TotalSets = stats.Sets,
        TotalGets = stats.Gets,
        TotalDeletes = stats.Deletes
    };

    // Get performance metrics (AC-5)
    var performanceMetrics = new PerformanceMetricsDto
    {
        HitRate = stats.GetHitRate(),
        Hits = stats.Hits,
        Misses = stats.Misses
    };

    // Build response (AC-2)
    var response = new MetricsResponseDto
    {
        Memory = memoryMetrics,
        Operations = operationsMetrics,
        Performance = performanceMetrics
    };

    return Results.Ok(response);
})
.WithName("GetMetrics")
.WithOpenApi()
.Produces<MetricsResponseDto>(StatusCodes.Status200OK);

// Log startup
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("redis-clone Web API starting on http://localhost:5000");

app.Run("http://localhost:5000");

/// <summary>
/// Health check response DTO (AC-5)
/// </summary>
public class HealthCheckResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

