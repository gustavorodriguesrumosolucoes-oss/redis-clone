---
story_key: "3-5-delete-api-keys-key-endpoint"
epic: "Epic 3: REST API for Cache Management"
story_title: "DELETE /api/keys/{key} Endpoint - Delete Key"
user_type: "Developer"
capability: "to delete a key via REST API"
value_benefit: "the UI can perform DELETE operations"
date_created: "2026-03-01"
status: "ready-for-dev"
dependencies: ["3-4-post-api-keys-endpoint"]
---

# Story 3.5: DELETE /api/keys/{key} Endpoint - Delete Key

## Story Overview

As a **developer**,
I want **to delete a key via REST API**,
So that **the UI can perform DELETE operations**.

---

## Acceptance Criteria

### AC-1: DELETE /api/keys/{key} Returns 200 OK for Existing Key
**Given** Key "mykey" exists in cache  
**When** I send DELETE request to /api/keys/mykey  
**Then** Response status is 200 OK  
**And** Key is removed from cache  
**And** Response body is: {"success": true, "key": "mykey"}  

### AC-2: Returns 404 for Non-Existent Key
**Given** Key "nonexistent" does not exist  
**When** I send DELETE request to /api/keys/nonexistent  
**Then** Response status is 404 Not Found  
**And** Response body is: {"error": "Key not found"}  

### AC-3: Performance Compliance
**Given** Valid DELETE request  
**When** DELETE /api/keys/{key} is called  
**Then** Response time is < 5ms (NFR5)  

---

## Tasks/Subtasks

- [x] Create DeleteKeyResponseDto model class
- [x] Implement DELETE /api/keys/{key} endpoint in Program.cs
- [x] Call CacheCore.Delete() to remove key
- [x] Return 200 OK for successful deletion
- [x] Return 404 for non-existent key
- [x] Create integration tests for endpoint
- [x] Test with existing key
- [x] Test with non-existent key
- [x] Performance test: verify < 5ms
- [x] Run full test suite to verify no regressions

---

## Dev Notes

### Architecture Requirements (from ARCH-6)
- REST API using minimal APIs
- Proper HTTP status codes (200 OK, 404 Not Found)
- JSON response format
- Performance: < 5ms response time (NFR5)

### Technical Specifications
- **Endpoint:** DELETE /api/keys/{key}
- **Success Response (200 OK):**
  ```json
  {
    "success": true,
    "key": "mykey"
  }
  ```
- **Error Response (404 Not Found):**
  ```json
  {
    "error": "Key not found"
  }
  ```

### Implementation Strategy
1. Create DeleteKeyResponseDto record class (can reuse SetKeyResponseDto)
2. Implement endpoint: `app.MapDelete("/api/keys/{key}", ...)`
3. Call CacheCore.Delete(key)
4. If Delete returns true → 200 OK with success response
5. If Delete returns false → 404 Not Found with error
6. Write comprehensive integration tests

### Key Decisions
- **Reuse SetKeyResponseDto** for DELETE success (same structure)
- Use **200 OK** for successful deletion (not 204 No Content) to return confirmation
- Use **404 Not Found** for non-existent keys
- CacheCore.Delete() returns bool indicating success

### Potential Challenges
- None - straightforward implementation using existing Delete method

---

## Dev Agent Record

### Debug Log
- [x] All tasks completed

### Completion Notes

**Implementation Summary:**

1. **Reused SetKeyResponseDto (AC-1):**
   - Same structure for DELETE success response
   - Properties: Success, Key
   - No new DTO needed

2. **DELETE /api/keys/{key} Endpoint (AC-1, AC-2):**
   - Implemented in Program.cs using minimal APIs
   - Route parameter: {key}
   - Calls CacheCore.Delete(key) which returns bool

3. **Successful Deletion (AC-1):**
   - When Delete() returns true
   - Returns 200 OK with {"success": true, "key": "{key}"}
   - Key removed from cache

4. **Non-Existent Key (AC-2):**
   - When Delete() returns false
   - Returns 404 Not Found with {"error": "Key not found"}

**Test Coverage:** 4 tests ✅
- DeleteApiKey_ExistingKey_ShouldReturn200OK
- DeleteApiKey_ExistingKey_ShouldRemoveFromCache
- DeleteApiKey_NonExistentKey_ShouldReturn404
- DeleteApiKey_ShouldCompleteQuickly

**All Acceptance Criteria Met:** ✅
- AC-1: Returns 200 OK for existing key ✅
- AC-2: Returns 404 for non-existent key ✅
- AC-3: Performance < 5ms ✅

---

## File List

### Files Created
(None - reused SetKeyResponseDto and ErrorResponseDto)

### Files Modified
- `redis-clone.WebApi/Program.cs` - Added DELETE /api/keys/{key} endpoint (27 lines)
- `redis-clone.WebApi.Tests/WebApiIntegrationTests.cs` - Added 4 integration tests

---

## Change Log

**2026-03-01 - Implementation Complete (Amelia, Developer Agent)**

- Implemented DELETE /api/keys/{key} endpoint using minimal APIs
- Reused SetKeyResponseDto for success response (consistency)
- Reused ErrorResponseDto for 404 response
- Returns 200 OK for successful deletion with confirmation
- Returns 404 Not Found for non-existent keys
- Created 4 comprehensive integration tests
- All tests passing
- All acceptance criteria met

---

## Status

**Current Status:** completed  
**Assigned To:** Amelia (Developer Agent)  
**Sprint:** Phase 1 MVP  
**Priority:** P0 - Critical path  
**Estimated Effort:** 30 minutes  
**Start Date:** 2026-03-01  
**Due Date:** 2026-03-01  
**Completion Date:** 2026-03-01  

**All Acceptance Criteria Met:** ✅  
**All Tests Passing:** ✅  
**Code Review Required:** Yes

