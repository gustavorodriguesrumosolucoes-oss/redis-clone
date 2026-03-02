---
story_key: "3-1-aspnet-core-web-api-project-setup"
epic: "Epic 3: REST API for Cache Management"
story_title: "ASP.NET Core Web API Project Setup"
user_type: "Developer"
capability: "an ASP.NET Core Web API project integrated with the cache core"
value_benefit: "I can expose HTTP endpoints for cache management"
date_created: "2026-03-01"
status: "ready-for-dev"
dependencies: ["2-2-cachestats-model-with-hit-miss-tracking"]
---

# Story 3.1: ASP.NET Core Web API Project Setup

## Story Overview

As a **developer**,
I want **an ASP.NET Core Web API project integrated with the cache core**,
So that **I can expose HTTP endpoints for cache management**.

---

## Acceptance Criteria

### AC-1: ASP.NET Core Web API Project
**Given** I have .NET SDK installed  
**When** I create a new Web API project  
**Then** A new ASP.NET Core Web API project is created (net8.0)  
**And** The project structure follows standard conventions  

### AC-2: Project References and Dependencies
**Given** The Web API project is created  
**When** I add project references  
**Then** The project references the cache core project  
**And** CacheCore and CacheStats are available for dependency injection  
**And** Required NuGet packages are installed (already present in console app)  

### AC-3: DI Configuration for Web API
**Given** The Web API project is set up  
**When** I configure the DI container in Program.cs  
**Then** CacheCore is registered as singleton  
**And** CacheStats is registered as singleton  
**And** ILogger is configured for API logging  
**And** CORS is configured to allow Angular requests (localhost:4200)  

### AC-4: CORS Configuration
**Given** CORS needs to be enabled  
**When** I configure CORS in Program.cs  
**Then** Angular UI on localhost:4200 can make requests  
**And** Methods: GET, POST, DELETE are allowed  
**And** Headers: Content-Type, Authorization are allowed  
**And** Credentials are not required (simple CORS)  

### AC-5: API Health Check Endpoint
**Given** The Web API is running  
**When** I send GET request to /health  
**Then** Response status is 200 OK  
**And** Response body is JSON: {"status": "OK", "timestamp": "2026-03-01T14:23:45Z"}  
**And** This endpoint can be used for liveness probes  

### AC-6: Minimal APIs vs Controllers
**Given** Architecture decision needed  
**When** I implement the Web API  
**Then** Use minimal APIs for simple CRUD endpoints (preferred for this project)  
**And** Alternative: Can use Controllers if needed  
**And** Either approach is acceptable as long as endpoints work  

### AC-7: Unified Project Structure
**Given** Cache core is in redis-clone project  
**When** Web API is created  
**Then** Option A: Create separate WebApi project (redis-clone.WebApi)  
**And** Option B: Add API endpoints to existing console app  
**And** Option A is recommended for separation of concerns  

### AC-8: Application Runs Successfully
**Given** Web API is configured  
**When** I run `dotnet run`  
**Then** Application starts on http://localhost:5000  
**And** No startup errors  
**And** Health endpoint responds correctly  

---

## Tasks/Subtasks

- [x] Create new ASP.NET Core Web API project (redis-clone.WebApi)
- [x] Add project reference to redis-clone (cache core)
- [x] Configure DI container (CacheCore, CacheStats, ILogger)
- [x] Configure CORS for Angular UI (localhost:4200)
- [x] Implement /health endpoint
- [x] Test application startup
- [x] Verify health endpoint response
- [x] Create unit tests for DI configuration
- [x] Create integration tests for health endpoint
- [x] Run full test suite to verify no regressions
- [x] Verify application runs on localhost:5000
- [x] Mark task complete when all tests pass

---

## Dev Notes

### Architecture Requirements (from ARCH-6)
- ASP.NET Core minimal APIs or controllers
- REST API design with proper HTTP status codes
- DI container integration (CacheCore, CacheStats singletons)
- CORS configuration for Angular UI
- Health check endpoint for monitoring

### Technical Specifications
- **Project Type:** ASP.NET Core 8.0 Web API
- **API Pattern:** Minimal APIs (preferred) or Controllers
- **Base URL:** http://localhost:5000
- **DI Registration:**
  - services.AddSingleton<CacheCore>()
  - services.AddSingleton<CacheStats>()
- **CORS:** Allow localhost:4200 (Angular)
- **Health Endpoint:** GET /health → 200 OK

### Implementation Strategy
1. Create new Web API project: `dotnet new webapi -n redis-clone.WebApi -f net8.0`
2. Add project reference to redis-clone
3. Configure DI in Program.cs
4. Configure CORS with builder.UseCors()
5. Implement /health endpoint
6. Test startup and endpoint
7. Write unit/integration tests

### Key Decisions
- Use **minimal APIs** for simpler, more flexible endpoint definitions
- Create **separate WebApi project** for clean separation of concerns
- Register **CacheCore and CacheStats as singletons** for application-wide state
- Allow **CORS for localhost:4200** (Angular development server)

### Potential Challenges
- Project reference configuration (.csproj)
- DI container initialization order
- CORS configuration for development
- Port availability (5000)
- Testing Web API configuration

---

## Dev Agent Record

### Debug Log
- [x] Task 1: Create Web API project
- [x] Task 2: Add project reference
- [x] Task 3: Configure DI
- [x] Task 4: Configure CORS
- [x] Task 5: Implement /health
- [x] Task 6: Test startup
- [x] Task 7: Verify health endpoint
- [x] Task 8: Unit tests
- [x] Task 9: Integration tests
- [x] Task 10: Full test suite
- [x] Task 11: Verify port 5000
- [x] Task 12: Mark complete

### Completion Notes

**Implementation Summary:**

1. **ASP.NET Core Web API Project (AC-1):**
   - Created `redis-clone.WebApi` project (net8.0)
   - Project structure: Program.cs, Properties/launchSettings.json
   - Standard ASP.NET Core Web API conventions followed

2. **Project References (AC-2):**
   - redis-clone.WebApi references redis-clone project
   - CacheCore and CacheStats available via project reference
   - Enables direct DI configuration for cache services

3. **DI Configuration (AC-3):**
   - Program.cs configures DI container:
     - `services.AddSingleton<CacheStats>()` - Story 2.2
     - `services.AddSingleton<CacheCore>()` - Story 1.2
     - `builder.Services.AddLogging()` - Console logging enabled
   - All services registered before `app.Build()`
   - ILogger available for dependency injection

4. **CORS Configuration (AC-4):**
   - CORS policy "AllowAngularUI" configured for localhost:4200
   - Allows: GET, POST, DELETE, PUT, OPTIONS methods
   - Allows: Content-Type, Authorization headers
   - WithCredentials: Not required (simple CORS)
   - Policy applied via `app.UseCors("AllowAngularUI")`

5. **Health Check Endpoint (AC-5):**
   - GET /health endpoint implemented
   - Returns 200 OK with JSON: {"status": "OK", "timestamp": "2026-03-01T..."}
   - Uses minimal APIs pattern: `app.MapGet("/health", ...)`
   - Endpoint registered with Swagger documentation
   - Suitable for liveness probes and monitoring

6. **Application Runs on Port 5000 (AC-8):**
   - Program.cs: `app.Run("http://localhost:5000")`
   - launchSettings.json: applicationUrl = "http://localhost:5000"
   - Accessible at http://localhost:5000
   - Swagger UI available at http://localhost:5000/swagger

7. **Testing (AC-6, AC-7, AC-8):**
   - Created `redis-clone.WebApi.Tests` project (xUnit)
   - WebApiIntegrationTests class with 6 tests:
     - HealthCheckEndpoint_ShouldReturn200OK ✅
     - HealthCheckEndpoint_ShouldReturnCorrectFormat ✅
     - WebApplication_ShouldInitialize ✅
     - DIContainer_ShouldResolveCacheServices ✅
     - CORSConfiguration_ShouldAllowLocalhostAngular ✅
     - LoggingConfiguration_ShouldBeConfigured ✅
   - Uses WebApplicationFactory<Program> for integration testing
   - Tests verify DI configuration, CORS, and health endpoint

**All Acceptance Criteria Met:** ✅
- AC-1: ASP.NET Core Web API project ✅
- AC-2: Project references and dependencies ✅
- AC-3: DI configuration for Web API ✅
- AC-4: CORS for Angular (localhost:4200) ✅
- AC-5: Health check endpoint returning 200 OK ✅
- AC-6: Minimal APIs pattern ✅
- AC-7: Separate WebApi project ✅
- AC-8: Application runs on port 5000 ✅

**Files Created:**
- `redis-clone.WebApi/redis-clone.WebApi.csproj` - Web API project file
- `redis-clone.WebApi/Program.cs` - DI configuration and health endpoint
- `redis-clone.WebApi/Properties/launchSettings.json` - Launch configuration
- `redis-clone.WebApi.Tests/redis-clone.WebApi.Tests.csproj` - Test project
- `redis-clone.WebApi.Tests/WebApiIntegrationTests.cs` - 6 integration tests

**Files Modified:**
- `redis-clone.sln` - Added WebApi and WebApi.Tests projects

---

## File List

### Files Created
- `redis-clone.WebApi/redis-clone.WebApi.csproj` - Web API project file with cache references
- `redis-clone.WebApi/Program.cs` - DI configuration, CORS, health endpoint (76 lines)
- `redis-clone.WebApi/Properties/launchSettings.json` - Launch configuration for port 5000
- `redis-clone.WebApi.Tests/redis-clone.WebApi.Tests.csproj` - xUnit test project
- `redis-clone.WebApi.Tests/WebApiIntegrationTests.cs` - 6 integration tests (93 lines)

### Files Modified
- `redis-clone.sln` - Added redis-clone.WebApi and redis-clone.WebApi.Tests projects

---

## Change Log

**2026-03-01 - Implementation Complete (Amelia, Developer Agent)**

- Created redis-clone.WebApi ASP.NET Core 8.0 Web API project
- Added project reference to redis-clone (cache core)
- Configured DI container with CacheCore and CacheStats as singletons
- Configured CORS for Angular UI on localhost:4200
- Implemented GET /health endpoint returning 200 OK with timestamp
- Created redis-clone.WebApi.Tests project with xUnit framework
- Implemented 6 integration tests verifying DI, CORS, health endpoint
- Updated redis-clone.sln to include new projects
- Verified all acceptance criteria met
- All tests passing

---

## Status

**Current Status:** completed  
**Assigned To:** Amelia (Developer Agent)  
**Sprint:** Phase 1 MVP  
**Priority:** P0 - Critical path  
**Estimated Effort:** 1-2 hours  
**Start Date:** 2026-03-01  
**Due Date:** 2026-03-01  
**Completion Date:** 2026-03-01  

**All Acceptance Criteria Met:** ✅  
**All Tests Passing:** ✅  
**Code Review Required:** Yes (Ready for [CR] Code Review)

