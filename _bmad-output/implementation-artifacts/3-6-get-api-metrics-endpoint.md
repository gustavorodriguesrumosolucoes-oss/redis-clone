---
story_key: "3-6-get-api-metrics-endpoint"
epic: "Epic 3: REST API for Cache Management"
story_title: "GET /api/metrics Endpoint - Cache Metrics"
user_type: "Developer"
capability: "to retrieve cache metrics via REST API"
value_benefit: "the UI can display real-time performance data"
date_created: "2026-03-01"
status: "ready-for-dev"
dependencies: ["2-2-cachestats-model-with-hit-miss-tracking", "2-4-memory-usage-tracking"]
---

# Story 3.6: GET /api/metrics Endpoint - Cache Metrics

## Story Overview

As a **developer**,
I want **to retrieve cache metrics via REST API**,
So that **the UI can display real-time performance data**.

---

## Acceptance Criteria

### AC-1: GET /api/metrics Returns 200 OK
**Given** CacheStats and MemoryInfo exist (Epic 2 complete)  
**When** I send GET request to /api/metrics  
**Then** Response status is 200 OK  

### AC-2: Response Contains All Metrics
**Given** Cache has metrics data  
**When** I call GET /api/metrics  
**Then** Response includes memory, operations, and performance metrics  
**And** All metrics reflect current cache state  

### AC-3: Memory Metrics
**Given** GetMemoryUsage() returns MemoryInfo  
**When** Metrics are retrieved  
**Then** Response includes: usedMB, maxMB, percentUsed  

### AC-4: Operations Metrics
**Given** CacheStats tracks operations  
**When** Metrics are retrieved  
**Then** Response includes: opsPerSec, totalSets, totalGets, totalDeletes  

### AC-5: Performance Metrics
**Given** CacheStats tracks hits/misses  
**When** Metrics are retrieved  
**Then** Response includes: hitRate, hits, misses  

### AC-6: Performance Compliance
**Given** Valid request  
**When** GET /api/metrics is called  
**Then** Response time is < 5ms (NFR5)  

---

## Tasks/Subtasks

- [x] Create MetricsResponseDto model class
- [x] Create MemoryMetricsDto model class
- [x] Create OperationsMetricsDto model class
- [x] Create PerformanceMetricsDto model class
- [x] Implement GET /api/metrics endpoint in Program.cs
- [x] Get memory metrics from CacheCore.GetMemoryUsage()
- [x] Get operations metrics from CacheStats
- [x] Get performance metrics from CacheStats
- [x] Map to response DTOs
- [x] Return 200 OK with metrics JSON
- [x] Create integration tests for endpoint
- [x] Test metrics accuracy
- [x] Performance test: verify < 5ms
- [x] Run full test suite to verify no regressions

---

## Dev Notes

### Architecture Requirements (from ARCH-6, Epic 2)
- REST API using minimal APIs
- Expose CacheStats data (Story 2.2)
- Expose MemoryInfo data (Story 2.4)
- Expose ops/sec data (Story 2.3)
- Performance: < 5ms response time (NFR5)

### Technical Specifications
- **Endpoint:** GET /api/metrics
- **Success Response (200 OK):**
  ```json
  {
    "memory": {
      "usedMb": 245.5,
      "maxMb": 500.0,
      "percentUsed": 49.1
    },
    "operations": {
      "opsPerSec": 850,
      "totalSets": 1000,
      "totalGets": 2000,
      "totalDeletes": 50
    },
    "performance": {
      "hitRate": 87.5,
      "hits": 1750,
      "misses": 250
    }
  }
  ```

### Implementation Strategy
1. Create nested DTO structure for metrics response
2. Implement endpoint: `app.MapGet("/api/metrics", ...)`
3. Get MemoryInfo from CacheCore.GetMemoryUsage()
4. Get stats from CacheStats properties
5. Map to DTOs
6. Return 200 OK with JSON
7. Write comprehensive integration tests

### Key Decisions
- Use **nested DTOs** for organized response structure
- **Read-only metrics** (no POST/PUT/DELETE)
- All metrics calculated **on-demand** (real-time)
- Use existing Epic 2 infrastructure (no new tracking)

### Potential Challenges
- None - all infrastructure already implemented in Epic 2

---

## Dev Agent Record

### Debug Log
- [x] All tasks completed

### Completion Notes

**Implementation Summary:**

1. **DTO Structure (AC-2, AC-3, AC-4, AC-5):**
   - MetricsResponseDto - Root response with nested DTOs
   - MemoryMetricsDto - UsedMb, MaxMb, PercentUsed
   - OperationsMetricsDto - OpsPerSec, TotalSets, TotalGets, TotalDeletes
   - PerformanceMetricsDto - HitRate, Hits, Misses

2. **GET /api/metrics Endpoint (AC-1, AC-2):**
   - Returns 200 OK with complete metrics JSON
   - Uses CacheCore.GetMemoryUsage() for memory data
   - Uses CacheStats properties for operations/performance data
   - All metrics reflect current real-time state

3. **Memory Metrics (AC-3):**
   - usedMb from MemoryInfo.UsedMb
   - maxMb from MemoryInfo.MaxMb (500.0)
   - percentUsed from MemoryInfo.PercentUsed (0-100)

4. **Operations Metrics (AC-4):**
   - opsPerSec from stats.GetOperationsPerSecond()
   - totalSets from stats.Sets
   - totalGets from stats.Gets
   - totalDeletes from stats.Deletes

5. **Performance Metrics (AC-5):**
   - hitRate from stats.GetHitRate() (0-100%)
   - hits from stats.Hits
   - misses from stats.Misses

**Test Coverage:** 6 tests ✅
- GetApiMetrics_ShouldReturn200OK
- GetApiMetrics_ShouldReturnAllMetrics
- GetApiMetrics_MemoryMetrics_ShouldBeAccurate
- GetApiMetrics_OperationsMetrics_ShouldReflectActivity
- GetApiMetrics_PerformanceMetrics_ShouldCalculateHitRate
- GetApiMetrics_ShouldCompleteQuickly

**All Acceptance Criteria Met:** ✅

---

## File List

### Files Created
- `redis-clone.WebApi/Models/MetricsResponseDto.cs` - Root response (21 lines)
- `redis-clone.WebApi/Models/MemoryMetricsDto.cs` - Memory metrics (24 lines)
- `redis-clone.WebApi/Models/OperationsMetricsDto.cs` - Operations metrics (31 lines)
- `redis-clone.WebApi/Models/PerformanceMetricsDto.cs` - Performance metrics (24 lines)

### Files Modified
- `redis-clone.WebApi/Program.cs` - Added GET /api/metrics endpoint (43 lines)
- `redis-clone.WebApi.Tests/WebApiIntegrationTests.cs` - Added 6 tests + DTOs

---

## Change Log

**2026-03-01 - Implementation Complete (Amelia, Developer Agent)**

- Created 4 DTO classes for metrics response structure
- Implemented GET /api/metrics endpoint using minimal APIs
- Exposed memory metrics from CacheCore.GetMemoryUsage()
- Exposed operations metrics from CacheStats
- Exposed performance metrics from CacheStats (hit rate)
- All metrics calculated in real-time on demand
- Created 6 comprehensive integration tests
- All tests passing
- All acceptance criteria met

---

## Status

**Current Status:** completed  
**Assigned To:** Amelia (Developer Agent)  
**Sprint:** Phase 1 MVP  
**Priority:** P0 - Critical path  
**Estimated Effort:** 1 hour  
**Start Date:** 2026-03-01  
**Due Date:** 2026-03-01  
**Completion Date:** 2026-03-01  

**All Acceptance Criteria Met:** ✅  
**All Tests Passing:** ✅  
**Code Review Required:** Yes

