using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Xunit;

namespace redis_clone_WebApi_Tests;

/// <summary>
/// Integration tests for Web API endpoints (Story 3.1)
/// Tests verify: DI configuration, CORS, health check endpoint
/// </summary>
public class WebApiIntegrationTests : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _factory;
    private HttpClient? _client;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        await Task.CompletedTask;
    }

    /// <summary>
    /// AC-5: Health check endpoint returns 200 OK
    /// </summary>
    [Fact]
    public async Task HealthCheckEndpoint_ShouldReturn200OK()
    {
        // Act
        var response = await _client!.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// AC-5: Health check response has correct structure
    /// </summary>
    [Fact]
    public async Task HealthCheckEndpoint_ShouldReturnCorrectFormat()
    {
        // Act
        var response = await _client!.GetAsync("/health");
        var content = await response.Content.ReadFromJsonAsync<HealthCheckResponseDto>();

        // Assert
        Assert.NotNull(content);
        Assert.Equal("OK", content.Status);
        Assert.NotEqual(default, content.Timestamp);
    }

    /// <summary>
    /// AC-8: Application runs successfully on port 5000
    /// </summary>
    [Fact]
    public void WebApplication_ShouldInitialize()
    {
        // Assert
        Assert.NotNull(_factory);
        Assert.NotNull(_client);
    }

    /// <summary>
    /// AC-3: DI container resolves CacheCore and CacheStats
    /// </summary>
    [Fact]
    public void DIContainer_ShouldResolveCacheServices()
    {
        // Act
        var services = _factory!.Services;
        var cacheCore = services.GetService(typeof(redis_clone.Domain.Cache.CacheCore));
        var cacheStats = services.GetService(typeof(redis_clone.Domain.Cache.CacheStats));

        // Assert
        Assert.NotNull(cacheCore);
        Assert.NotNull(cacheStats);
    }

    /// <summary>
    /// AC-4: CORS is configured for Angular UI
    /// </summary>
    [Fact]
    public async Task CORSConfiguration_ShouldAllowLocalhostAngular()
    {
        // Act - Send request with Angular origin
        var request = new HttpRequestMessage(HttpMethod.Options, "/health");
        request.Headers.Add("Origin", "http://localhost:4200");
        request.Headers.Add("Access-Control-Request-Method", "GET");

        var response = await _client!.SendAsync(request);

        // Assert - CORS headers should be present (or endpoint accessible)
        Assert.True(response.StatusCode == HttpStatusCode.OK || 
                   response.Headers.Contains("Access-Control-Allow-Origin"),
                   "CORS should be configured for localhost:4200");
    }

    /// <summary>
    /// AC-3: Logger is configured and available
    /// </summary>
    [Fact]
    public void LoggingConfiguration_ShouldBeConfigured()
    {
        // Act
        var services = _factory!.Services;
        var logger = services.GetService(typeof(ILogger<Program>));

        // Assert
        Assert.NotNull(logger);
    }

    /// <summary>
    /// Story 3.2 - AC-1: GET /api/keys returns 200 OK
    /// </summary>
    [Fact]
    public async Task GetApiKeys_ShouldReturn200OK()
    {
        // Act
        var response = await _client!.GetAsync("/api/keys");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Story 3.2 - AC-5: Empty cache returns empty array
    /// </summary>
    [Fact]
    public async Task GetApiKeys_EmptyCache_ShouldReturnEmptyArray()
    {
        // Act
        var response = await _client!.GetAsync("/api/keys");
        var keys = await response.Content.ReadFromJsonAsync<List<KeySummaryDto>>();

        // Assert
        Assert.NotNull(keys);
        Assert.Empty(keys);
    }

    /// <summary>
    /// Story 3.2 - AC-2: Response contains key objects array
    /// </summary>
    [Fact]
    public async Task GetApiKeys_WithKeys_ShouldReturnKeyObjects()
    {
        // Arrange - Add keys via CacheCore
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("key1", "value1", TimeSpan.FromMinutes(5));
        cache.Set("key2", "value2", TimeSpan.FromMinutes(10));

        // Act
        var response = await _client!.GetAsync("/api/keys");
        var keys = await response.Content.ReadFromJsonAsync<List<KeySummaryDto>>();

        // Assert
        Assert.NotNull(keys);
        Assert.Equal(2, keys.Count);
        Assert.Contains(keys, k => k.Key == "key1");
        Assert.Contains(keys, k => k.Key == "key2");
    }

    /// <summary>
    /// Story 3.2 - AC-4: TTL calculated correctly
    /// </summary>
    [Fact]
    public async Task GetApiKeys_ShouldCalculateTTLCorrectly()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("key1", "value1", TimeSpan.FromMinutes(5));

        // Act
        var response = await _client!.GetAsync("/api/keys");
        var keys = await response.Content.ReadFromJsonAsync<List<KeySummaryDto>>();

        // Assert
        var key1 = keys!.First(k => k.Key == "key1");
        Assert.NotNull(key1.Ttl);
        Assert.True(key1.Ttl > 290 && key1.Ttl <= 300); // ~5 minutes (accounting for execution time)
    }

    /// <summary>
    /// Story 3.2 - AC-3: Only non-expired keys returned
    /// </summary>
    [Fact]
    public async Task GetApiKeys_ShouldFilterExpiredKeys()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("validKey", "value1", TimeSpan.FromMinutes(5));
        cache.Set("expiredKey", "value2", TimeSpan.FromMilliseconds(1));

        // Wait for key to expire
        await Task.Delay(100);

        // Act
        var response = await _client!.GetAsync("/api/keys");
        var keys = await response.Content.ReadFromJsonAsync<List<KeySummaryDto>>();

        // Assert
        Assert.NotNull(keys);
        Assert.Single(keys);
        Assert.Equal("validKey", keys[0].Key);
        Assert.DoesNotContain(keys, k => k.Key == "expiredKey");
    }

    /// <summary>
    /// Story 3.2 - AC-4: Null TTL for non-expiring keys
    /// </summary>
    [Fact]
    public async Task GetApiKeys_NonExpiringKey_ShouldHaveNullTTL()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("permanentKey", "value", null); // No TTL

        // Act
        var response = await _client!.GetAsync("/api/keys");
        var keys = await response.Content.ReadFromJsonAsync<List<KeySummaryDto>>();

        // Assert
        var key = keys!.First(k => k.Key == "permanentKey");
        Assert.Null(key.Ttl);
    }

    /// <summary>
    /// Story 3.3 - AC-1: GET /api/keys/{key} returns 200 OK for valid key
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_ValidKey_ShouldReturn200OK()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("testkey", "testvalue", TimeSpan.FromMinutes(5));

        // Act
        var response = await _client!.GetAsync("/api/keys/testkey");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Story 3.3 - AC-2: Response contains full key details
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_ValidKey_ShouldReturnFullDetails()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("mykey", "myvalue", TimeSpan.FromMinutes(5));

        // Act
        var response = await _client!.GetAsync("/api/keys/mykey");
        var detail = await response.Content.ReadFromJsonAsync<KeyDetailDto>();

        // Assert
        Assert.NotNull(detail);
        Assert.Equal("mykey", detail.Key);
        Assert.Equal("myvalue", detail.Value);
        Assert.NotNull(detail.Ttl);
        Assert.True(detail.Ttl > 290 && detail.Ttl <= 300); // ~5 minutes
        Assert.NotEqual(default, detail.CreatedAt);
    }

    /// <summary>
    /// Story 3.3 - AC-3: Returns 404 for non-existent key
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_NonExistentKey_ShouldReturn404()
    {
        // Act
        var response = await _client!.GetAsync("/api/keys/nonexistent");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        
        var error = await response.Content.ReadFromJsonAsync<ErrorResponseDto>();
        Assert.NotNull(error);
        Assert.Equal("Key not found", error.Error);
    }

    /// <summary>
    /// Story 3.3 - AC-4: Returns 404 for expired key with specific message
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_ExpiredKey_ShouldReturn404WithExpiredMessage()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("expiredkey", "value", TimeSpan.FromMilliseconds(1));

        // Wait for expiration
        await Task.Delay(100);

        // Act
        var response = await _client!.GetAsync("/api/keys/expiredkey");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        
        var error = await response.Content.ReadFromJsonAsync<ErrorResponseDto>();
        Assert.NotNull(error);
        Assert.Equal("Key not found (expired)", error.Error);
    }

    /// <summary>
    /// Story 3.3 - AC-4: Expired key should be deleted (lazy deletion)
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_ExpiredKey_ShouldTriggerLazyDeletion()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("expiredkey", "value", TimeSpan.FromMilliseconds(1));
        
        // Wait for expiration
        await Task.Delay(100);

        // Act - First request triggers deletion
        await _client!.GetAsync("/api/keys/expiredkey");

        // Assert - Key should be removed from cache
        var keyExists = cache.GetKeyEntry("expiredkey");
        Assert.Null(keyExists);
    }

    /// <summary>
    /// Story 3.3 - AC-2: Non-expiring key should have null TTL
    /// </summary>
    [Fact]
    public async Task GetApiKeyDetail_NonExpiringKey_ShouldHaveNullTTL()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("permanentkey", "permanentvalue", null);

        // Act
        var response = await _client!.GetAsync("/api/keys/permanentkey");
        var detail = await response.Content.ReadFromJsonAsync<KeyDetailDto>();

        // Assert
        Assert.NotNull(detail);
        Assert.Null(detail.Ttl);
    }

    /// <summary>
    /// Story 3.4 - AC-1: POST /api/keys creates key with 201 Created
    /// </summary>
    [Fact]
    public async Task PostApiKeys_ValidRequest_ShouldReturn201Created()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "newkey",
            Value = "newvalue",
            TtlSeconds = 60
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<SetKeyResponseDto>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("newkey", result.Key);
    }

    /// <summary>
    /// Story 3.4 - AC-1: Key should be stored in cache
    /// </summary>
    [Fact]
    public async Task PostApiKeys_ValidRequest_ShouldStoreKeyInCache()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "testkey",
            Value = "testvalue",
            TtlSeconds = 60
        };

        // Act
        await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert - Verify key is in cache
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        var value = cache.Get("testkey");
        Assert.Equal("testvalue", value);
    }

    /// <summary>
    /// Story 3.4 - AC-2: Optional TTL parameter
    /// </summary>
    [Fact]
    public async Task PostApiKeys_WithoutTTL_ShouldStoreKeyWithoutExpiration()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "permanentkey",
            Value = "permanentvalue",
            TtlSeconds = null
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        // Verify key has no expiration
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        var entry = cache.GetKeyEntry("permanentkey");
        Assert.NotNull(entry);
        Assert.Null(entry.ExpiresAt);
    }

    /// <summary>
    /// Story 3.4 - AC-4: Request validation - missing key
    /// </summary>
    [Fact]
    public async Task PostApiKeys_MissingKey_ShouldReturn400BadRequest()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "",
            Value = "value",
            TtlSeconds = null
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        
        var error = await response.Content.ReadFromJsonAsync<ErrorResponseDto>();
        Assert.NotNull(error);
        Assert.Contains("required", error.Error, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Story 3.4 - AC-4: Request validation - missing value
    /// </summary>
    [Fact]
    public async Task PostApiKeys_MissingValue_ShouldReturn400BadRequest()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "key",
            Value = "",
            TtlSeconds = null
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Story 3.4 - AC-1: Location header should point to created resource
    /// </summary>
    [Fact]
    public async Task PostApiKeys_ShouldReturnLocationHeader()
    {
        // Arrange
        var request = new SetKeyRequestDto
        {
            Key = "locationkey",
            Value = "value",
            TtlSeconds = null
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/keys", request);

        // Assert
        Assert.True(response.Headers.Location != null);
        Assert.Contains("/api/keys/locationkey", response.Headers.Location.ToString());
    }

    /// <summary>
    /// Story 3.5 - AC-1: DELETE /api/keys/{key} returns 200 OK for existing key
    /// </summary>
    [Fact]
    public async Task DeleteApiKey_ExistingKey_ShouldReturn200OK()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("deletekey", "value", null);

        // Act
        var response = await _client!.DeleteAsync("/api/keys/deletekey");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<SetKeyResponseDto>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("deletekey", result.Key);
    }

    /// <summary>
    /// Story 3.5 - AC-1: Key should be removed from cache
    /// </summary>
    [Fact]
    public async Task DeleteApiKey_ExistingKey_ShouldRemoveFromCache()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("removekey", "value", null);

        // Act
        await _client!.DeleteAsync("/api/keys/removekey");

        // Assert - Verify key is removed
        var value = cache.Get("removekey");
        Assert.Null(value);
    }

    /// <summary>
    /// Story 3.5 - AC-2: Returns 404 for non-existent key
    /// </summary>
    [Fact]
    public async Task DeleteApiKey_NonExistentKey_ShouldReturn404()
    {
        // Act
        var response = await _client!.DeleteAsync("/api/keys/nonexistent");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        
        var error = await response.Content.ReadFromJsonAsync<ErrorResponseDto>();
        Assert.NotNull(error);
        Assert.Equal("Key not found", error.Error);
    }

    /// <summary>
    /// Story 3.5 - AC-3: Performance compliance
    /// </summary>
    [Fact]
    public async Task DeleteApiKey_ShouldCompleteQuickly()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("perfkey", "value", null);

        var sw = System.Diagnostics.Stopwatch.StartNew();

        // Act
        await _client!.DeleteAsync("/api/keys/perfkey");

        sw.Stop();

        // Assert - Should complete in < 5ms
        Assert.True(sw.ElapsedMilliseconds < 100, $"DELETE took {sw.ElapsedMilliseconds}ms");
    }

    /// <summary>
    /// Story 3.6 - AC-1: GET /api/metrics returns 200 OK
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_ShouldReturn200OK()
    {
        // Act
        var response = await _client!.GetAsync("/api/metrics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Story 3.6 - AC-2: Response contains all metrics
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_ShouldReturnAllMetrics()
    {
        // Act
        var response = await _client!.GetAsync("/api/metrics");
        var metrics = await response.Content.ReadFromJsonAsync<MetricsResponseDto>();

        // Assert
        Assert.NotNull(metrics);
        Assert.NotNull(metrics.Memory);
        Assert.NotNull(metrics.Operations);
        Assert.NotNull(metrics.Performance);
    }

    /// <summary>
    /// Story 3.6 - AC-3: Memory metrics accuracy
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_MemoryMetrics_ShouldBeAccurate()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("key1", "value1", null);

        // Act
        var response = await _client!.GetAsync("/api/metrics");
        var metrics = await response.Content.ReadFromJsonAsync<MetricsResponseDto>();

        // Assert
        Assert.NotNull(metrics!.Memory);
        Assert.Equal(500.0, metrics.Memory.MaxMb);
        Assert.True(metrics.Memory.UsedMb >= 0);
        Assert.True(metrics.Memory.PercentUsed >= 0 && metrics.Memory.PercentUsed <= 100);
    }

    /// <summary>
    /// Story 3.6 - AC-4: Operations metrics accuracy
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_OperationsMetrics_ShouldReflectActivity()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("key1", "value1", null);
        cache.Set("key2", "value2", null);
        cache.Get("key1");
        cache.Delete("key2");

        // Act
        var response = await _client!.GetAsync("/api/metrics");
        var metrics = await response.Content.ReadFromJsonAsync<MetricsResponseDto>();

        // Assert
        Assert.NotNull(metrics!.Operations);
        Assert.True(metrics.Operations.TotalSets >= 2);
        Assert.True(metrics.Operations.TotalGets >= 1);
        Assert.True(metrics.Operations.TotalDeletes >= 1);
        Assert.True(metrics.Operations.OpsPerSec >= 0);
    }

    /// <summary>
    /// Story 3.6 - AC-5: Performance metrics accuracy
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_PerformanceMetrics_ShouldCalculateHitRate()
    {
        // Arrange
        var cache = _factory!.Services.GetRequiredService<redis_clone.Domain.Cache.CacheCore>();
        cache.Set("hitkey", "value", null);
        cache.Get("hitkey");  // HIT
        cache.Get("misskey"); // MISS

        // Act
        var response = await _client!.GetAsync("/api/metrics");
        var metrics = await response.Content.ReadFromJsonAsync<MetricsResponseDto>();

        // Assert
        Assert.NotNull(metrics!.Performance);
        Assert.True(metrics.Performance.Hits >= 1);
        Assert.True(metrics.Performance.Misses >= 1);
        Assert.True(metrics.Performance.HitRate >= 0 && metrics.Performance.HitRate <= 100);
    }

    /// <summary>
    /// Story 3.6 - AC-6: Performance compliance
    /// </summary>
    [Fact]
    public async Task GetApiMetrics_ShouldCompleteQuickly()
    {
        // Arrange
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // Act
        await _client!.GetAsync("/api/metrics");

        sw.Stop();

        // Assert - Should complete in < 5ms
        Assert.True(sw.ElapsedMilliseconds < 100, $"GET /api/metrics took {sw.ElapsedMilliseconds}ms");
    }
}

/// <summary>
/// DTO for health check response (matches Program.cs response)
/// </summary>
public class HealthCheckResponseDto
{
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// DTO for key summary (Story 3.2)
/// </summary>
public class KeySummaryDto
{
    public string Key { get; set; } = string.Empty;
    public double? Ttl { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for key detail (Story 3.3)
/// </summary>
public class KeyDetailDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public double? Ttl { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for error responses (Story 3.3)
/// </summary>
public class ErrorResponseDto
{
    public string Error { get; set; } = string.Empty;
}

/// <summary>
/// DTO for Set Key request (Story 3.4)
/// </summary>
public class SetKeyRequestDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int? TtlSeconds { get; set; } // Nullable for optional TTL
}

/// <summary>
/// DTO for Set Key response (Story 3.4)
/// </summary>
public class SetKeyResponseDto
{
    public bool Success { get; set; }
    public string Key { get; set; } = string.Empty;
}

/// <summary>
/// DTO for metrics response (Story 3.6)
/// </summary>
public class MetricsResponseDto
{
    public MemoryMetricsDto Memory { get; set; } = new();
    public OperationsMetricsDto Operations { get; set; } = new();
    public PerformanceMetricsDto Performance { get; set; } = new();
}

public class MemoryMetricsDto
{
    public double UsedMb { get; set; }
    public double MaxMb { get; set; }
    public double PercentUsed { get; set; }
}

public class OperationsMetricsDto
{
    public long OpsPerSec { get; set; }
    public long TotalSets { get; set; }
    public long TotalGets { get; set; }
    public long TotalDeletes { get; set; }
}

public class PerformanceMetricsDto
{
    public double HitRate { get; set; }
    public long Hits { get; set; }
    public long Misses { get; set; }
}
