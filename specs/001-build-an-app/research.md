# Phase 0 Research: Beer Tasting Social & Guided Event Platform

Feature Branch: `001-build-an-app`
Date: 2025-09-28
Source Spec: `spec.md`

## Purpose

Close all unknowns and record evidence‑based decisions before design (Constitution Principle 2). Each decision lists rationale and alternatives.

## 1. Application Hosting & UI Model

- Decision: Use Blazor Server (ASP.NET Core) with integrated SignalR hub in a single host project for MVP.
- Rationale: Blazor Server natively uses SignalR for UI diff updates, reducing duplicate real‑time plumbing. Simplifies deployment (single process) and authentication (shared cookie / OpenID handler). Minimizes payload download vs bootstrapping a full WASM client for early iteration.
- Alternatives Considered:
  - Blazor WebAssembly + separate API: Adds deployment complexity (two projects), requires additional real‑time hub negotiation; chosen later if offline-first rich client demanded.
  - React/SPA + ASP.NET Core API: Mature ecosystem but increases cognitive/tooling surface area early violating simplicity principle.
  - MAUI / native: Not aligned with initial web delivery goals.
- Trade‑offs: Server affinity (connection per client) – scale mitigated with Azure SignalR Service later; higher round‑trip latency vs thick client acceptable for tasting workflow (<5s SLA already). Offline capability deferred.

## 2. Real‑Time Event Updates

- Decision: Domain SignalR hub with strongly typed events: `rating.submitted`, `rating.updated`, `lineup.advanced`, `mode.switched`, `recap.delta`, `metrics.tick`, `invite.status`.
- Rationale: Explicit event names map 1:1 to FR codes enabling test traceability & predictable client handlers.
- Alternatives: Generic broadcast channel (harder to version); polling (wastes latency budget); WebSockets manually (reinvents reliability/backpressure handled by SignalR).
- Trade‑offs: Slight increase in event surface area; offset by clarity and contract stability.

## 3. Persistence & Data Access Strategy

- Decision: Azure Cosmos DB (Core SQL API) using partition key `/eventId` for event‑scoped entities (Rating, LineupItem, HighlightSnapshot, EventInvite, UserEventRole) and `/id` (logical singleton) for global config collections (InstanceConfig, RoleAssignment by id). Use direct SDK for write paths that demand low latency and bulk operations; EF Core (Cosmos provider) for simpler CRUD (Event, Beer) where relational patterns (LINQ) speed development.
- Rationale: Events are natural high‑cardinality partitions; isolates RU consumption per active event and simplifies multi‑tenant throttling later. Hybrid (SDK + EF Core) allows leverage of change feed while keeping straightforward model definitions.
- Alternatives:
  - Pure EF Core provider: Limited to subset of Cosmos features; change feed integration cumbersome.
  - SQL Database: Would require manual sharding or risk lock contention under bursty rating writes.
  - Event Sourcing (append‑only store + projections): Adds complexity overhead; deferred until proven need for historical reconstruction of intermediate states.
- Trade‑offs: Two data access paths; mitigated by enforcing repository façade in `Infrastructure` with clear layering.

## 4. Aggregation & Derived Metrics

- Decision: Use Cosmos Change Feed Processor to project rating writes into per‑event aggregate document (avg, count, stdev, trending window ring buffer). Trending window kept as fixed array of recent (timestamp, score) enabling rolling delta query.
- Rationale: Offloads compute from hot request path; guarantees recap streaming reflects near real‑time consistent aggregate without heavy fan‑out queries.
- Alternatives: On‑demand query & compute (risk RU spikes and p95 > target); Azure Functions triggered on queue (additional component early; avoid complexity now); in‑memory per node (loses consistency across scale‑out).
- Trade‑offs: Slight eventual consistency (<1–2s) acceptable under <5s SLA.

## 5. Recap Streaming Model

- Decision: Maintain recap working state document (`RecapWorking`) updated by aggregation pipeline; finalization clones to immutable `RecapSnapshot` per Event. Version field increments on reopen.
- Rationale: Separates mutable vs immutable states (FR‑013) and simplifies reopening logic.
- Alternatives: Recompute entire recap at close (higher latency & redundant compute). Multiple per‑participant snapshot docs (higher write amplification) – optimization deferred.
- Trade‑offs: Slight duplication; acceptable for clarity.

## 6. Identity & Authorization

- Decision: Microsoft Identity Platform multi‑tenant app registration; PRIVATE_ORG mode restricts tokens by validating `tid` or email domain against allow list in `InstanceConfig`. Role management persisted in `RoleAssignment` container; authorization via policy names (`RequireEventCreator`, `RequireAdmin`).
- Rationale: Single unified auth for work & personal; domain filter simple server middleware; no need for separate B2C instance initially.
- Alternatives: Azure AD B2C (overhead for early stage); custom auth (violates security best practices).
- Trade‑offs: Requires proper caching of discovery documents; standard in ASP.NET Core templates.

## 7. Join Secret & Approval Logic

- Decision: Encapsulate logic in service `JoinAdmissionService` returning states: `Admitted`, `Pending`, `Rejected`, `RetrySecret`. Input: secret (optional), flags approval_required, secret_enabled, secret_bypasses_approval. Audit events: `join_attempt`, `join_success`, `join_denied` with reason codes.
- Rationale: Centralizes FR‑041 combinatorial logic; simplifies testing matrix.
- Alternatives: Inline conditional sprawl in controller; prone to regression.
- Trade‑offs: Extra abstraction but justified by complexity isolation.

## 8. Telemetry & Observability

- Decision: Application Insights SDK using custom events (names mirror FR codes) plus standard dependency/request telemetry. User ID hashed with SHA‑256 + instance salt (not stored raw). Rolling 24h metrics endpoint queries aggregated in‑memory cache refreshed every 60s from change feed projections.
- Rationale: Meets FR‑048/049/050 with minimal extra storage; hashing protects PII.
- Alternatives: Direct Kusto/Azure Monitor queries on demand (added latency); separate metrics DB (premature).
- Trade‑offs: In‑memory cache invalidation complexity; mitigated with monotonic timestamp sync.

## 9. Performance / Scale Targets (Initial)

- Target simultaneous participants per event: 150 (baseline small venue). With average rating burst: 150 ratings in <5s → ~30 RPS. Cosmos RU planning: 1KB rating docs, provision ~1000 RU/s per active event partition (scalable). Latency Goals: Rating submission p95 < 500ms server processing; aggregate visibility < 5s (FR‑009). Contact search p95 < 500ms (FR‑031) via Graph or cached index.
- Rationale: Provides concrete p95 values required by constitution.

## 10. Testing Strategy Preview

- Contract Tests: One per endpoint calling minimal API surface verifying status codes, schema keys, and auth rules.
- Hub Tests: Use `TestServer` + `HubConnection` verifying broadcast on rating submission & mode switch.
- Change Feed Projection Tests: Simulated rating writes verifying aggregate doc updated (stdev, trending window).
- Authorization Matrix Tests: JoinAdmission permutations (secret/approval combinations) referencing FR‑041.

## 11. Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|-----------|
| Blazor Server scaling with many concurrent SignalR connections | Memory/socket pressure | Early connection count metric, plan Azure SignalR offload milestone |
| Hybrid EF Core + SDK divergence | Inconsistent behaviors | Repository boundary + integration tests enforcing invariants |
| Change feed lag spikes | Stale recap / metrics | Monitor lag metric; fallback to on‑demand recompute if >10s |
| Domain filtering misconfiguration locking out admins | Operational access loss | Emergency bypass environment variable + documented runbook |
| Trending metric false spikes (low sample) | Misleading highlight | Require min sample size (≥3 ratings) before trending highlight eligible |

## 12. Open Items (Deferred – documented, not blockers)

- Pagination & server‑side search optimization for contacts beyond 5k (FR defer list)
- Telemetry retention policy (apply 7‑day ops script placeholder)
- Event capacity rule (soft warning only)

## 13. Emerging Platform Considerations (Addendum 2025-09-28)

This addendum captures fast-evolving areas (framework RC features, architectural options) that warrant targeted follow-up before locking the first implementation sprint. They do not block data model or high‑level design but may adjust low‑level wiring and deployment posture.

### 13.1 .NET Runtime Target (.NET 10 RC vs .NET 8 LTS)

- Tentative Decision: Target .NET 10 (Release Candidate) for development to exploit performance and tooling improvements; keep `.global.json` fallback strategy to pin to .NET 8 LTS if RC regressions or blocking package incompatibilities emerge.
- Rationale: Early adoption surfaces integration issues sooner; performance gains (JIT/PGO refinements) potentially reduce server CPU per rating submission.
- Risks: RC instability, packages (EF Core Cosmos provider, Microsoft.Identity.Web, Application Insights / OpenTelemetry exporters) might lag.
- Mitigation: Maintain dual build pipeline matrix (.NET 8 & .NET 10) until GA; gate production deploy on green test matrix.

### 13.2 Blazor Render Modes (Unified Architecture)

- Context: Newer Blazor versions require explicit render modes (Server, WebAssembly, Auto, Static) per component/page.
- Open Question: Should we leverage a hybrid approach (static prerender + interactive server for real‑time areas) to reduce connection load? Potential to isolate high‑churn rating dashboard to server mode and keep static recap pages prerendered.
- Interim Approach: Start with pure Server render mode for consistency; enumerate candidate components for `static` or `auto` migration post‑MVP (RecapView, PublicDiscoveryList).
- Follow-up: Confirm latest guidance on mixing modes without fragmenting auth state.

### 13.3 SignalR Integration in Modern Blazor

- Assumption: Blazor Server internally uses SignalR; additional custom hubs still required for domain events (rating / metrics) vs relying solely on built-in circuit updates.
- Open Question: New guidance may recommend using streaming components / built-in circuit state instead of separate hub for some scenarios—verify latest recommendations.
- Mitigation: Keep hub contract minimal & well versioned (`/hubs/event`) so refactor path remains low-cost if guidance changes.

### 13.4 Azure SignalR Service Offload Threshold

- Need to validate current recommended connection/channel thresholds at which to adopt Azure SignalR (cost vs scale). Document empirical baseline with local self-host first.

### 13.5 .NET Aspire (Orchestration & App Composition)

- Potential Value: Simplifies local multi-resource orchestration (Cosmos emulator, dashboard, future queue/worker) & adds standardized health/telemetry dashboards.
- Current Decision: Defer until a second independent process (e.g., projection worker or background job host) is required; keep code structured (separate Infrastructure services) for low-friction later Aspire adoption.
- Open Question: Confirm maturity & production recommendations for Aspire + Cosmos + Blazor Server combination at time of initial release.

### 13.6 OpenTelemetry vs Direct Application Insights API

- Direction: Prefer OpenTelemetry (OTel) instrumentation for traces/logs/metrics to future-proof vendor portability.
- Open Question: Confirm current stability of ASP.NET Core auto-instrumentation & Cosmos DB dependency instrumentation under .NET 10 RC.
- Interim Plan: Use AI SDK for events where OTel coverage is partial (custom events with FR code dimension), layer OTel export in parallel.

### 13.7 Cosmos DB SDK & EF Core Provider Versioning

- Need to select versions known to work with .NET 10 RC; track any preview releases introducing breaking behavior (e.g., LINQ translation changes or partition key inference updates).
- Risk: Hybrid direct SDK + EF provider drift (serialization differences). Task: Validate identical casing & partition key usage in a smoke test.

### 13.8 Change Feed Processor Enhancements

- Verify if recent SDK versions add improved lease throughput scaling or filtering that we can leverage to reduce RU cost for large concurrent rating bursts.

### 13.9 Identity Library Compatibility

- Ensure Microsoft.Identity.Web version compatible with .NET 10 RC (fallback define binding redirects or pin to stable if RC mismatch arises).

### 13.10 Performance Engineering Options

- Evaluate enabling dynamic PGO & tiered compilation defaults in .NET 10 to reduce warm-up latency for early event rating bursts.
- Investigate viability of ReadyToRun or NativeAOT for server: AOT may conflict with reflection-heavy libraries (EF Core, SignalR) → likely not feasible MVP; document explicitly to avoid churn.

### 13.11 Testing Framework Evolution

- Track xUnit roadmap (v3 changes) for potential breaking attribute or output differences; remain on stable major until tooling updates (coverage, runners) confirm parity.

### 13.12 Dependency Update Policy

- Policy: Security & compatibility updates auto-reviewed weekly; RC-specific updates require manual research note appended to this document with diff summary & migration risk rating (Low/Med/High).

## 14. Version & Upgrade Strategy Summary

| Component | Initial Target | Fallback | Rationale | Review Cadence |
|-----------|----------------|----------|-----------|----------------|
| .NET SDK  | 10 RC (current) | 8 LTS | Early perf + feature validation | At GA & monthly thereafter |
| ASP.NET Core / Blazor | 10 RC aligned | 8 LTS | Unified render mode exploration | Same as SDK |
| EF Core (Cosmos) | Matching 10 RC | Latest stable 8.x | Feature parity check & provider stability | Pre-upgrade test matrix |
| Cosmos DB .NET SDK | Latest stable 3.x | Prior stable minor | Leverage perf / bulk improvements | Monthly |
| Microsoft.Identity.Web | Latest compatible | Previous compatible minor | Security & auth correctness | Security patch releases |
| Application Insights / OTel | OTel stable + AI bridge | AI SDK only | Portability & standards alignment | Quarterly |
| xUnit | Current stable 2.x | N/A | Tooling stability | Track v3 GA announcement |

Upgrade Flow: (1) Introduce upgrade branch, (2) Expand matrix (old vs new), (3) Run full contract + integration tests + latency micro-bench (rating submit), (4) Promote if no regressions >5% p95.

## 15. Additional Research Task Backlog

These tasks gather authoritative guidance before starting implementation tasks that would lock assumptions.

| ID | Topic | Research Goal | Blocking? | Output Artifact |
|----|-------|--------------|-----------|-----------------|
| R-001 | Blazor render modes mix strategy | Validate best practice for combining server & static modes for partial pages | No | Add subsection 13.2 update |
| R-002 | SignalR guidance .NET 10 | Confirm need for custom hub vs circuit-only updates for event broadcast | No | Hub contract confirmation note |
| R-003 | Cosmos SDK + EF Core parity | Ensure serialization & partition usage aligned; discover known issues RC | Yes (for prod) | Test matrix summary |
| R-004 | OTel + AI dual instrumentation | Determine minimal config for traces+logs without duplication | No | Config snippet |
| R-005 | Change feed scaling limits | Find current throughput recommendations & lease tuning | No | Aggregation tuning appendix |
| R-006 | Azure SignalR adoption threshold | Document connection/message/sec threshold for offload decision | No | Scale decision rule |
| R-007 | Aspire readiness | Assess production guidance for Blazor + Cosmos + background worker scenario | No | Adoption decision memo |
| R-008 | EF Core 10 RC Cosmos provider issues | Gather release notes & known limitations list | Yes (schema design finalization) | Issues table |
| R-009 | Identity library RC compat | Confirm Microsoft.Identity.Web compatibility matrix for .NET 10 RC | Yes (auth startup) | Compatibility note |
| R-010 | Dynamic PGO impact | Measure rating endpoint latency diff with dynamic PGO enabled | No | Benchmark table |

Prioritization: Marked YES blocking items must be closed before first production deployment (they do not block code scaffolding & early tests if abstractions stay narrow).

## 16. Immediate Next Steps

1. Create test harness (prototype branch) to validate R-003 & R-008 (serialize same entity through EF provider & direct SDK; compare JSON & partition key headers).
2. Draft minimal hub vs circuit experiment (R-002) measuring round-trip latency.
3. Add build matrix (GitHub Actions or Azure DevOps) for .NET 8 & 10 to surface incompatibilities early.

## 17. Adjustment to Previous Conclusion

Previous line stated: “All required unknowns for MVP are resolved.” Updated: Core functional unknowns are resolved; emergent platform versioning & optimization research tasks (R-001…R-010) remain open but are scoped to implementation quality, not feature correctness.

Proceed to Phase 1 with abstractions mindful of potential changes (e.g., keep hub contract isolated, repository facade for Cosmos, instrumentation interface).

-- End Addendum (2025-09-28) --

All core MVP functional unknowns remain resolved. Platform evolution tasks tracked above.

-- End of Phase 0 Research --
