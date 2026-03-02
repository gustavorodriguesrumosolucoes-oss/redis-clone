using Microsoft.Extensions.DependencyInjection;
using redis_clone.Domain.Cache;
using Xunit;

namespace redis_clone_Tests.Domain.Cache;

/// <summary>
/// Unit tests for CacheStats class (Story 2.2 & 2.3 & 2.4)
/// Tests verify: Hit/Miss tracking, Hit rate calculation, Operations per second tracking
/// </summary>
public class CacheStatsTests
{
    private readonly CacheStats _stats = new();

    /// <summary>
    /// Story 2.2 - AC-1: Verify CacheStats has required properties
    /// </summary>
    [Fact]
    public void CacheStats_ShouldHaveHitsProperty()
    {
        // Act & Assert
        Assert.Equal(0, _stats.Hits);
    }

    [Fact]
    public void CacheStats_ShouldHaveMissesProperty()
    {
        // Act & Assert
        Assert.Equal(0, _stats.Misses);
    }

    [Fact]
    public void CacheStats_ShouldHaveSetsProperty()
    {
        // Act & Assert
        Assert.Equal(0, _stats.Sets);
    }

    [Fact]
    public void CacheStats_ShouldHaveGetsProperty()
    {
        // Act & Assert
        Assert.Equal(0, _stats.Gets);
    }

    [Fact]
    public void CacheStats_ShouldHaveDeletesProperty()
    {
        // Act & Assert
        Assert.Equal(0, _stats.Deletes);
    }

    /// <summary>
    /// Story 2.2 - AC-2: Verify thread-safe operations
    /// </summary>
    [Fact]
    public void RecordHit_ShouldIncrementHitsThreadSafely()
    {
        // Arrange
        const int threadCount = 10;
        const int operationsPerThread = 100;
        var threads = new List<Thread>();

        // Act
        for (int t = 0; t < threadCount; t++)
        {
            var thread = new Thread(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    _stats.RecordHit();
                }
            });
            threads.Add(thread);
            thread.Start();
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert
        Assert.Equal(threadCount * operationsPerThread, _stats.Hits);
        Assert.Equal(threadCount * operationsPerThread, _stats.Gets);
    }

    /// <summary>
    /// Story 2.2 - AC-3: Verify hit rate calculation
    /// </summary>
    [Fact]
    public void GetHitRate_WithNoGets_ShouldReturnZero()
    {
        // Act
        var hitRate = _stats.GetHitRate();

        // Assert
        Assert.Equal(0, hitRate);
    }

    [Fact]
    public void GetHitRate_WithAllHits_ShouldReturn100()
    {
        // Arrange
        _stats.RecordHit();
        _stats.RecordHit();
        _stats.RecordHit();

        // Act
        var hitRate = _stats.GetHitRate();

        // Assert
        Assert.Equal(100.0, hitRate);
    }

    [Fact]
    public void GetHitRate_WithAllMisses_ShouldReturnZero()
    {
        // Arrange
        _stats.RecordMiss();
        _stats.RecordMiss();
        _stats.RecordMiss();

        // Act
        var hitRate = _stats.GetHitRate();

        // Assert
        Assert.Equal(0.0, hitRate);
    }

    [Fact]
    public void GetHitRate_With50PercentHits_ShouldReturn50()
    {
        // Arrange
        _stats.RecordHit();
        _stats.RecordHit();
        _stats.RecordMiss();
        _stats.RecordMiss();

        // Act
        var hitRate = _stats.GetHitRate();

        // Assert
        Assert.Equal(50.0, hitRate);
    }

    [Fact]
    public void GetHitRate_CalculationAccuracy()
    {
        // Arrange
        for (int i = 0; i < 75; i++) _stats.RecordHit();
        for (int i = 0; i < 25; i++) _stats.RecordMiss();

        // Act
        var hitRate = _stats.GetHitRate();

        // Assert - 75 hits out of 100 gets = 75%
        Assert.Equal(75.0, hitRate, precision: 1);
    }

    /// <summary>
    /// Story 2.2 - AC-4: Verify HIT tracking increments both Hits and Gets
    /// </summary>
    [Fact]
    public void RecordHit_ShouldIncrementBothHitsAndGets()
    {
        // Act
        _stats.RecordHit();

        // Assert
        Assert.Equal(1, _stats.Hits);
        Assert.Equal(1, _stats.Gets);
    }

    /// <summary>
    /// Story 2.2 - AC-5: Verify MISS tracking
    /// </summary>
    [Fact]
    public void RecordMiss_ShouldIncrementBothMissesAndGets()
    {
        // Act
        _stats.RecordMiss();

        // Assert
        Assert.Equal(1, _stats.Misses);
        Assert.Equal(1, _stats.Gets);
    }

    /// <summary>
    /// Story 2.2 - AC-6: Verify SET/DELETE tracking
    /// </summary>
    [Fact]
    public void RecordSet_ShouldIncrementSets()
    {
        // Act
        _stats.RecordSet();

        // Assert
        Assert.Equal(1, _stats.Sets);
    }

    [Fact]
    public void RecordDelete_ShouldIncrementDeletes()
    {
        // Act
        _stats.RecordDelete();

        // Assert
        Assert.Equal(1, _stats.Deletes);
    }

    /// <summary>
    /// Story 2.3 - AC-1: Verify RecordOperation enqueues timestamp
    /// </summary>
    [Fact]
    public void RecordOperation_ShouldIncrementOpsPerSecond()
    {
        // Act
        _stats.RecordOperation();

        // Assert
        Assert.Equal(1, _stats.GetOperationsPerSecond());
    }

    /// <summary>
    /// Story 2.3 - AC-2: Verify rolling window removes old timestamps
    /// </summary>
    [Fact]
    public void RecordOperation_ShouldRemoveOldTimestamps()
    {
        // Arrange - Record operation, then wait 1.1 seconds
        _stats.RecordOperation();
        System.Threading.Thread.Sleep(1100);

        // Act - Record another operation (this triggers cleanup)
        _stats.RecordOperation();

        // Assert - Should have only 1 operation (the new one, old one removed)
        Assert.Equal(1, _stats.GetOperationsPerSecond());
    }

    /// <summary>
    /// Story 2.3 - AC-3: Verify GetOperationsPerSecond accuracy
    /// </summary>
    [Fact]
    public void GetOperationsPerSecond_ShouldReturnAccurateCount()
    {
        // Arrange - Record multiple operations quickly
        for (int i = 0; i < 50; i++)
        {
            _stats.RecordOperation();
        }

        // Act
        var opsPerSec = _stats.GetOperationsPerSecond();

        // Assert
        Assert.Equal(50, opsPerSec);
    }

    /// <summary>
    /// Story 2.3 - AC-5: Verify rolling window under high frequency operations
    /// </summary>
    [Fact]
    public void GetOperationsPerSecond_HighFrequencyOperations()
    {
        // Arrange - Record 100 operations
        for (int i = 0; i < 100; i++)
        {
            _stats.RecordOperation();
        }

        // Act
        var opsPerSec1 = _stats.GetOperationsPerSecond();

        // Wait a bit
        System.Threading.Thread.Sleep(500);

        // Act - Record more operations
        for (int i = 0; i < 50; i++)
        {
            _stats.RecordOperation();
        }
        var opsPerSec2 = _stats.GetOperationsPerSecond();

        // Assert
        Assert.Equal(100, opsPerSec1);
        Assert.Equal(150, opsPerSec2); // All 100 + 50 new ones still within 1 second
    }

    /// <summary>
    /// Story 2.3 - AC-6: Verify concurrent RecordOperation
    /// </summary>
    [Fact]
    public void RecordOperation_ShouldBeThreadSafe()
    {
        // Arrange
        const int threadCount = 10;
        const int operationsPerThread = 100;
        var threads = new List<Thread>();

        // Act
        for (int t = 0; t < threadCount; t++)
        {
            var thread = new Thread(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    _stats.RecordOperation();
                }
            });
            threads.Add(thread);
            thread.Start();
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert
        Assert.Equal(threadCount * operationsPerThread, _stats.GetOperationsPerSecond());
    }

    /// <summary>
    /// Story 2.3 - AC-7: Verify performance (operations should complete quickly)
    /// </summary>
    [Fact]
    public void RecordOperation_ShouldHaveNegligibleOverhead()
    {
        // Arrange
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // Act - Record 1000 operations
        for (int i = 0; i < 1000; i++)
        {
            _stats.RecordOperation();
        }
        sw.Stop();

        // Assert - 1000 operations should take << 100ms (avg < 0.1ms per op)
        Assert.True(sw.Elapsed.TotalMilliseconds < 100, $"RecordOperation took {sw.Elapsed.TotalMilliseconds}ms for 1000 ops");
    }

    /// <summary>
    /// Story 2.3 - AC-8: Verify throughput measurement accuracy
    /// </summary>
    [Fact]
    public void GetOperationsPerSecond_ThroughputAccuracy()
    {
        // Arrange - Record exactly 100 operations
        for (int i = 0; i < 100; i++)
        {
            _stats.RecordOperation();
        }

        // Act
        var opsPerSec = _stats.GetOperationsPerSecond();

        // Assert - Should be exactly 100 (or very close given timing variations)
        Assert.InRange(opsPerSec, 95, 105); // ±5% acceptable
    }
}

/// <summary>
/// Unit tests for MemoryInfo class (Story 2.4)
/// Tests verify: Memory calculation, max limits, percentage calculation
/// </summary>
public class MemoryInfoTests
{
    /// <summary>
    /// Story 2.4 - AC-1: Verify MemoryInfo has required properties
    /// </summary>
    [Fact]
    public void MemoryInfo_ShouldHaveUsedBytesProperty()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 1024 };

        // Act & Assert
        Assert.Equal(1024, info.UsedBytes);
    }

    [Fact]
    public void MemoryInfo_ShouldCalculateUsedMB()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 1024 * 1024 }; // 1 MB

        // Act & Assert
        Assert.Equal(1.0, info.UsedMb, precision: 2);
    }

    [Fact]
    public void MemoryInfo_ShouldHaveMaxBytes()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 0 };

        // Act & Assert
        Assert.Equal(500 * 1024 * 1024, info.MaxBytes);
    }

    [Fact]
    public void MemoryInfo_ShouldHaveMaxMB_500()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 0 };

        // Act & Assert
        Assert.Equal(500.0, info.MaxMb);
    }

    /// <summary>
    /// Story 2.4 - AC-5: Verify percentage calculation
    /// </summary>
    [Fact]
    public void MemoryInfo_ShouldCalculatePercentUsed_0Percent()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 0 };

        // Act & Assert
        Assert.Equal(0.0, info.PercentUsed);
    }

    [Fact]
    public void MemoryInfo_ShouldCalculatePercentUsed_50Percent()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = (500 * 1024 * 1024) / 2 };

        // Act & Assert
        Assert.Equal(50.0, info.PercentUsed, precision: 1);
    }

    [Fact]
    public void MemoryInfo_ShouldCalculatePercentUsed_100Percent()
    {
        // Arrange
        var info = new MemoryInfo { UsedBytes = 500 * 1024 * 1024 };

        // Act & Assert
        Assert.Equal(100.0, info.PercentUsed, precision: 1);
    }

    [Fact]
    public void MemoryInfo_ShouldCalculatePercentUsed_WithSmallValue()
    {
        // Arrange - 1 KB out of 500 MB
        var info = new MemoryInfo { UsedBytes = 1024 };
        var expectedPercent = (1024.0 / (500.0 * 1024.0 * 1024.0)) * 100.0;

        // Act & Assert
        Assert.Equal(expectedPercent, info.PercentUsed, precision: 4);
    }
}

/// <summary>
/// Integration tests for CacheCore with CacheStats (Story 2.2, 2.3, 2.4)
/// Tests verify: Stats are updated correctly during cache operations
/// </summary>
public class CacheCoreStatsIntegrationTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly CacheCore _cache;
    private readonly CacheStats _stats;

    public CacheCoreStatsIntegrationTests()
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddLogging();
        services.AddSingleton<CacheStats>();
        services.AddSingleton<CacheCore>();
        _serviceProvider = services.BuildServiceProvider();
        _cache = _serviceProvider.GetRequiredService<CacheCore>();
        _stats = _serviceProvider.GetRequiredService<CacheStats>();
    }

    /// <summary>
    /// Story 2.2 - Integration: SET operations should increment Sets counter
    /// </summary>
    [Fact]
    public void CacheCore_Set_ShouldIncrementStats()
    {
        // Act
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");

        // Assert
        Assert.Equal(2, _stats.Sets);
    }

    /// <summary>
    /// Story 2.2 - Integration: Successful GET should record HIT
    /// </summary>
    [Fact]
    public void CacheCore_Get_HIT_ShouldIncrementHits()
    {
        // Arrange
        _cache.Set("key", "value");

        // Act
        _cache.Get("key");

        // Assert
        Assert.Equal(1, _stats.Hits);
        Assert.Equal(1, _stats.Gets);
    }

    /// <summary>
    /// Story 2.2 - Integration: Failed GET should record MISS
    /// </summary>
    [Fact]
    public void CacheCore_Get_MISS_ShouldIncrementMisses()
    {
        // Act
        _cache.Get("nonexistent");

        // Assert
        Assert.Equal(1, _stats.Misses);
        Assert.Equal(1, _stats.Gets);
    }

    /// <summary>
    /// Story 2.2 - Integration: DELETE should increment Delete counter
    /// </summary>
    [Fact]
    public void CacheCore_Delete_ShouldIncrementDeletes()
    {
        // Arrange
        _cache.Set("key", "value");

        // Act
        _cache.Delete("key");

        // Assert
        Assert.Equal(1, _stats.Deletes);
    }

    /// <summary>
    /// Story 2.2 - Integration: Hit rate calculation from real operations
    /// </summary>
    [Fact]
    public void CacheCore_Operations_HitRateCalculation()
    {
        // Arrange
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");
        _cache.Get("key1");  // HIT
        _cache.Get("key2");  // HIT
        _cache.Get("key3");  // MISS
        _cache.Get("key4");  // MISS

        // Act
        var hitRate = _stats.GetHitRate();

        // Assert - 2 hits out of 4 gets = 50%
        Assert.Equal(50.0, hitRate);
    }

    /// <summary>
    /// Story 2.3 - Integration: Every operation recorded for ops/sec
    /// </summary>
    [Fact]
    public void CacheCore_AllOperations_ShouldRecordForOpsPerSec()
    {
        // Act
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");
        _cache.Get("key1");
        _cache.Get("nonexistent");
        _cache.Delete("key1");

        // Assert - 5 total operations
        Assert.Equal(5, _stats.GetOperationsPerSecond());
    }

    /// <summary>
    /// Story 2.4 - Integration: GetMemoryUsage accuracy
    /// </summary>
    [Fact]
    public void CacheCore_GetMemoryUsage_ShouldCalculateAccurately()
    {
        // Arrange
        var key = "key";      // 3 chars = 6 bytes
        var value = "value";  // 5 chars = 10 bytes
        _cache.Set(key, value);
        // Expected: (3*2) + (5*2) + 64 = 6 + 10 + 64 = 80 bytes

        // Act
        var memory = _cache.GetMemoryUsage();

        // Assert
        Assert.Equal(80, memory.UsedBytes);
        Assert.True(memory.PercentUsed > 0);
        Assert.True(memory.PercentUsed < 0.00001); // Should be tiny fraction of 500MB
    }
}

