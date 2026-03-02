
namespace redis_clone.Domain.Cache;

/// <summary>
/// Tracks cache performance statistics including hits, misses, and operation counts.
/// Thread-safe implementation using ReaderWriterLockSlim for high-concurrency reads.
/// 
/// Story 2.2: CacheStats Model with Hit/Miss Tracking
/// </summary>
public class CacheStats
{
    // Performance statistics counters
    private long _hits;
    private long _misses;
    private long _sets;
    private long _gets;
    private long _deletes;

    // Rolling window for operations per second tracking (Story 2.3)
    private readonly Queue<DateTime> _operationTimestamps = new();

    // Thread-safe access control
    private readonly ReaderWriterLockSlim _lock = new();

    /// <summary>
    /// Total number of successful GET operations (hits).
    /// </summary>
    public long Hits
    {
        get
        {
            _lock.EnterReadLock();
            try
            {
                return _hits;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Total number of unsuccessful GET operations (misses).
    /// Includes both non-existent keys and expired keys.
    /// </summary>
    public long Misses
    {
        get
        {
            _lock.EnterReadLock();
            try
            {
                return _misses;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Total number of SET operations.
    /// </summary>
    public long Sets
    {
        get
        {
            _lock.EnterReadLock();
            try
            {
                return _sets;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Total number of GET operations (hits + misses).
    /// </summary>
    public long Gets
    {
        get
        {
            _lock.EnterReadLock();
            try
            {
                return _gets;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Total number of DELETE operations (successful deletions).
    /// </summary>
    public long Deletes
    {
        get
        {
            _lock.EnterReadLock();
            try
            {
                return _deletes;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Calculates the cache hit rate as a percentage (0-100).
    /// 
    /// Formula: (Hits / (Hits + Misses)) * 100
    /// Returns 0 if no GET operations have occurred yet.
    /// </summary>
    /// <returns>Hit rate percentage (0-100), or 0 if no GETs yet</returns>
    public double GetHitRate()
    {
        _lock.EnterReadLock();
        try
        {
            long totalGets = _hits + _misses;
            if (totalGets == 0)
                return 0;

            return (_hits / (double)totalGets) * 100.0;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    /// <summary>
    /// Records a cache HIT (successful GET operation).
    /// Thread-safe operation with write lock.
    /// </summary>
    public void RecordHit()
    {
        _lock.EnterWriteLock();
        try
        {
            _hits++;
            _gets++;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Records a cache MISS (unsuccessful GET operation).
    /// Thread-safe operation with write lock.
    /// </summary>
    public void RecordMiss()
    {
        _lock.EnterWriteLock();
        try
        {
            _misses++;
            _gets++;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Records a SET operation.
    /// Thread-safe operation with write lock.
    /// </summary>
    public void RecordSet()
    {
        _lock.EnterWriteLock();
        try
        {
            _sets++;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Records a DELETE operation.
    /// Thread-safe operation with write lock.
    /// </summary>
    public void RecordDelete()
    {
        _lock.EnterWriteLock();
        try
        {
            _deletes++;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Records an operation for ops/sec tracking (Story 2.3).
    /// Enqueues current timestamp and removes entries older than 1 second.
    /// Thread-safe operation with write lock.
    /// </summary>
    public void RecordOperation()
    {
        _lock.EnterWriteLock();
        try
        {
            var now = DateTime.UtcNow;
            var oneSecondAgo = now.AddSeconds(-1);

            // Enqueue current timestamp
            _operationTimestamps.Enqueue(now);

            // Remove old timestamps (> 1 second ago)
            while (_operationTimestamps.Count > 0 && _operationTimestamps.Peek() < oneSecondAgo)
            {
                _operationTimestamps.Dequeue();
            }
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Gets the operations per second based on rolling 1-second window.
    /// Returns count of operations in the last 1 second.
    /// Thread-safe operation with read lock.
    /// </summary>
    /// <returns>Operations per second (count of ops in last 1 sec)</returns>
    public long GetOperationsPerSecond()
    {
        _lock.EnterReadLock();
        try
        {
            return _operationTimestamps.Count;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    /// <summary>
    /// Resets all statistics to zero. Used for testing.
    /// Thread-safe operation with write lock.
    /// </summary>
    public void Reset()
    {
        _lock.EnterWriteLock();
        try
        {
            _hits = 0;
            _misses = 0;
            _sets = 0;
            _gets = 0;
            _deletes = 0;
            _operationTimestamps.Clear();
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }
}

