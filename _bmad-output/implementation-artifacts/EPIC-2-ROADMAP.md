# Epic 2: Operation Logging & Metrics - Implementation Roadmap

## Overview

Epic 2 builds on the completed Epic 1 (Core Cache Operations) to add comprehensive logging and metrics tracking. This epic enables developers to observe cache behavior, monitor performance, and ensure the system meets throughput and memory requirements.

---

## Stories Created

### ✅ Story 2.1: ILogger Integration for Cache Operations
**Status:** ready-for-dev (logging already implemented in Epic 1)
**Effort:** 0.5 hours (verification only)
**Dependencies:** Epic 1 complete
**Key Features:**
- SET operation logging: "SET {key} (TTL: {ttl}ms)"
- GET HIT logging: "GET {key} → HIT"
- GET MISS logging: "GET {key} → MISS" and "GET {key} → MISS (expired on access)"
- DELETE logging: "DELETE {key} → OK|NOT FOUND"

**Status:** All logging already implemented in CacheCore ✅

---

### 🔄 Story 2.2: CacheStats Model with Hit/Miss Tracking
**Status:** ready-for-dev (needs implementation)
**Effort:** 2-3 hours
**Dependencies:** Story 2.1 complete
**Key Features:**
- CacheStats model with properties: Hits, Misses, Sets, Gets, Deletes
- ReaderWriterLockSlim for thread-safe concurrent access
- GetHitRate() method: (Hits / (Hits + Misses)) * 100
- Integration with CacheCore to auto-track HIT/MISS events

**Implementation Tasks:**
1. Create CacheStats.cs with all properties
2. Implement ReaderWriterLockSlim protection
3. Inject CacheStats into CacheCore
4. Update CacheCore.Get() to track HIT/MISS and Get counter
5. Update CacheCore.Set() to track Sets counter
6. Update CacheCore.Delete() to track Deletes counter
7. Register CacheStats as singleton in DI
8. Write comprehensive unit tests

---

### 🔄 Story 2.3: Operations Per Second Tracking
**Status:** ready-for-dev (needs implementation)
**Effort:** 1-2 hours
**Dependencies:** Story 2.2 complete
**Key Features:**
- Rolling window (1 second) using Queue<DateTime>
- RecordOperation() enqueues timestamp with auto-cleanup
- GetOperationsPerSecond() returns count of timestamps in last 1 second
- Thread-safe via ReaderWriterLockSlim
- Verifies 1K+ ops/sec throughput capability

**Implementation Tasks:**
1. Add Queue<DateTime> to CacheStats
2. Implement RecordOperation() with cleanup logic
3. Implement GetOperationsPerSecond() method
4. Integrate RecordOperation calls into CacheCore for every operation
5. Write tests for rolling window correctness
6. Performance test: verify < 1% overhead
7. Throughput test: verify 1K+ ops/sec

---

### 🔄 Story 2.4: Memory Usage Tracking
**Status:** ready-for-dev (needs implementation)
**Effort:** 1-2 hours
**Dependencies:** Story 2.2 complete (can be done in parallel with 2.3)
**Key Features:**
- MemoryInfo model with UsedBytes, UsedMB, MaxMB, PercentUsed
- GetMemoryUsage() method in CacheCore
- Calculation: (keyLen * 2) + (valueLen * 2) + 64 bytes per entry
- MaxBytes = 500 MB (524,288,000 bytes)
- Performance: O(n) completes in < 5ms for 1000+ keys

**Implementation Tasks:**
1. Create MemoryInfo.cs model class
2. Create GetMemoryUsage() method in CacheCore
3. Implement memory calculation formula
4. Test calculation accuracy (±10% acceptable)
5. Performance test: verify < 5ms for 1000+ keys
6. Load test: verify accuracy with large datasets

---

## Recommended Implementation Sequence

```
1. Story 2.1 (0.5 hrs)  → Verify existing logging ✅
   ↓
2. Story 2.2 (2-3 hrs)  → Create CacheStats + integrate into CacheCore
   ├─ Creates stats tracking infrastructure
   ├─ Enables HIT/MISS tracking
   └─ Required for Stories 2.3 and 2.4
   ↓
3. Story 2.3 (1-2 hrs)  → Add rolling window ops/sec tracking
   └─ Builds on CacheStats to track throughput
   ↓
4. Story 2.4 (1-2 hrs)  → Add memory usage tracking
   └─ Complements stats with memory metrics
```

**Total Effort:** ~5-7 hours

---

## Integration Points with Epic 1

### CacheCore Changes Required:
1. **Inject CacheStats** - Constructor parameter
2. **Track HIT/MISS** - In Get() method:
   ```csharp
   if (found && !expired) {
       _stats.RecordHit();
       _stats.RecordOperation();
   } else {
       _stats.RecordMiss();
       _stats.RecordOperation();
   }
   ```
3. **Track SET** - In Set() method:
   ```csharp
   _stats.RecordSet();
   _stats.RecordOperation();
   ```
4. **Track DELETE** - In Delete() method:
   ```csharp
   if (deleted) {
       _stats.RecordDelete();
       _stats.RecordOperation();
   }
   ```

### DI Container Changes:
```csharp
services.AddSingleton<CacheStats>();  // Story 2.2
services.AddSingleton<CacheCore>();   // Already there, needs CacheStats injection
```

---

## Test Coverage Expected

### Story 2.2 Tests (CacheStats):
- ✅ Properties initialized correctly
- ✅ Increment operations work
- ✅ GetHitRate() calculation accuracy
- ✅ Thread-safe concurrent increments (10+ threads, 100+ ops each)
- ✅ Zero-division edge case (no GETs yet)
- ✅ 100% vs 0% hit rates

### Story 2.3 Tests (Ops/Sec):
- ✅ Rolling window correctly removes old timestamps
- ✅ GetOperationsPerSecond() accuracy within ±5%
- ✅ Concurrent RecordOperation calls (thread-safe)
- ✅ Performance: < 1% overhead on operations
- ✅ High throughput: 1000+ ops/sec validation

### Story 2.4 Tests (Memory):
- ✅ MemoryInfo properties calculate correctly
- ✅ GetMemoryUsage() iteration accuracy
- ✅ Percentage calculation (0-100%)
- ✅ Performance: < 5ms for 1000+ keys
- ✅ Load test: accuracy with large values (10KB+ each)

---

## Success Criteria for Epic 2

✅ All 4 stories completed and tested
✅ Logging fully integrated (already done in Epic 1)
✅ CacheStats tracking HIT/MISS/GET/SET/DELETE
✅ Operations per second measurable at 1K+ ops/sec
✅ Memory usage trackable and monitorable
✅ All tests passing (50+ new tests)
✅ No regressions in Epic 1 tests
✅ Ready for Epic 3 (REST API)

---

## Next Epic: Epic 3 - REST API for Cache Management

Once Epic 2 is complete, you'll be ready to implement Epic 3, which includes:
- Story 3.1: ASP.NET Core Web API Project Setup
- Story 3.2: GET /api/keys endpoint
- Story 3.3: GET /api/keys/{key} endpoint
- Story 3.4: POST /api/keys endpoint (SET)
- Story 3.5: DELETE /api/keys/{key} endpoint
- Story 3.6: GET /api/metrics endpoint
- Story 3.7: GET /api/logs endpoint

The metrics from Epic 2 will be exposed via the REST API in Epic 3.

---

## Remaining Epics

After completing Epics 1-3 (Core Cache + Logging + REST API):
- **Epic 4:** Angular Management UI Foundation
- **Epic 5:** Quick Operation Console
- **Epic 6:** Real-Time Metrics Dashboard
- **Epic 7:** Operation Logs Viewer
- **Epic 8:** Data Browser & TTL Management
- **Epic 9:** RESP Protocol Support (Phase 2)

---

## Ready to Start?

Would you like me to:
1. **Start implementing Story 2.2** (CacheStats) - requires creating new class and integrating with CacheCore
2. **Review and verify Story 2.1** (logging) - quick verification of existing implementation
3. **Create all supporting files** - generate stub implementations for all stories
4. **Something else?**

Just let me know what you'd like to do next!

