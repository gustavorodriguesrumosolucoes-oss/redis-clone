---
stepsCompleted: [1, 2, 3, 4]
workflowStatus: COMPLETE
inputDocuments:
  - product-brief-redis-clone-2026-03-01.md
  - architecture.md
  - ux-design-specification.md
  - architectural-review-ux-design.md
workflowType: 'epics-and-stories'
project_name: 'redis-clone'
user_name: 'Gustavo.rodrigues'
date: '2026-03-01'
---

# redis-clone - Epic Breakdown

## Overview

This document provides the complete epic and story breakdown for redis-clone, decomposing the requirements from the Product Brief, UX Design, Architecture, and Architectural Review into implementable stories.

## Requirements Inventory

### Functional Requirements

**FR1:** String-based key-value data storage (primary data structure)

**FR2:** SET operation - Store a key-value pair with optional TTL

**FR3:** GET operation - Retrieve value by key, perform lazy deletion if expired

**FR4:** DELETE operation - Remove a key-value pair immediately

**FR5:** TTL (Time-To-Live) management - Support expiration timestamps on keys

**FR6:** Lazy deletion strategy - Keys remain in memory until accessed and found expired

**FR7:** Operation logging via ILogger - Log all cache operations (GET, SET, DELETE) with context

**FR8:** Angular UI - Data browser to view all stored keys and values

**FR9:** Angular UI - Operations console for CRUD operations (Create, Read, Update, Delete)

**FR10:** Angular UI - TTL management interface to view and modify expiration times

**FR11:** Angular UI - Monitoring dashboard showing memory usage, hit rates, performance metrics

**FR12:** Angular UI - Real-time operation logs viewer

**FR13:** REST API - List all keys endpoint (GET /api/keys)

**FR14:** REST API - Get specific key endpoint (GET /api/keys/{key})

**FR15:** REST API - Set/create key endpoint (POST /api/keys)

**FR16:** REST API - Delete key endpoint (DELETE /api/keys/{key})

**FR17:** REST API - Get metrics endpoint (GET /api/metrics)

**FR18:** REST API - Get operation logs endpoint (GET /api/logs)

**FR19:** Memory usage tracking - Calculate and expose current memory usage

**FR20:** Hit rate calculation - Track cache hits and misses

**FR21:** Operations per second tracking - Calculate ops/sec using rolling window

**FR22:** RESP protocol subset - Support basic Redis commands (PING, SET, GET, DEL, KEYS)

---

### Non-Functional Requirements

**NFR1:** Performance - Achieve 1,000 operations per second throughput

**NFR2:** Memory constraint - Operate within 500 MB maximum memory limit

**NFR3:** Concurrency - Handle multi-threaded concurrent requests safely

**NFR4:** Response time - Cache operations complete in < 1ms (p50), < 2ms (p99)

**NFR5:** API response time - REST API responses complete in < 10ms

**NFR6:** Frontend perceived performance - User sees feedback within < 100ms

**NFR7:** Thread safety - All cache operations must be thread-safe using ConcurrentDictionary

**NFR8:** Real-time updates - UI displays live metrics and logs with minimal lag

**NFR9:** Educational clarity - Code must be readable, commented, and approachable for learning

**NFR10:** Observability - Complete transparency into cache operations, metrics, and state

**NFR11:** Scalability - Support up to 1,000 keys displayed in UI (with pagination)

**NFR12:** Accessibility - UI must meet WCAG 2.1 AA compliance standards

**NFR13:** No persistence - Pure in-memory cache, no disk storage

**NFR14:** Distributed capability - Architecture supports multi-instance deployment (Phase 2)

**NFR15:** Memory limit enforcement - Prevent SET operations when memory exceeds 95% capacity

---

### Additional Requirements

**From Architecture:**

- **ARCH-1:** Use ConcurrentDictionary<string, CacheEntry> as core data structure
- **ARCH-2:** Implement ReaderWriterLockSlim for metrics and logging protection
- **ARCH-3:** Timestamp-based lazy deletion using DateTime.UtcNow comparisons
- **ARCH-4:** .NET Console Application with DI container (Microsoft.Extensions.DependencyInjection)
- **ARCH-5:** ILogger integration for operation logging
- **ARCH-6:** REST API using ASP.NET Core minimal APIs or controllers
- **ARCH-7:** CacheEntry model with Value, ExpiresAt, CreatedAt fields
- **ARCH-8:** MemoryInfo model with UsedMB, MaxMB, PercentUsed fields
- **ARCH-9:** CacheStats model tracking Hits, Misses, Sets, Gets, Deletes
- **ARCH-10:** Operations per second calculation using rolling window (last 1 second)
- **ARCH-11:** Memory tracking with approximate calculation (key + value + metadata bytes)
- **ARCH-12:** SetResult enum with Success, MemoryLimitExceeded, InvalidKey, InvalidValue

**From UX Design:**

- **UX-1:** Clean & Minimal design direction (Notion-inspired aesthetic)
- **UX-2:** Tailwind CSS + Angular Material for design system
- **UX-3:** Sidebar navigation with sections: Operations, Data, Metrics, Logs
- **UX-4:** Quick Operation Form with Key, Value, TTL inputs
- **UX-5:** Metrics Dashboard with Memory Gauge, Ops/Sec Counter, Hit Rate Display
- **UX-6:** Operation Log Panel with auto-scroll, filtering, and search
- **UX-7:** Keys List/Browser with search, sort, and detail view
- **UX-8:** Real-time polling (1000ms for metrics, 500ms for logs) - Phase 1
- **UX-9:** Visual feedback - operation results appear in multiple places simultaneously
- **UX-10:** Lazy deletion observability - show "Key expired on access" in logs
- **UX-11:** Performance degradation visibility - metrics show when constraints approached
- **UX-12:** TTL countdown display - show remaining time for keys with expiration

**From Architectural Review Gaps:**

- **GAP-1:** Implement GetMemoryUsage() method in CacheCore
- **GAP-2:** Implement RecordOperation() and GetOperationsPerSecond() in CacheStats
- **GAP-3:** Add memory limit enforcement before SET operations
- **GAP-4:** Document real-time update strategy (polling intervals, WebSocket path)
- **GAP-5:** Add performance SLAs documentation
- **GAP-6:** Add UI scalability limits (pagination 1000 keys, ring buffer 10,000 logs)
- **GAP-7:** Add security model documentation (Phase 1: no auth, Phase 2: API keys)

---

### FR Coverage Map

**FR1:** Epic 1 - String-based key-value data storage  
**FR2:** Epic 1 - SET operation with optional TTL  
**FR3:** Epic 1 - GET operation with lazy deletion  
**FR4:** Epic 1 - DELETE operation  
**FR5:** Epic 1 - TTL management support  
**FR6:** Epic 1 - Lazy deletion strategy  
**FR7:** Epic 2 - Operation logging via ILogger  
**FR8:** Epic 4 (partial), Epic 8 - Angular UI data browser  
**FR9:** Epic 5 - Operations console for CRUD  
**FR10:** Epic 8 - TTL management interface  
**FR11:** Epic 6 - Monitoring dashboard  
**FR12:** Epic 7 - Real-time operation logs viewer  
**FR13:** Epic 3 - REST API list all keys  
**FR14:** Epic 3 - REST API get specific key  
**FR15:** Epic 3 - REST API set/create key  
**FR16:** Epic 3 - REST API delete key  
**FR17:** Epic 3 - REST API get metrics  
**FR18:** Epic 3 - REST API get operation logs  
**FR19:** Epic 2 - Memory usage tracking  
**FR20:** Epic 2 - Hit rate calculation  
**FR21:** Epic 2 - Operations per second tracking  
**FR22:** Epic 9 - RESP protocol subset (Phase 2)  

---

## Epic List

### Epic 1: Core Cache Operations
Developers can store, retrieve, and delete string key-value pairs in memory with TTL support and lazy deletion.  
**FRs covered:** FR1, FR2, FR3, FR4, FR5, FR6

### Epic 2: Operation Logging & Metrics
Developers can observe all cache operations through comprehensive logging and track performance metrics (hits, misses, ops/sec, memory).  
**FRs covered:** FR7, FR19, FR20, FR21

### Epic 3: REST API for Cache Management
Developers can interact with the cache through HTTP REST API endpoints for all CRUD operations, metrics, and logs.  
**FRs covered:** FR13, FR14, FR15, FR16, FR17, FR18

### Epic 4: Angular Management UI Foundation
Developers can access the cache via a clean, minimal web interface with navigation and professional design.  
**FRs covered:** FR8 (partial)

### Epic 5: Quick Operation Console
Developers can perform cache operations (SET, GET, DELETE) through a visual form and see immediate results.  
**FRs covered:** FR9

### Epic 6: Real-Time Metrics Dashboard
Developers can monitor cache performance through live metrics visualization (memory, ops/sec, hit rate).  
**FRs covered:** FR11

### Epic 7: Operation Logs Viewer
Developers can observe all cache operations in real-time through an auto-scrolling log panel with filtering.  
**FRs covered:** FR12

### Epic 8: Data Browser & TTL Management
Developers can browse all cached keys, view details, and manage TTL expiration times through a searchable interface.  
**FRs covered:** FR8, FR10

### Epic 9: RESP Protocol Support (Phase 2)
Developers can connect to redis-clone using standard Redis clients via RESP protocol.  
**FRs covered:** FR22

---

<!-- Epics and stories will be appended in subsequent steps -->

## Epic 1: Core Cache Operations

Developers can store, retrieve, and delete string key-value pairs in memory with TTL support and lazy deletion.

### Story 1.1: Project Setup & DI Configuration

As a **developer**,
I want **a .NET console application with dependency injection configured**,
So that **I have a foundation for building the cache with proper service registration**.

**Acceptance Criteria:**

**Given** I have .NET SDK installed
**When** I run `dotnet new console -n redis-clone`
**Then** A new .NET console project is created
**And** The project includes Microsoft.Extensions.DependencyInjection package
**And** The project includes Microsoft.Extensions.Logging package
**And** The project includes Microsoft.Extensions.Logging.Console package
**And** Program.cs configures a ServiceCollection with DI container
**And** ILogger<T> is registered and available for dependency injection
**And** The application runs and outputs "redis-clone initialized" to console

---

### Story 1.2: Core Cache Data Structure

As a **developer**,
I want **a ConcurrentDictionary-based cache core with CacheEntry model**,
So that **I can store key-value pairs with metadata in a thread-safe manner**.

**Acceptance Criteria:**

**Given** The project has DI configured (Story 1.1 complete)
**When** I create the CacheCore class
**Then** CacheCore contains a private ConcurrentDictionary<string, CacheEntry> field
**And** CacheEntry model has properties: Value (string), ExpiresAt (DateTime?), CreatedAt (DateTime)
**And** CacheEntry has an IsExpired property that returns true if DateTime.UtcNow > ExpiresAt
**And** CacheCore is registered as a singleton in DI container
**And** CacheCore has public methods: Set, Get, Delete (stubbed for now)
**And** Unit tests verify ConcurrentDictionary thread safety

---

### Story 1.3: SET Operation with Optional TTL

As a **developer**,
I want **to store a key-value pair with optional TTL**,
So that **data is cached in memory with expiration support**.

**Acceptance Criteria:**

**Given** CacheCore is initialized (Story 1.2 complete)
**When** I call CacheCore.Set("mykey", "myvalue", TimeSpan.FromSeconds(60))
**Then** The key-value pair is stored in the ConcurrentDictionary
**And** CacheEntry.Value is "myvalue"
**And** CacheEntry.ExpiresAt is set to DateTime.UtcNow + 60 seconds
**And** CacheEntry.CreatedAt is set to DateTime.UtcNow
**And** If no TTL is provided, ExpiresAt is null (never expires)
**And** If the key already exists, it is overwritten with new value and TTL
**And** Unit tests verify SET operation completes in < 1ms (NFR4)
**And** Unit tests verify concurrent SET operations are thread-safe

---

### Story 1.4: GET Operation with Lazy Deletion

As a **developer**,
I want **to retrieve a value by key with lazy deletion of expired keys**,
So that **I can access cached data and automatically remove expired entries on access**.

**Acceptance Criteria:**

**Given** CacheCore has keys stored via SET (Story 1.3 complete)
**When** I call CacheCore.Get("mykey") and the key exists and is not expired
**Then** The value "myvalue" is returned
**And** The CacheEntry remains in the dictionary

**When** I call CacheCore.Get("expiredkey") and the key exists but IsExpired is true
**Then** Null is returned
**And** The key is removed from the ConcurrentDictionary (lazy deletion)

**When** I call CacheCore.Get("nonexistent") and the key does not exist
**Then** Null is returned
**And** No exception is thrown

**And** Unit tests verify GET operation completes in < 1ms (NFR4)
**And** Unit tests verify lazy deletion removes expired keys correctly
**And** Unit tests verify concurrent GET operations are thread-safe

---

### Story 1.5: DELETE Operation

As a **developer**,
I want **to immediately remove a key-value pair from the cache**,
So that **I can explicitly delete cached data before expiration**.

**Acceptance Criteria:**

**Given** CacheCore has keys stored via SET (Story 1.3 complete)
**When** I call CacheCore.Delete("mykey") and the key exists
**Then** The key is removed from the ConcurrentDictionary
**And** True is returned indicating successful deletion

**When** I call CacheCore.Delete("nonexistent") and the key does not exist
**Then** False is returned indicating key was not found
**And** No exception is thrown

**And** Unit tests verify DELETE operation completes in < 1ms (NFR4)
**And** Unit tests verify concurrent DELETE operations are thread-safe
**And** Unit tests verify GET after DELETE returns null

---

## Epic 2: Operation Logging & Metrics

Developers can observe all cache operations through comprehensive logging and track performance metrics (hits, misses, ops/sec, memory).

### Story 2.1: ILogger Integration for Cache Operations

As a **developer**,
I want **all cache operations logged via ILogger with full context**,
So that **I can observe and debug cache behavior through operation logs**.

**Acceptance Criteria:**

**Given** CacheCore operations are functional (Epic 1 complete)
**When** CacheCore.Set is called
**Then** ILogger logs an Information entry with format "SET {key} TTL={ttl}ms"

**When** CacheCore.Get is called and key exists
**Then** ILogger logs an Information entry with format "GET {key} → HIT"

**When** CacheCore.Get is called and key is expired
**Then** ILogger logs an Information entry with format "GET {key} → MISS (expired on access)"

**When** CacheCore.Get is called and key doesn't exist
**Then** ILogger logs an Information entry with format "GET {key} → MISS"

**When** CacheCore.Delete is called
**Then** ILogger logs an Information entry with format "DELETE {key} → {result}"

**And** All log entries include timestamps automatically
**And** Log output is visible in console during development

---

### Story 2.2: CacheStats Model with Hit/Miss Tracking

As a **developer**,
I want **a CacheStats model that tracks hits, misses, and operation counts**,
So that **I can calculate hit rates and monitor cache effectiveness**.

**Acceptance Criteria:**

**Given** CacheCore operations are functional (Epic 1 complete)
**When** I create the CacheStats class
**Then** CacheStats has properties: Hits (long), Misses (long), Sets (long), Gets (long), Deletes (long)
**And** CacheStats is protected by ReaderWriterLockSlim for thread-safe updates
**And** CacheStats has method GetHitRate() returning (Hits / (Hits + Misses)) * 100
**And** CacheStats is registered as singleton in DI

**When** CacheCore.Get finds a key
**Then** CacheStats.Hits increments by 1
**And** CacheStats.Gets increments by 1

**When** CacheCore.Get doesn't find a key or finds expired key
**Then** CacheStats.Misses increments by 1
**And** CacheStats.Gets increments by 1

**When** CacheCore.Set is called
**Then** CacheStats.Sets increments by 1

**When** CacheCore.Delete is called
**Then** CacheStats.Deletes increments by 1

**And** Unit tests verify thread-safe stat updates under concurrent access

---

### Story 2.3: Operations Per Second Tracking

As a **developer**,
I want **to track operations per second using a rolling window**,
So that **I can monitor cache throughput and meet the 1K ops/sec requirement**.

**Acceptance Criteria:**

**Given** CacheStats exists (Story 2.2 complete)
**When** I add RecordOperation() method to CacheStats
**Then** The method enqueues DateTime.UtcNow to a Queue<DateTime>
**And** The queue is protected by ReaderWriterLockSlim write lock
**And** Old timestamps (> 1 second ago) are dequeued automatically

**When** I add GetOperationsPerSecond() method
**Then** It returns the count of timestamps in the queue (last 1 second)
**And** The method uses ReaderWriterLockSlim read lock for thread safety

**When** CacheCore operations execute (GET, SET, DELETE)
**Then** Each operation calls CacheStats.RecordOperation()

**And** Unit tests verify ops/sec calculation accuracy
**And** Integration tests verify 1K ops/sec throughput (NFR1)

---

### Story 2.4: Memory Usage Tracking

As a **developer**,
I want **to track approximate memory usage of cached data**,
So that **I can monitor memory consumption and enforce the 500MB limit**.

**Acceptance Criteria:**

**Given** CacheCore exists (Epic 1 complete)
**When** I create MemoryInfo model
**Then** MemoryInfo has properties: UsedBytes (long), UsedMB (double), MaxBytes (long), MaxMB (double), PercentUsed (double)

**When** I implement GetMemoryUsage() in CacheCore
**Then** It iterates through all CacheEntry items
**And** For each entry, calculates: (key.Length * 2) + (value.Length * 2) + 64 bytes
**And** Returns MemoryInfo with UsedMB, MaxMB (500), and PercentUsed

**And** MaxBytes is 500 * 1024 * 1024 (500MB)
**And** PercentUsed is (UsedBytes / MaxBytes) * 100
**And** Unit tests verify memory calculation accuracy (±10% acceptable)
**And** Performance tests verify GetMemoryUsage() completes in < 5ms

---

## Epic 3: REST API for Cache Management

Developers can interact with the cache through HTTP REST API endpoints for all CRUD operations, metrics, and logs.

### Story 3.1: ASP.NET Core Web API Project Setup

As a **developer**,
I want **an ASP.NET Core Web API project integrated with the cache core**,
So that **I can expose HTTP endpoints for cache management**.

**Acceptance Criteria:**

**Given** CacheCore and CacheStats exist (Epics 1-2 complete)
**When** I create a new ASP.NET Core Web API project
**Then** The project uses minimal APIs or controllers architecture
**And** The project references the cache core library/project
**And** DI container registers CacheCore and CacheStats as singletons
**And** CORS is configured to allow Angular UI requests (localhost:4200)
**And** The API runs on http://localhost:5000
**And** A health check endpoint GET /health returns "OK"

---

### Story 3.2: GET /api/keys Endpoint - List All Keys

As a **developer**,
I want **to retrieve all non-expired keys via REST API**,
So that **the UI can display a list of cached keys**.

**Acceptance Criteria:**

**Given** CacheCore has keys stored (Epic 1 complete)
**When** I send GET request to /api/keys
**Then** The response status is 200 OK
**And** The response body is JSON array of key objects: [{"key": "mykey", "ttl": 58, "createdAt": "2026-03-01T14:23:45Z"}]
**And** Only non-expired keys are included
**And** TTL is calculated as (ExpiresAt - DateTime.UtcNow).TotalSeconds
**And** If no keys exist, returns empty array []
**And** Response time is < 10ms (NFR5)

---

### Story 3.3: GET /api/keys/{key} Endpoint - Get Specific Key

As a **developer**,
I want **to retrieve a specific key's value via REST API**,
So that **the UI can display key details**.

**Acceptance Criteria:**

**Given** CacheCore has keys stored (Epic 1 complete)
**When** I send GET request to /api/keys/mykey and key exists
**Then** The response status is 200 OK
**And** The response body is JSON: {"key": "mykey", "value": "myvalue", "ttl": 58, "createdAt": "2026-03-01T14:23:45Z"}

**When** I send GET request to /api/keys/nonexistent
**Then** The response status is 404 Not Found
**And** The response body is JSON: {"error": "Key not found"}

**When** I send GET request to /api/keys/expiredkey and key is expired
**Then** The response status is 404 Not Found
**And** The key is removed from cache (lazy deletion)
**And** The response body is JSON: {"error": "Key not found (expired)"}

**And** Response time is < 5ms (NFR5)

---

### Story 3.4: POST /api/keys Endpoint - Set/Create Key

As a **developer**,
I want **to create or update a key via REST API**,
So that **the UI can perform SET operations**.

**Acceptance Criteria:**

**Given** CacheCore is functional (Epic 1 complete)
**When** I send POST request to /api/keys with JSON body: {"key": "mykey", "value": "myvalue", "ttlSeconds": 60}
**Then** The response status is 201 Created
**And** The key is stored in cache with TTL
**And** The response body is JSON: {"success": true, "key": "mykey"}

**When** Memory usage is > 95% (Story 2.4 complete)
**Then** The response status is 507 Insufficient Storage
**And** The response body is JSON: {"error": "Memory limit exceeded", "memoryUsed": "480MB", "memoryMax": "500MB"}
**And** The key is NOT stored

**When** Request body is invalid (missing key or value)
**Then** The response status is 400 Bad Request
**And** The response body describes validation errors

**And** Response time is < 5ms (NFR5)
**And** Memory limit enforcement prevents cache overflow (NFR15, GAP-3)

---

### Story 3.5: DELETE /api/keys/{key} Endpoint - Delete Key

As a **developer**,
I want **to delete a key via REST API**,
So that **the UI can perform DELETE operations**.

**Acceptance Criteria:**

**Given** CacheCore has keys stored (Epic 1 complete)
**When** I send DELETE request to /api/keys/mykey and key exists
**Then** The response status is 200 OK
**And** The key is removed from cache
**And** The response body is JSON: {"success": true, "key": "mykey"}

**When** I send DELETE request to /api/keys/nonexistent
**Then** The response status is 404 Not Found
**And** The response body is JSON: {"error": "Key not found"}

**And** Response time is < 5ms (NFR5)

---

### Story 3.6: GET /api/metrics Endpoint - Cache Metrics

As a **developer**,
I want **to retrieve cache metrics via REST API**,
So that **the UI can display real-time performance data**.

**Acceptance Criteria:**

**Given** CacheStats and MemoryInfo exist (Epic 2 complete)
**When** I send GET request to /api/metrics
**Then** The response status is 200 OK
**And** The response body is JSON with all metrics:
```json
{
  "memory": {"usedMB": 245, "maxMB": 500, "percentUsed": 49},
  "operations": {"opsPerSec": 850, "totalSets": 1000, "totalGets": 2000, "totalDeletes": 50},
  "performance": {"hitRate": 87.5, "hits": 1750, "misses": 250}
}
```
**And** All metrics reflect current cache state
**And** Response time is < 5ms (NFR5)

---

### Story 3.7: GET /api/logs Endpoint - Operation Logs

As a **developer**,
I want **to retrieve operation logs via REST API**,
So that **the UI can display real-time cache operations**.

**Acceptance Criteria:**

**Given** Operation logging exists (Story 2.1 complete)
**When** I create an in-memory log store (ring buffer, max 10,000 entries)
**Then** All logged operations are stored with: timestamp, operation, key, result, durationMs

**When** I send GET request to /api/logs
**Then** The response status is 200 OK
**And** The response body is JSON array of last 100 operations (most recent first):
```json
[
  {"timestamp": "2026-03-01T14:23:45Z", "operation": "SET", "key": "mykey", "result": "OK", "durationMs": 0.5},
  {"timestamp": "2026-03-01T14:23:46Z", "operation": "GET", "key": "mykey", "result": "HIT", "durationMs": 0.3}
]
```

**When** I send GET request to /api/logs?limit=50
**Then** Returns last 50 operations

**When** I send GET request to /api/logs?since=<timestamp>
**Then** Returns operations after the specified timestamp

**And** Response time is < 20ms for 1000 entries (NFR5)
**And** Ring buffer prevents memory overflow (max 10,000 entries, GAP-6)

---

## Epic 4: Angular Management UI Foundation

Developers can access the cache via a clean, minimal web interface with navigation and professional design.

### Story 4.1: Angular Project Setup with Tailwind & Material

As a **developer**,
I want **an Angular project with Tailwind CSS and Angular Material configured**,
So that **I have a foundation for building the UI with the approved design system**.

**Acceptance Criteria:**

**Given** I have Node.js and Angular CLI installed
**When** I run `ng new redis-clone-ui --routing --style=css`
**Then** A new Angular project is created
**And** I install Tailwind CSS: `npm install -D tailwindcss postcss autoprefixer`
**And** I install Angular Material: `ng add @angular/material`
**And** tailwind.config.js is configured with content paths
**And** Angular Material theme is configured (Indigo/Pink or custom)
**And** The app runs on http://localhost:4200
**And** A blank home page displays "redis-clone UI"

---

### Story 4.2: Sidebar Navigation Layout

As a **developer**,
I want **a sidebar navigation layout with sections for Operations, Data, Metrics, Logs**,
So that **users can navigate between different cache management views**.

**Acceptance Criteria:**

**Given** Angular project is set up (Story 4.1 complete)
**When** I create the main layout component
**Then** The layout has a fixed sidebar (280px width)
**And** The sidebar contains navigation items: Operations, Data, Metrics, Logs
**And** Each nav item routes to its respective component
**And** Active route is highlighted visually
**And** Main content area is calc(100% - 280px) width
**And** Layout is responsive (collapses sidebar on mobile)
**And** Tailwind utility classes are used for styling (UX-2)

---

### Story 4.3: HTTP Service for API Communication

As a **developer**,
I want **an Angular service that communicates with the REST API**,
So that **UI components can interact with the cache backend**.

**Acceptance Criteria:**

**Given** REST API is running (Epic 3 complete)
**When** I create CacheApiService
**Then** The service uses Angular HttpClient
**And** Base URL is configurable (environment.apiUrl = 'http://localhost:5000')
**And** Service has methods: getKeys(), getKey(key), setKey(data), deleteKey(key), getMetrics(), getLogs()
**And** All methods return Observables
**And** Error handling is implemented (HTTP errors mapped to user-friendly messages)
**And** Unit tests verify service methods with mocked HttpClient

---

### Story 4.4: Routing Configuration for All Sections

As a **developer**,
I want **routing configured for Operations, Data, Metrics, and Logs sections**,
So that **users can navigate between cache management views**.

**Acceptance Criteria:**

**Given** Sidebar navigation exists (Story 4.2 complete)
**When** I configure Angular routing
**Then** Route /operations loads OperationsComponent
**And** Route /data loads DataBrowserComponent
**And** Route /metrics loads MetricsDashboardComponent
**And** Route /logs loads LogsViewerComponent
**And** Default route / redirects to /operations
**And** Navigation between routes updates sidebar active state
**And** Browser back/forward buttons work correctly

---

## Epic 5: Quick Operation Console

Developers can perform cache operations (SET, GET, DELETE) through a visual form and see immediate results.

### Story 5.1: Operation Form with Key, Value, TTL Inputs

As a **developer**,
I want **a reactive form for entering cache operations**,
So that **users can input key, value, and TTL for SET/GET/DELETE**.

**Acceptance Criteria:**

**Given** Angular UI foundation exists (Epic 4 complete)
**When** I create the OperationsComponent
**Then** The form has inputs: Key (text), Value (text), TTL (number, optional)
**And** The form uses Angular Reactive Forms (FormGroup)
**And** Key field has validation: required, max 256 characters
**And** Value field has validation: max 10KB characters
**And** TTL field has validation: optional, positive integer
**And** Form inputs use Angular Material mat-form-field
**And** Tailwind CSS classes style the form layout (UX-4)

---

### Story 5.2: SET Operation Button with API Integration

As a **developer**,
I want **a SET button that calls the REST API to store a key**,
So that **users can cache data through the UI**.

**Acceptance Criteria:**

**Given** Operation form exists (Story 5.1 complete)
**When** User enters key="mykey", value="myvalue", ttl=60 and clicks SET
**Then** CacheApiService.setKey() is called with the form data
**And** If successful (201), a success message displays: "Key 'mykey' stored successfully"
**And** The form is cleared for next operation
**And** If memory limit exceeded (507), error message displays: "Memory limit exceeded"
**And** If validation fails (400), error messages display below form fields
**And** Loading spinner shows during API call
**And** User sees feedback within < 100ms (NFR6, UX-9)

---

### Story 5.3: GET Operation Button with Result Display

As a **developer**,
I want **a GET button that retrieves a key's value**,
So that **users can read cached data through the UI**.

**Acceptance Criteria:**

**Given** Operation form exists (Story 5.1 complete)
**When** User enters key="mykey" and clicks GET
**Then** CacheApiService.getKey("mykey") is called
**And** If successful (200), the value displays in a result area: "Value: myvalue"
**And** TTL information displays: "Expires in: 58 seconds"
**And** If key not found (404), message displays: "Key not found"
**And** If key expired (404), message displays: "Key expired on access" (UX-10)
**And** Loading spinner shows during API call
**And** User experiences the "aha!" moment (first operation feedback, UX-9)

---

### Story 5.4: DELETE Operation Button with Confirmation

As a **developer**,
I want **a DELETE button that removes a key from cache**,
So that **users can delete cached data through the UI**.

**Acceptance Criteria:**

**Given** Operation form exists (Story 5.1 complete)
**When** User enters key="mykey" and clicks DELETE
**Then** CacheApiService.deleteKey("mykey") is called
**And** If successful (200), success message displays: "Key 'mykey' deleted"
**And** If key not found (404), message displays: "Key not found"
**And** Loading spinner shows during API call
**And** Operation result displays immediately (< 100ms, NFR6)

---

## Epic 6: Real-Time Metrics Dashboard

Developers can monitor cache performance through live metrics visualization (memory, ops/sec, hit rate).

### Story 6.1: Memory Usage Gauge Component

As a **developer**,
I want **a visual gauge showing memory usage vs 500MB limit**,
So that **users can monitor memory consumption at a glance**.

**Acceptance Criteria:**

**Given** GET /api/metrics endpoint exists (Story 3.6 complete)
**When** I create the MetricsDashboardComponent
**Then** A memory gauge displays using Angular Material progress bar
**And** The gauge shows: "245 MB / 500 MB (49%)"
**And** Color coding: Green (< 80%), Orange (80-95%), Red (> 95%)
**And** Polling interval: Fetch /api/metrics every 1000ms (UX-8)
**And** Smooth number transitions animate changes (300ms, UX visual)
**And** The gauge updates in real-time as cache operations occur

---

### Story 6.2: Operations Per Second Counter

As a **developer**,
I want **a counter showing current operations per second**,
So that **users can monitor cache throughput**.

**Acceptance Criteria:**

**Given** GET /api/metrics endpoint exists (Story 3.6 complete)
**When** I add ops/sec display to MetricsDashboardComponent
**Then** The counter shows: "850 ops/sec"
**And** A sparkline trend indicator shows: ↗ (increasing), ↘ (decreasing), → (stable)
**And** Polling interval: Fetch /api/metrics every 1000ms (UX-8)
**And** Smooth number transitions animate changes
**And** Sparkline shows last 60 seconds of data (optional Phase 2 enhancement)

---

### Story 6.3: Hit Rate Percentage Display

As a **developer**,
I want **a hit rate percentage display with visual indicator**,
So that **users can understand cache effectiveness**.

**Acceptance Criteria:**

**Given** GET /api/metrics endpoint exists (Story 3.6 complete)
**When** I add hit rate display to MetricsDashboardComponent
**Then** The display shows: "87% hit rate"
**And** Color coding: Green (> 80%), Orange (60-80%), Red (< 60%)
**And** Additional info displays: "1750 hits, 250 misses"
**And** Polling interval: Fetch /api/metrics every 1000ms (UX-8)
**And** Smooth percentage transitions animate changes

---

### Story 6.4: Metrics Dashboard Layout & Styling

As a **developer**,
I want **a clean, organized metrics dashboard layout**,
So that **users can view all performance metrics at a glance**.

**Acceptance Criteria:**

**Given** All metric components exist (Stories 6.1-6.3 complete)
**When** I organize the MetricsDashboardComponent layout
**Then** Metrics are displayed in a 3-column grid (Material cards)
**And** Each metric card has: Title, Value, Visual indicator
**And** Cards use Tailwind spacing and Notion-inspired minimalism (UX-1, UX-5)
**And** Layout is responsive (stacks to 1-column on mobile)
**And** All metrics update simultaneously without UI flicker
**And** Users experience performance degradation visibility (UX-11)

---

## Epic 7: Operation Logs Viewer

Developers can observe all cache operations in real-time through an auto-scrolling log panel with filtering.

### Story 7.1: Operation Log Display Component

As a **developer**,
I want **a scrollable log panel displaying all cache operations**,
So that **users can observe every cache operation with full details**.

**Acceptance Criteria:**

**Given** GET /api/logs endpoint exists (Story 3.7 complete)
**When** I create the LogsViewerComponent
**Then** Logs display in reverse chronological order (latest first)
**And** Each log entry shows: Timestamp, Operation, Key, Result, Duration
**And** Entry format: "14:23:45 SET mykey → OK (0.5ms)"
**And** Expired keys show: "14:23:47 GET expiredkey → MISS (expired on access)" (UX-10)
**And** Polling interval: Fetch /api/logs?since=<lastTimestamp> every 500ms (UX-8)
**And** Auto-scroll to top when new entries arrive (smooth 200ms animation)
**And** Monospace font (JetBrains Mono) for log entries (UX design)

---

### Story 7.2: Log Filtering by Operation Type

As a **developer**,
I want **to filter logs by operation type (SET, GET, DELETE)**,
So that **users can focus on specific cache operations**.

**Acceptance Criteria:**

**Given** Operation log display exists (Story 7.1 complete)
**When** I add filter dropdown to LogsViewerComponent
**Then** Filter options include: All, SET, GET, DELETE
**And** When "SET" is selected, only SET operations display
**And** When "GET" is selected, only GET operations display
**And** When "DELETE" is selected, only DELETE operations display
**And** Filter applies to currently displayed logs (client-side filtering)
**And** New logs arriving via polling respect current filter

---

### Story 7.3: Log Search by Key Name

As a **developer**,
I want **to search logs by key name**,
So that **users can find operations for specific keys**.

**Acceptance Criteria:**

**Given** Operation log display exists (Story 7.1 complete)
**When** I add search input to LogsViewerComponent
**Then** Search input filters logs by key name (case-insensitive)
**And** As user types, logs update in real-time (debounce 300ms)
**And** Search works with filter (can search within SET operations only)
**And** Clear button resets search
**And** Empty search shows all logs (respecting filter)

---

### Story 7.4: Virtual Scrolling for Performance

As a **developer**,
I want **virtual scrolling for the log panel**,
So that **the UI remains performant with thousands of log entries**.

**Acceptance Criteria:**

**Given** Operation log display exists (Story 7.1 complete)
**When** I implement virtual scrolling using Angular CDK
**Then** Only visible log entries are rendered in DOM (~20-50 items)
**And** Scrolling through 10,000 entries is smooth (60fps)
**And** Memory usage remains stable regardless of log count
**And** Auto-scroll to top still works with virtual scrolling
**And** UI supports 10,000 log entries without performance degradation (GAP-6)

---

## Epic 8: Data Browser & TTL Management

Developers can browse all cached keys, view details, and manage TTL expiration times through a searchable interface.

### Story 8.1: Keys List Table Component

As a **developer**,
I want **a table displaying all cached keys with basic information**,
So that **users can browse all data in the cache**.

**Acceptance Criteria:**

**Given** GET /api/keys endpoint exists (Story 3.2 complete)
**When** I create the DataBrowserComponent
**Then** A Material table displays all keys with columns: Key, Value (truncated), TTL, Created
**And** Value truncated to 50 characters with "..." if longer
**And** TTL displays as "Expires in: 58s" or "Never" if no expiration
**And** Table supports sorting by Key, TTL, Created (default: Created desc)
**And** Polling interval: Fetch /api/keys every 2000ms to refresh list
**And** Empty state displays: "No keys in cache" when cache is empty

---

### Story 8.2: Search and Filter Keys

As a **developer**,
I want **to search and filter keys by name pattern**,
So that **users can find specific keys in large caches**.

**Acceptance Criteria:**

**Given** Keys list table exists (Story 8.1 complete)
**When** I add search input above the table
**Then** Search filters keys by name (case-insensitive, client-side)
**And** As user types, table updates in real-time (debounce 300ms)
**And** Clear button resets search
**And** Search result count displays: "Showing 5 of 100 keys"

---

### Story 8.3: TTL Countdown Display

As a **developer**,
I want **TTL displayed as a countdown timer**,
So that **users can see remaining time before expiration**.

**Acceptance Criteria:**

**Given** Keys list table displays TTL (Story 8.1 complete)
**When** A key has TTL, display countdown: "Expires in: 58s"
**Then** The countdown updates every second using setInterval
**And** Color coding: Green (> 60s), Orange (10-60s), Red (< 10s)
**And** When countdown reaches 0, row is marked "Expired" (but not removed until GET)
**And** Countdown stops updating when row leaves viewport (performance optimization)
**And** Users observe lazy deletion concept visually (UX-12)

---

### Story 8.4: Key Detail View with Actions

As a **developer**,
I want **to click a key row to view full details and perform actions**,
So that **users can see complete key information and delete keys**.

**Acceptance Criteria:**

**Given** Keys list table exists (Story 8.1 complete)
**When** User clicks a key row
**Then** A detail panel/modal opens showing full key information:
  - Key name
  - Full value (untruncated)
  - TTL remaining (with countdown)
  - Created timestamp
  - Last accessed (if tracked)
**And** Actions available: Delete key, Copy value, Close
**And** Delete button calls DELETE /api/keys/{key}
**And** After delete, detail panel closes and table refreshes
**And** Confirmation dialog appears before delete: "Delete key 'mykey'? This cannot be undone."

---

### Story 8.5: Pagination for Large Key Sets

As a **developer**,
I want **pagination for the keys table**,
So that **the UI remains performant with thousands of keys**.

**Acceptance Criteria:**

**Given** Keys list table exists (Story 8.1 complete)
**When** Cache has > 100 keys
**Then** Table displays 100 keys per page (configurable: 50, 100, 250)
**And** Material paginator displays below table
**And** Pagination controls: Previous, Next, Page numbers
**And** Page size selector: 50, 100, 250 keys per page
**And** Search and filter respect pagination (show matching results paginated)
**And** UI supports 1000+ keys with smooth performance (NFR11, GAP-6)

---

## Epic 9: RESP Protocol Support (Phase 2)

Developers can connect to redis-clone using standard Redis clients via RESP protocol.

### Story 9.1: RESP Protocol Parser

As a **developer**,
I want **a RESP protocol parser for Redis commands**,
So that **redis-clone can understand Redis protocol messages**.

**Acceptance Criteria:**

**Given** Core cache exists (Epic 1 complete)
**When** I create RespParser class
**Then** Parser supports RESP data types: Simple Strings (+), Errors (-), Integers (:), Bulk Strings ($), Arrays (*)
**And** Parser can parse commands: PING, SET, GET, DEL, KEYS, MGET
**And** Unit tests verify parsing of valid RESP messages
**And** Unit tests verify error handling for malformed messages

---

### Story 9.2: TCP Socket Server for RESP

As a **developer**,
I want **a TCP socket server listening for RESP connections**,
So that **Redis clients can connect to redis-clone**.

**Acceptance Criteria:**

**Given** RESP parser exists (Story 9.1 complete)
**When** I create TcpListener on port 6379
**Then** Server accepts client connections
**And** Each connection runs on separate thread/task
**And** Server reads RESP-formatted commands from socket
**And** Server writes RESP-formatted responses to socket
**And** Server handles client disconnections gracefully
**And** Integration tests verify redis-cli can connect and execute PING

---

### Story 9.3: RESP Command Handlers

As a **developer**,
I want **RESP command handlers for GET, SET, DEL**,
So that **Redis clients can perform cache operations via protocol**.

**Acceptance Criteria:**

**Given** TCP server exists (Story 9.2 complete)
**When** Client sends "PING"
**Then** Server responds with "+PONG\r\n"

**When** Client sends "SET mykey myvalue"
**Then** CacheCore.Set is called
**And** Server responds with "+OK\r\n"

**When** Client sends "GET mykey"
**Then** CacheCore.Get is called
**And** Server responds with "$7\r\nmyvalue\r\n" (bulk string)

**When** Client sends "GET nonexistent"
**Then** Server responds with "$-1\r\n" (nil)

**When** Client sends "DEL mykey"
**Then** CacheCore.Delete is called
**And** Server responds with ":1\r\n" (integer 1)

**And** Integration tests verify redis-cli commands work correctly

---

