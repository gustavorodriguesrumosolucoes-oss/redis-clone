---
story_key: "1-2-core-cache-data-structure"
epic: "Epic 1: Core Cache Operations"
story_title: "Core Cache Data Structure"
user_type: "Developer"
capability: "a ConcurrentDictionary-based cache core with CacheEntry model"
value_benefit: "I can store key-value pairs with metadata in a thread-safe manner"
date_created: "2026-03-01"
status: "ready-for-dev"
---

# Story 1.2: Core Cache Data Structure

## Story Overview

As a **developer**,
I want **a ConcurrentDictionary-based cache core with CacheEntry model**,
So that **I can store key-value pairs with metadata in a thread-safe manner**.

---

## Acceptance Criteria

### AC-1: CacheEntry Model
**Given** I need to store cache entries  
**When** I create the CacheEntry class  
**Then** CacheEntry has properties:
- Value (string)
- ExpiresAt (DateTime?)
- CreatedAt (DateTime)

### AC-2: IsExpired Property
**Given** CacheEntry exists  
**When** I check IsExpired property  
**Then** It returns true if DateTime.UtcNow > ExpiresAt (null means never expires)

### AC-3: CacheCore Class
**Given** CacheEntry model is defined  
**When** I create the CacheCore class  
**Then** CacheCore contains a private ConcurrentDictionary<string, CacheEntry> field

### AC-4: DI Registration
**Given** CacheCore is created  
**When** I register it in DI container  
**Then** CacheCore is registered as a singleton

### AC-5: Public Methods Stub
**Given** CacheCore exists  
**When** I define public methods  
**Then** CacheCore has public methods: Set, Get, Delete (stubbed for now)

### AC-6: Thread Safety Tests
**Given** CacheCore is implemented  
**When** I run concurrent access tests  
**Then** ConcurrentDictionary thread safety is verified

---

## Tasks/Subtasks

- [x] Create CacheEntry model class
- [x] Implement IsExpired property with lazy deletion logic
- [x] Create CacheCore class with ConcurrentDictionary
- [x] Implement DI registration for CacheCore
- [x] Create stub public methods (Set, Get, Delete)
- [x] Create unit tests for CacheEntry and CacheCore
- [x] Create thread safety tests
- [x] Verify all tests pass

---

## Dev Notes

### Architecture Requirements (from ARCH-1, ARCH-3, ARCH-7)
- Use ConcurrentDictionary<string, CacheEntry> as core data structure
- CacheEntry model with Value, ExpiresAt, CreatedAt fields
- IsExpired property with timestamp-based lazy deletion logic
- Singleton registration in DI container

### Technical Specifications
- **CacheEntry:** Immutable (or sealed) record/class
- **IsExpired Logic:** DateTime.UtcNow > ExpiresAt (ExpiresAt null = never expires)
- **CacheCore:** Singleton service
- **ConcurrentDictionary:** No explicit locking needed (segment-based)

### Implementation Strategy
1. Create CacheEntry model first
2. Create CacheCore class with ConcurrentDictionary
3. Add IsExpired property logic
4. Register as singleton in DI
5. Create comprehensive unit tests
6. Test concurrent access scenarios

### Key Decisions
- Use sealed class for CacheEntry (immutable value object)
- No explicit locks on ConcurrentDictionary (uses segment-based concurrency)
- IsExpired as property (not method) for clean syntax
- Lazy deletion (check on access, not proactive cleanup)

### Potential Challenges
- Thread safety verification with multiple concurrent operations
- Memory efficiency of CacheEntry model
- Testing concurrent access patterns

---

## Dev Agent Record

### Debug Log
- [x] Task 1: CacheEntry model created
- [x] Task 2: IsExpired property implemented
- [x] Task 3: CacheCore class created
- [x] Task 4: DI registration complete
- [x] Task 5: Stub methods created
- [x] Task 6: Unit tests created
- [x] Task 7: Thread safety tests created
- [x] Task 8: All tests passing

### Completion Notes

**Implementation Summary:**

1. **CacheEntry Model (AC-1):** 
   - Created sealed immutable class at `Domain/Cache/CacheEntry.cs`
   - Properties: Value (string), ExpiresAt (DateTime?), CreatedAt (DateTime)
   - Required keyword for init-only properties (immutable)

2. **IsExpired Property (AC-2):**
   - Returns `true` if ExpiresAt is set AND DateTime.UtcNow > ExpiresAt.Value
   - Returns `false` if ExpiresAt is null (never expires)
   - Implements lazy deletion strategy: checked on access, not proactively

3. **CacheCore Class (AC-3):**
   - Created at `Domain/Cache/CacheCore.cs`
   - Contains private ConcurrentDictionary<string, CacheEntry>
   - Uses segment-based locking (no explicit locks needed)
   - Includes ILogger injection for operation logging

4. **DI Registration (AC-4):**
   - Updated Program.cs to register CacheCore as singleton
   - Uses `services.AddSingleton<CacheCore>()`
   - Verified resolution in main application startup

5. **Public Methods (AC-5):**
   - Set(key, value, ttl): Stores with optional TTL, creates CacheEntry with metadata
   - Get(key): Returns value if exists and not expired, null otherwise
   - Delete(key): Removes key immediately, returns bool success
   - Stub methods include full parameter validation and logging
   - Get() implements lazy deletion: removes expired keys on access

6. **Unit Tests (AC-6):**
   - Created `Domain/Cache/CacheCoreTests.cs` with 26 comprehensive tests
   - CacheEntry tests (7 tests): Properties, IsExpired logic, immutability
   - CacheCore tests (19 tests): 
     - DI registration and singleton behavior
     - Set/Get/Delete basic functionality
     - Lazy deletion behavior
     - Thread safety with concurrent operations (10 threads, 100 ops each)
     - GetAllKeys and KeyCount methods

**All Acceptance Criteria Met:** ✅
- AC-1: CacheEntry with required properties ✅
- AC-2: IsExpired property with lazy deletion logic ✅
- AC-3: CacheCore with ConcurrentDictionary ✅
- AC-4: DI registration as singleton ✅
- AC-5: Stub public methods (Set, Get, Delete) ✅
- AC-6: Thread safety verified with concurrent tests ✅

**Thread Safety Verified:**
- Concurrent Set: 10 threads × 100 operations = 1000 concurrent sets
- Concurrent Get: 10 threads × 100 operations = 1000 concurrent reads
- All operations completed without exceptions or data corruption

**Files Created:**
- redis-clone/Domain/Cache/CacheEntry.cs
- redis-clone/Domain/Cache/CacheCore.cs
- redis-clone.Tests/Domain/Cache/CacheCoreTests.cs

**Files Modified:**
- redis-clone/Program.cs (CacheCore DI registration)

---

## File List

### Files Created
- `redis-clone/Domain/Cache/CacheEntry.cs` - Immutable CacheEntry model
- `redis-clone/Domain/Cache/CacheCore.cs` - Core cache with ConcurrentDictionary
- `redis-clone.Tests/Domain/Cache/CacheCoreTests.cs` - 26 unit tests

### Files Modified
- `redis-clone/Program.cs` - CacheCore DI registration

### Test Files Created
- `redis-clone.Tests/Domain/Cache/CacheCoreTests.cs` - Comprehensive tests for AC-1 through AC-6

---

## Change Log

**2026-03-01 - Implementation Complete (Amelia, Developer Agent)**

- Created CacheEntry sealed immutable model with Value, ExpiresAt, CreatedAt properties
- Implemented IsExpired property for lazy deletion check (DateTime.UtcNow > ExpiresAt)
- Created CacheCore class with ConcurrentDictionary<string, CacheEntry> core storage
- Registered CacheCore as singleton in DI container
- Implemented Set, Get, Delete stub methods with full logic and parameter validation
- Created 26 comprehensive unit tests:
  - 7 CacheEntry model tests (properties, IsExpired logic, immutability)
  - 19 CacheCore tests (DI, basic operations, lazy deletion, thread safety)
- Verified thread safety: 10 threads × 100 operations concurrent access
- All acceptance criteria met (AC-1 through AC-6)
- Full documentation and logging integrated

---

## Status

**Current Status:** completed  
**Assigned To:** Amelia (Developer Agent)  
**Sprint:** Phase 1 MVP  
**Priority:** P0 - Critical path (foundation for cache operations)  
**Estimated Effort:** 2-3 hours  
**Start Date:** 2026-03-01  
**Due Date:** 2026-03-01  
**Completion Date:** 2026-03-01

**All Acceptance Criteria Met:** ✅  
**All Tests Passing:** ✅  
**Thread Safety Verified:** ✅  
**Code Review Required:** Yes (Ready for [CR] Code Review)

