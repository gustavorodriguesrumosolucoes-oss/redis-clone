3---
stepsCompleted: [1, 2, 3]
inputDocuments: []
date: 2026-03-01
author: Gustavo.rodrigues
---

# Product Brief: redis-clone

## Executive Summary

**redis-clone** is a distributed, in-memory caching system built on .NET to understand memory caching mechanics. It features a Core UI for data management, focusing on simplicity and performance with essential caching features: string data structures, TTL-based expiration, and comprehensive operation logging.

---

## Vision & Purpose

- **Project Type:** Learning/Educational study project
- **Goal:** Deep understanding of memory caching internals
- **Deliverables:** Functional distributed cache with Angular management UI
- **Stack:** .NET backend (C#), Angular frontend
- **Approach:** Built from scratch with focused feature set

---

## Core Features

### Data Structures
- **Primary Focus:** String data structures (key-value pairs)
- **Rationale:** Start simple, master the fundamentals of caching mechanics

### Expiration Strategy (TTL)
- **Implementation:** Lazy deletion
- **Behavior:** Keys expire on access, no proactive cleanup overhead
- **Learning Value:** Understands lazy vs. eager tradeoffs in cache design

### Logging
- **Framework:** ILogger (.NET standard logging)
- **Scope:** Operation logging (GET, SET, DELETE, etc.)
- **Consumers:** Debugging, monitoring, audit trail

---

## User Interface (Angular)

### Capabilities
The Angular UI provides complete data management:
- **Data Browser:** View all stored keys and their values
- **Operations Console:** Create, read, update, delete operations
- **TTL Management:** View and modify expiration times
- **Monitoring Dashboard:** Memory usage, hit rates, performance metrics
- **Logs Viewer:** Real-time operation logs

### Purpose
Visual interface transforms this from a black-box learning project into an observable, manageable system

---

## Performance & Scale

- **Throughput Target:** 1,000 operations per second
- **Memory Constraint:** 500 MB maximum
- **Implication:** Efficient data structures, careful memory management

---

## Architecture & Design Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| **Deployment** | Distributed | Multi-instance capability for learning |
| **Persistence** | None | Pure in-memory, focus on caching logic |
| **Protocol** | RESP | Redis Serialization Protocol for potential compatibility |
| **Concurrency** | Multi-threaded | Handle concurrent client requests effectively |

---

## Learning Objectives

Through this project, you will understand:
1. How memory caching systems store and retrieve data efficiently
2. TTL and expiration strategies (lazy deletion tradeoffs)
3. Distributed cache synchronization patterns
4. RESP protocol implementation
5. Thread-safe in-memory data structures
6. Operation logging for cache diagnostics

---

## Core Vision

### Problem Statement

**The Black Box Problem:** Redis and memory caching systems are powerful but fundamentally opaque. When you use Redis in production, you're interacting with abstractions—caching, expiration, memory management, distributed synchronization—all happening invisibly. This creates a critical gap: you can use Redis effectively, but you may not truly *understand* how it works internally.

**Impact:** Without understanding caching internals:
- You make suboptimal design decisions in your applications
- You struggle to debug performance issues
- You can't confidently optimize cache strategies
- You miss learning opportunities that would make you a better systems engineer

### Problem Impact

This gap affects intermediate developers who want to level up their systems thinking but lack a hands-on way to explore caching mechanics without diving into Redis source code (C) or spending months on competitive analysis.

### Why Existing Solutions Fall Short

**Traditional Learning Paths:**
- **Redis Documentation:** Excellent, but passive—you read about concepts without building
- **Redis Source Code:** Authoritative, but overwhelming for learners (hundreds of thousands of lines in C)
- **Tutorial Projects:** Exist, but often focus on *using* Redis rather than understanding its internals
- **Existing Redis Clones:** Written in various languages, not always designed with educational clarity or visual feedback

**The Gap:** No project combines *hands-on implementation* with *visual observability* to make memory caching mechanics tangible and learnable.

### Proposed Solution

**redis-clone** is a purposefully-built educational caching system that makes internals visible:

1. **Clean Implementation from Scratch** — Build a distributed in-memory cache in .NET, making every architectural decision explicit
2. **String-First Simplicity** — Focus on the fundamentals (strings, TTL, lazy deletion) without feature bloat
3. **Visual Observability** — Angular UI that shows in real-time:
   - How data is stored and accessed
   - How expiration works
   - Operation logs and memory metrics
   - Cache behavior under load

4. **Production-Grade Fundamentals** — RESP protocol, multi-threading, distributed architecture, 1K ops/sec performance—realistic enough to understand production constraints

### Key Differentiators

| Aspect | redis-clone | Why It Matters |
|--------|-------------|---|
| **Design Purpose** | Built explicitly for learning | Every decision prioritizes clarity and understanding |
| **Visual Feedback** | Angular UI shows cache internals in real-time | Transforms abstract concepts into observable reality |
| **Clean Architecture** | Implementation from zero in .NET | Code is readable, commented, and approachable—not production legacy code |
| **Focused Scope** | Strings + TTL + Logging | Avoids feature bloat, maintains learning clarity |
| **Observability** | Operation logs, memory metrics, hit rates | You see *exactly* what's happening inside the cache |

### Learning Outcomes

After building and using redis-clone, you will understand:

1. **Memory Storage Mechanics** — How key-value pairs are stored, retrieved, and managed in memory
2. **Expiration Strategies** — The tradeoffs between lazy deletion (simple) vs. eager cleanup (proactive)
3. **Distributed Cache Patterns** — How multiple cache instances coordinate and synchronize
4. **Protocol Implementation** — Building a RESP-compatible cache protocol from scratch
5. **Concurrency & Thread Safety** — Protecting shared state in a multi-threaded caching system
6. **Performance Under Constraints** — Achieving 1K ops/sec within 500 MB memory limits
7. **Observability** — How to instrument and understand cache behavior in real-time

This knowledge will make you vastly more effective at designing cache strategies, debugging cache issues, and using Redis (and similar systems) with confidence in production environments.

---

## Target Users

### Primary Users

#### The Mid-Level .NET Backend Developer

**Profile:**
- **Name & Context:** Mid-career .NET developers (2-5 years experience) who work with C# and .NET frameworks regularly
- **Current Role:** Backend engineers building web services, APIs, or enterprise applications
- **Technical Background:** Comfortable with OOP, async/await, databases; familiar with .NET ecosystem

**Problem Experience:**
- Uses Redis in production (caching, sessions, queues) but treats it as a black box
- Makes caching decisions based on patterns they've seen, not deep understanding
- Struggles to optimize cache hit rates or debug performance issues
- Can't confidently explain *why* certain cache strategies work or fail
- Hits edge cases they don't understand (TTL behavior, distributed cache synchronization, memory limits)

**Motivation & Goals:**
- **Primary Goal:** Understand Redis internals deeply enough to use it optimally in production systems
- **Secondary Goal:** Make better architectural decisions about when/how to cache
- **Tertiary Goal:** Debug cache-related issues confidently without guessing
- **Underlying Drive:** Level up as a systems thinker; move from "copy-paste patterns" to principled design

**Success Vision:**
- After building/using redis-clone, they can explain exactly how a cache stores data, manages memory, and expires entries
- They understand distributed cache patterns and can predict behavior
- They can look at a production Redis issue and reason about root causes
- They use Redis with confidence and make better caching decisions in their own projects

### Secondary Users

#### The Systems Design Interviewer/Instructor

**Profile:**
- Backend tech leads or architects teaching/evaluating junior developers on systems concepts
- May use redis-clone as a teaching tool or reference material

**Value Proposition:**
- A concrete, accessible implementation of caching fundamentals to teach with
- Observable internals make teaching tradeoffs (lazy vs. eager deletion, distributed sync, etc.) tangible

#### The Curious Learner/Student

**Profile:**
- Computer science students or bootcamp graduates learning distributed systems
- Self-taught developers exploring systems design concepts

**Value Proposition:**
- An approachable entry point into distributed systems before tackling production Redis source code
- A hands-on project that brings theory (caching, TTL, distribution) to life

---

### User Journey

#### Discovery & Onboarding

**How They Find It:**
- GitHub search for "Redis clone C#" or "caching tutorial"
- Recommendation from peers/mentors: "I want to understand Redis better"
- Course/tutorial recommending it as a learning project

**First Impression:**
- Clone the repository and read the README
- See the project structure—clear, simple, organized
- Notice the Angular UI is already available—they can run it immediately

**First 30 Minutes:**
1. Run the backend and Angular UI locally
2. Use the UI to store a few key-value pairs
3. Observe the operation logs in real-time
4. Check memory usage on the monitoring dashboard
5. "Ah, I can see exactly what's happening!"

#### Core Learning Interactions

**The "Aha!" Moments:**

1. **Memory Storage Understanding:**
   - User sets a key ("mykey" → "myvalue")
   - Watches it appear in the Data Browser
   - Checks the monitoring dashboard and sees memory increase
   - Understands: *This is how data actually gets stored in memory*

2. **TTL & Lazy Deletion:**
   - Sets a key with a 10-second TTL
   - Watches the operation log as it's stored
   - Waits 15 seconds, tries to GET the key
   - Sees the log entry: "Key expired on access"
   - Understands: *Lazy deletion means the key isn't removed until accessed—it just sits in memory*

3. **Distributed Behavior:**
   - Runs multiple cache instances (simulated distribution)
   - Updates a key in one instance
   - Checks if other instances see it
   - Understands: *Distributed caches need synchronization—this is complex!*

4. **Performance Under Constraints:**
   - Runs a load test (1K ops/sec)
   - Watches memory approach the 500MB limit
   - Observes latency increase as memory fills
   - Understands: *Real constraints matter—performance degrades under pressure*

5. **Protocol Understanding:**
   - Reads/studies the RESP protocol implementation
   - Understands how clients communicate with the cache
   - Sees why Redis chose this protocol design
   - Understands: *Protocol design impacts everything—simplicity vs. features*

#### Long-term Engagement

**Continued Learning:**
- Returns to experiment with different scenarios
- Modifies code to test edge cases ("What if I make TTL even simpler?")
- Compares redis-clone behavior to real Redis behavior
- Uses it as a reference when working with production Redis

**Transfer to Production:**
- When facing caching decisions, thinks back to redis-clone concepts
- Debugs a cache miss issue in production → remembers lazy deletion behavior
- Designs a distributed caching strategy → recalls synchronization challenges
- Explains cache behavior to teammates → uses redis-clone as teaching reference

**Value Realization:**
- "I finally understand how Redis actually works"
- "I'm making better caching decisions now"
- "I can troubleshoot cache issues instead of guessing"
- "I'm more confident using Redis in production"

---

## User Alignment with Product Vision

The mid-level .NET backend developer is the perfect match for redis-clone because:

1. **Problem Alignment:** They experience the "black box" problem directly in their work
2. **Technical Readiness:** They have enough background to understand the code and concepts
3. **Stack Match:** .NET/C# implementation is native to them—they can read the code easily
4. **Motivation:** Real professional benefit (better production decisions) drives engagement
5. **Learning Style:** Hands-on, visual, observable approach matches how they learn best

<!-- Content will be appended sequentially through collaborative workflow steps -->


