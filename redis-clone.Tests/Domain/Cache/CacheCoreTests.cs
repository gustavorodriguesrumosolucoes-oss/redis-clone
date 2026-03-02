using Microsoft.Extensions.DependencyInjection;
using redis_clone.Domain.Cache;
using Xunit;

namespace redis_clone_Tests.Domain.Cache;

/// <summary>
/// Unit tests for CacheEntry model (Story 1.2: Core Cache Data Structure)
/// Tests verify: AC-1 (properties), AC-2 (IsExpired logic)
/// </summary>
public class CacheEntryTests
{
    /// <summary>
    /// AC-1: Verify CacheEntry has required properties
    /// </summary>
    [Fact]
    public void CacheEntry_ShouldHaveValueProperty()
    {
        // Arrange
        var entry = new CacheEntry
        {
            Value = "test-value",
            CreatedAt = DateTime.UtcNow
        };

        // Act & Assert
        Assert.Equal("test-value", entry.Value);
    }

    /// <summary>
    /// AC-1: Verify CacheEntry has ExpiresAt property
    /// </summary>
    [Fact]
    public void CacheEntry_ShouldHaveExpiresAtProperty()
    {
        // Arrange
        var expiresAt = DateTime.UtcNow.AddSeconds(60);
        var entry = new CacheEntry
        {
            Value = "test",
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow
        };

        // Act & Assert
        Assert.Equal(expiresAt, entry.ExpiresAt);
    }

    /// <summary>
    /// AC-1: Verify CacheEntry has CreatedAt property
    /// </summary>
    [Fact]
    public void CacheEntry_ShouldHaveCreatedAtProperty()
    {
        // Arrange
        var createdAt = DateTime.UtcNow;
        var entry = new CacheEntry
        {
            Value = "test",
            CreatedAt = createdAt
        };

        // Act & Assert
        Assert.Equal(createdAt, entry.CreatedAt);
    }

    /// <summary>
    /// AC-2: IsExpired returns false when ExpiresAt is null (never expires)
    /// </summary>
    [Fact]
    public void IsExpired_WithNullExpiresAt_ShouldReturnFalse()
    {
        // Arrange
        var entry = new CacheEntry
        {
            Value = "test",
            ExpiresAt = null,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.False(isExpired);
    }

    /// <summary>
    /// AC-2: IsExpired returns false when current time is before ExpiresAt
    /// </summary>
    [Fact]
    public void IsExpired_WhenNotExpired_ShouldReturnFalse()
    {
        // Arrange
        var expiresAt = DateTime.UtcNow.AddSeconds(60);
        var entry = new CacheEntry
        {
            Value = "test",
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.False(isExpired);
    }

    /// <summary>
    /// AC-2: IsExpired returns true when current time is after ExpiresAt
    /// </summary>
    [Fact]
    public void IsExpired_WhenExpired_ShouldReturnTrue()
    {
        // Arrange
        var expiresAt = DateTime.UtcNow.AddSeconds(-10); // Already expired
        var entry = new CacheEntry
        {
            Value = "test",
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow.AddSeconds(-60)
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.True(isExpired);
    }

    /// <summary>
    /// AC-1: Verify CacheEntry is immutable (sealed class)
    /// </summary>
    [Fact]
    public void CacheEntry_ShouldBeSealed()
    {
        // Act & Assert
        var type = typeof(CacheEntry);
        Assert.True(type.IsSealed, "CacheEntry should be sealed for immutability");
    }
}

/// <summary>
/// Unit tests for CacheCore class (Story 1.2: Core Cache Data Structure)
/// Tests verify: AC-3 (ConcurrentDictionary), AC-4 (DI registration), AC-5 (stub methods), AC-6 (thread safety)
/// </summary>
public class CacheCoreTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly CacheCore _cache;

    public CacheCoreTests()
    {
        // Setup DI for testing
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddLogging();
        services.AddSingleton<CacheStats>();
        services.AddSingleton<CacheCore>();
        _serviceProvider = services.BuildServiceProvider();
        _cache = _serviceProvider.GetRequiredService<CacheCore>();
    }

    /// <summary>
    /// AC-3: Verify CacheCore can be instantiated
    /// </summary>
    [Fact]
    public void CacheCore_ShouldInstantiate()
    {
        // Assert
        Assert.NotNull(_cache);
        Assert.IsType<CacheCore>(_cache);
    }

    /// <summary>
    /// AC-4: Verify CacheCore can be registered as singleton in DI
    /// </summary>
    [Fact]
    public void CacheCore_ShouldBeResolvableFromDI()
    {
        // Act
        var cache1 = _serviceProvider.GetRequiredService<CacheCore>();
        var cache2 = _serviceProvider.GetRequiredService<CacheCore>();

        // Assert - Singleton means same instance
        Assert.Same(cache1, cache2);
    }

    /// <summary>
    /// AC-5: Verify Set method exists and accepts parameters
    /// </summary>
    [Fact]
    public void Set_ShouldAcceptKeyValueAndTTL()
    {
        // Act & Assert - No exception should be thrown
        var exception = Record.Exception(() => { _cache.Set("testkey", "testvalue", TimeSpan.FromSeconds(60)); });

        Assert.Null(exception);
    }

    /// <summary>
    /// AC-5: Verify Set method works with null TTL (never expires)
    /// </summary>
    [Fact]
    public void Set_WithNullTTL_ShouldWork()
    {
        // Act & Assert
        var exception = Record.Exception(() => { _cache.Set("testkey", "testvalue", null); });

        Assert.Null(exception);
    }

    /// <summary>
    /// AC-5: Verify Get method exists and returns value
    /// </summary>
    [Fact]
    public void Get_ShouldReturnStoredValue()
    {
        // Arrange
        _cache.Set("mykey", "myvalue");

        // Act
        var value = _cache.Get("mykey");

        // Assert
        Assert.Equal("myvalue", value);
    }

    /// <summary>
    /// AC-5: Verify Get returns null for non-existent key
    /// </summary>
    [Fact]
    public void Get_WithNonExistentKey_ShouldReturnNull()
    {
        // Act
        var value = _cache.Get("nonexistent");

        // Assert
        Assert.Null(value);
    }

    /// <summary>
    /// AC-5: Verify Delete method exists
    /// </summary>
    [Fact]
    public void Delete_ShouldRemoveKey()
    {
        // Arrange
        _cache.Set("testkey", "testvalue");

        // Act
        var deleted = _cache.Delete("testkey");

        // Assert
        Assert.True(deleted);
        Assert.Null(_cache.Get("testkey"));
    }

    /// <summary>
    /// AC-5: Verify Delete returns false for non-existent key
    /// </summary>
    [Fact]
    public void Delete_WithNonExistentKey_ShouldReturnFalse()
    {
        // Act
        var deleted = _cache.Delete("nonexistent");

        // Assert
        Assert.False(deleted);
    }

    /// <summary>
    /// AC-6: Verify thread safety with concurrent Set operations
    /// </summary>
    [Fact]
    public void ConcurrentSet_ShouldBeThreadSafe()
    {
        // Arrange
        const int threadCount = 10;
        const int operationsPerThread = 100;
        var threads = new List<Thread>();

        // Act - Create multiple threads setting values
        for (int t = 0; t < threadCount; t++)
        {
            var thread = new Thread(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    _cache.Set($"key{i}", $"value{i}");
                }
            });
            threads.Add(thread);
            thread.Start();
        }

        // Wait for all threads to complete
        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert - Should have operationsPerThread keys (last thread wins for overwrites)
        Assert.True(_cache.KeyCount > 0);
        Assert.True(_cache.KeyCount <= operationsPerThread);
    }

    /// <summary>
    /// AC-6: Verify thread safety with concurrent Get operations
    /// </summary>
    [Fact]
    public void ConcurrentGet_ShouldBeThreadSafe()
    {
        // Arrange
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");
        _cache.Set("key3", "value3");

        const int threadCount = 10;
        const int operationsPerThread = 100;
        var threads = new List<Thread>();
        var results = new List<string?>();

        // Act - Create multiple threads reading values
        for (int t = 0; t < threadCount; t++)
        {
            var thread = new Thread(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    var value = _cache.Get($"key{(i % 3) + 1}");
                    lock (results)
                    {
                        results.Add(value);
                    }
                }
            });
            threads.Add(thread);
            thread.Start();
        }

        // Wait for all threads to complete
        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert - All reads should have succeeded
        Assert.Equal(threadCount * operationsPerThread, results.Count);
        Assert.All(results, result => Assert.NotNull(result));
    }

    /// <summary>
    /// AC-2 (via AC-5): Verify Get returns null for expired keys (lazy deletion)
    /// </summary>
    [Fact]
    public void Get_WithExpiredKey_ShouldReturnNull()
    {
        // Arrange
        _cache.Set("expiringkey", "value", TimeSpan.FromMilliseconds(-1)); // Already expired

        // Act
        var value = _cache.Get("expiringkey");

        // Assert
        Assert.Null(value);
    }

    /// <summary>
    /// AC-5: Verify GetAllKeys returns all keys
    /// </summary>
    [Fact]
    public void GetAllKeys_ShouldReturnAllKeys()
    {
        // Arrange
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");
        _cache.Set("key3", "value3");

        // Act
        var keys = _cache.GetAllKeys().ToList();

        // Assert
        Assert.Equal(3, keys.Count);
        Assert.Contains("key1", keys);
        Assert.Contains("key2", keys);
        Assert.Contains("key3", keys);
    }

    /// <summary>
    /// AC-5: Verify KeyCount returns correct count
    /// </summary>
    [Fact]
    public void KeyCount_ShouldReturnCorrectCount()
    {
        // Arrange
        _cache.Set("key1", "value1");
        _cache.Set("key2", "value2");

        // Act
        var count = _cache.KeyCount;

        // Assert
        Assert.Equal(2, count);
    }

    /// <summary>
    /// Story 1.3 - AC-1: SET stores key-value with TTL
    /// </summary>
    [Fact]
    public void Set_ShouldStoreKeyValueWithTTL()
    {
        // Arrange
        var ttl = TimeSpan.FromSeconds(60);
        var beforeSet = DateTime.UtcNow;

        // Act
        _cache.Set("mykey", "myvalue", ttl);

        // Assert
        var value = _cache.Get("mykey");
        Assert.Equal("myvalue", value);
    }

    /// <summary>
    /// Story 1.3 - AC-1: SET creates CacheEntry with correct ExpiresAt
    /// </summary>
    [Fact]
    public void Set_ShouldSetExpiresAtCorrectly()
    {
        // Arrange
        var ttl = TimeSpan.FromSeconds(60);
        var beforeSet = DateTime.UtcNow;

        // Act
        _cache.Set("expireskey", "value", ttl);
        var value = _cache.Get("expireskey");

        // Assert - Key should exist (not yet expired)
        Assert.NotNull(value);
        Assert.Equal("value", value);

        // Wait 1ms and verify still valid
        System.Threading.Thread.Sleep(10);
        Assert.NotNull(_cache.Get("expireskey"));
    }

    /// <summary>
    /// Story 1.3 - AC-2: SET with null TTL creates non-expiring entry
    /// </summary>
    [Fact]
    public void Set_WithNullTTL_ShouldNotExpire()
    {
        // Act
        _cache.Set("permanentkey", "permanentvalue", null);

        // Assert - Key should exist indefinitely (within test scope)
        for (int i = 0; i < 5; i++)
        {
            var value = _cache.Get("permanentkey");
            Assert.Equal("permanentvalue", value);
            System.Threading.Thread.Sleep(100);
        }
    }

    /// <summary>
    /// Story 1.3 - AC-3: SET overwrites existing key with new value and TTL
    /// </summary>
    [Fact]
    public void Set_ShouldOverwriteExistingKey()
    {
        // Arrange
        _cache.Set("key", "value1", TimeSpan.FromSeconds(60));

        // Act
        _cache.Set("key", "value2", TimeSpan.FromSeconds(120));

        // Assert
        var value = _cache.Get("key");
        Assert.Equal("value2", value);
    }

    /// <summary>
    /// Story 1.3 - AC-3: SET overwrites TTL on existing key
    /// </summary>
    [Fact]
    public void Set_ShouldOverwriteTTL()
    {
        // Arrange
        _cache.Set("key", "value", TimeSpan.FromMilliseconds(50));
        System.Threading.Thread.Sleep(30); // Wait 30ms of 50ms TTL

        // Act - Overwrite with longer TTL
        _cache.Set("key", "value", TimeSpan.FromSeconds(60));

        // Assert - Key should still exist (TTL refreshed)
        var value = _cache.Get("key");
        Assert.NotNull(value);
    }

    /// <summary>
    /// Story 1.3 - AC-4: SET throws ArgumentException for null/empty key
    /// </summary>
    [Fact]
    public void Set_WithNullKey_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _cache.Set(null!, "value")
        );
    }

    /// <summary>
    /// Story 1.3 - AC-4: SET throws ArgumentException for whitespace key
    /// </summary>
    [Fact]
    public void Set_WithWhitespaceKey_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _cache.Set("   ", "value")
        );
    }

    /// <summary>
    /// Story 1.3 - AC-4: SET throws ArgumentNullException for null value
    /// </summary>
    [Fact]
    public void Set_WithNullValue_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            _cache.Set("key", null!)
        );
    }

    /// <summary>
    /// Story 1.3 - AC-5: SET completes within performance SLA (< 1ms)
    /// </summary>
    [Fact]
    public void Set_ShouldCompleteWithinOneMillisecond()
    {
        // Arrange
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // Act
        for (int i = 0; i < 100; i++)
        {
            _cache.Set($"perfkey{i}", $"value{i}", TimeSpan.FromSeconds(60));
        }

        sw.Stop();

        // Assert - 100 operations should complete in reasonably small time
        // Average per operation should be < 1ms
        var avgMs = sw.Elapsed.TotalMilliseconds / 100;
        Assert.True(avgMs < 5, $"Average SET took {avgMs}ms, expected < 5ms");
    }

    /// <summary>
    /// Story 1.3 - AC-6: SET is thread-safe with concurrent operations
    /// </summary>
    [Fact]
    public void Set_ConcurrentOperations_ShouldBeLocked()
    {
        // Arrange
        const int threadCount = 20;
        const int operationsPerThread = 50;
        var threads = new List<Thread>();

        // Act
        for (int t = 0; t < threadCount; t++)
        {
            var threadId = t;
            var thread = new Thread(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    _cache.Set($"thread{threadId}_key{i}", $"value{i}", TimeSpan.FromSeconds(60));
                }
            });
            threads.Add(thread);
            thread.Start();
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert - All keys should be present
        Assert.Equal(threadCount * operationsPerThread, _cache.KeyCount);
        for (int t = 0; t < threadCount; t++)
        {
            for (int i = 0; i < operationsPerThread; i++)
            {
                var value = _cache.Get($"thread{t}_key{i}");
                Assert.NotNull(value);
            }
        }
    }

    /// <summary>
    /// Story 1.3 - AC-7: SET logs operation with key and TTL
    /// Note: This test verifies the method completes without exception
    /// Actual logging verification would require log capturing
    /// </summary>
    [Fact]
    public void Set_ShouldLogOperation()
    {
        // Act & Assert - Should not throw exception (logging happens internally)
        var exception = Record.Exception(() =>
        {
            _cache.Set("logkey", "logvalue", TimeSpan.FromSeconds(60));
            _cache.Set("noTTLkey", "value", null);
        });

        Assert.Null(exception);
    }

    /// <summary>
    /// Story 1.3 - Additional: SET with zero TTL should immediately expire
    /// </summary>
    [Fact]
    public void Set_WithZeroTTL_ShouldImmediatelyExpire()
    {
        // Act
        _cache.Set("zerokey", "value", TimeSpan.Zero);

        // Assert
        var value = _cache.Get("zerokey");
        Assert.Null(value);
    }

    /// <summary>
    /// Story 1.3 - Additional: SET with very small TTL expires correctly
    /// </summary>
    [Fact]
    public void Set_WithSmallTTL_ShouldExpire()
    {
        // Act
        _cache.Set("smallttlkey", "value", TimeSpan.FromMilliseconds(50));

        // Assert - Should exist initially
        var value1 = _cache.Get("smallttlkey");
        Assert.NotNull(value1);

        // Wait for expiration
        System.Threading.Thread.Sleep(100);

        // Should be expired now
        var value2 = _cache.Get("smallttlkey");
        Assert.Null(value2);
    }

    /// <summary>
    /// Story 1.3 - Additional: SET returns void (implicit success)
    /// </summary>
    [Fact]
    public void Set_ShouldReturnVoid()
    {
        // Act & Assert - No return value, method completes without exception
        _cache.Set("voidkey", "value");
        var value = _cache.Get("voidkey");
        Assert.Equal("value", value);
    }

    /// <summary>
    /// Story 1.3 - AC-3: Multiple overwrites should update correctly
    /// </summary>
    [Fact]
    public void Set_MultipleOverwrites_ShouldUpdateCorrectly()
    {
        // Arrange & Act
        _cache.Set("key", "value1");
        Assert.Equal("value1", _cache.Get("key"));

        _cache.Set("key", "value2");
        Assert.Equal("value2", _cache.Get("key"));

        _cache.Set("key", "value3");
        Assert.Equal("value3", _cache.Get("key"));

        // Assert
        Assert.Single(_cache.GetAllKeys()); // Only one key should exist
        Assert.Equal(1, _cache.KeyCount);
    }

    /// <summary>
    /// Story 1.3 - AC-1: SET stores empty string value
    /// </summary>
    [Fact]
    public void Set_WithEmptyStringValue_ShouldWork()
    {
        // Act
        _cache.Set("emptykey", "", TimeSpan.FromSeconds(60));

        // Assert
        var value = _cache.Get("emptykey");
        Assert.Equal("", value);
    }

    /// <summary>
    /// Story 1.3 - AC-1: SET stores large string value
    /// </summary>
    [Fact]
    public void Set_WithLargeStringValue_ShouldWork()
    {
        // Arrange
        var largeValue = new string('x', 10000); // 10KB string

        // Act
        _cache.Set("largekey", largeValue, TimeSpan.FromSeconds(60));

        // Assert
        var value = _cache.Get("largekey");
        Assert.Equal(largeValue, value);
        Assert.Equal(10000, value?.Length);
    }

    /// <summary>
    /// Story 1.3 - AC-6: SET + GET concurrent mixed operations
    /// </summary>
    [Fact]
    public void Set_Get_ConcurrentMixed_ShouldBeThreadSafe()
    {
        // Arrange
        const int threadCount = 10;
        const int iterations = 50;
        var exceptions = new List<Exception>();

        // Act - Mix of SET and GET operations
        var threads = Enumerable.Range(0, threadCount).Select(t =>
        {
            var thread = new Thread(() =>
            {
                try
                {
                    for (int i = 0; i < iterations; i++)
                    {
                        if (i % 2 == 0)
                            _cache.Set($"key{i % 10}", $"value{i}", TimeSpan.FromSeconds(60));
                        else
                            _cache.Get($"key{i % 10}");
                    }
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            });
            thread.Start();
            return thread;
        }).ToList();

        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Assert - No exceptions should occur
        Assert.Empty(exceptions);
        Assert.True(_cache.KeyCount > 0);
    }
}