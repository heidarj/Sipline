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

### 13.13 Evidence Updates (Doc Fetch 2025-09-28 Second Pass)

This subsection records distilled findings from the additional authoritative documentation fetch (render modes, EF Core 10 breaking changes, Cosmos change feed processor, OpenTelemetry, Microsoft Identity Web). Items with remaining gaps are explicitly flagged.

#### A. Blazor Render Modes (Supports R-001)

- Authoritative guidance confirms per-component `@rendermode` control; allowed sibling heterogeneity (InteractiveServer + InteractiveWebAssembly) but prohibition on switching to a different interactive mode in a child (cannot nest WebAssembly under Server or vice versa).
- Default (no assignment) = Static SSR (non-interactive). Static SSR pages can be mixed into an otherwise interactive app via `[ExcludeFromInteractiveRouting]` and dynamic selection of `PageRenderMode`.
- Parameters passed from static parent to interactive child must be JSON serializable (no RenderFragment / child content). Implication: Keep shared interactive leaf components free of non-serializable parameters when planning any static/interactive split.
- Auto mode prefers existing interactive runtime to avoid dual runtimes/state; thus early decision to start purely InteractiveServer remains lowest complexity for MVP.
- Action: For candidate later optimization (Recap static SSR) we must avoid passing RenderFragments into recap component if it could be statically rendered.

#### B. OpenTelemetry + Service Defaults (Supports R-004)

- .NET guidance: Service Defaults project template encapsulates baseline OTel setup (logs, metrics, traces) + OTLP exporter; can be referenced without adopting full .NET Aspire orchestration.
- Recommended layering: Use OTel APIs (ActivitySource, Meter, ILogger) natively; export to OTLP (Aspire dashboard local) and Application Insights (via AI exporter) ensuring no duplicate custom events.
- Plan: Implement wrapper TelemetryConfigurator that (a) registers ActivitySource name per bounded context ("Sipline.Core"), (b) configures Resource attributes (service.name=Sipline, deployment.env), (c) conditionally registers AI exporter when AI connection string present.
- Duplication Avoidance: Custom FR-coded events continue via structured logs (ILogger) rather than separate AI TrackEvent calls when OTel route is active. Fallback path retains AI SDK only if OTel disabled.

#### C. Cosmos Change Feed Processor (Supports R-003, R-005, R-008 linkage)

- Components: Monitored container, Lease container, Compute instances (with distinct instance names), Delegate.
- Delivery Semantics: At-least-once; unhandled exceptions in delegate cause batch re-dispatch until success; must implement idempotent projection logic (e.g., upsert aggregate with optimistic concurrency on version or recompute from delta set).
- Scaling: Leases distributed evenly; dynamic scaling automatically rebalances as physical partitions increase. Number of instances should not exceed leases.
- Lease Poll Internals (default): Acquire every 17s, Renewal every 13s, Expiration 60s. Tuning to lower values accelerates failover but increases RU on lease container; keep defaults initially, capture metrics before altering.
- RU Considerations: Both monitored reads and lease container operations consume RUs; ensure monitored container has headroom (avoid frequent throttling that would introduce recap delay). Provision separate throughput (or autoscale) for lease container if high contention emerges.
- Start Options: Can specify `WithStartTime` for point-in-time or full-history (DateTime.MinValue) only for latest-version mode. Our aggregator should always start from beginning for first deployment to populate historical trending buffer; subsequent restarts rely on leases.
- Hosting: Acceptable to run as ASP.NET Core hosted background service; keep processor builder in dedicated hosted service with graceful shutdown awaiting StopAsync.
- Action: Projection handler must log RU charge and latency (context.Headers.RequestCharge, Diagnostics) for performance monitoring & to feed future scaling decisions (FR‑050 alignment).

#### D. EF Core 10 Breaking Changes (Supports R-008, indirectly R-003)

- Reviewed EF Core 10 (RC) breaking changes page; majority changes enumerated relate to SQL Server JSON type adoption, ExecuteUpdate signature simplification, and SQLite DateTimeOffset handling; no Cosmos provider-specific breaking change listed on fetched page (gap: need provider-specific release notes once published).
- Implication: Current hybrid approach (EF Core Cosmos provider + direct SDK) risk centers on serialization & LINQ translation parity rather than explicit listed breaking change.
- Action Items:
  1. Pin EF Core packages to the 10.x RC used in matrix; rerun parity serialization smoke test after each RC increment.
  2. Record any provider-specific notes in a future subsection once official provider notes are published.
- Risk Level (provisional): Medium (unknown provider deltas). Mitigation remains repository façade tests.

#### E. Microsoft Identity Web Compatibility (.NET 10 RC) (Supports R-009)

- Supported platforms list includes ".NET 6+"; implies forward compatibility with .NET 10 RC barring transient package dependency lags.
- Strategy: Use latest stable Microsoft.Identity.Web matching RC; add matrix job for .NET 8 to ensure fallback viability. If build breaks under RC, pin to previous minor and open R-009 addendum with exact failure trace.
- No explicit RC caveats documented in fetched page; actual compatibility validated only after first build (Task T0xx). Add build step early.

#### F. SignalR Service Limits (Supports R-006) – GAP

- Attempts to fetch Azure SignalR limits & scale concept pages returned 404 (likely updated URLs or pending doc restructure). Unable to cite authoritative numeric thresholds for concurrent connections, messages/min, or negotiated unit scaling.
- Interim Approach: Empirical baseline test before Azure offload: Load test local Blazor Server handling 150 → 500 concurrent circuits measuring server CPU, memory per connection, and average hub broadcast latency. Adoption trigger definition (tentative, pending doc): offload when (a) memory per connection * projected peak > 70% of target SKU memory or (b) p95 broadcast latency > 1s under sustained 5‑minute test.
- TODO: Re-fetch official limits page; insert authoritative rule and replace empirical placeholder. Task R-006 remains OPEN.

#### G. Dynamic PGO / Profile-Guided Optimization (Supports R-010) – PARTIAL

- Direct PGO documentation URLs returned 404 (likely restructured). Known (from prior .NET announcements) that dynamic PGO & tiered compilation improvements reduce steady-state CPU and can optimize hot paths automatically.
- Interim Plan: Enable default Tiered + Dynamic PGO (expected default in RC) and capture rating submit micro-benchmark after 2 warm iterations vs cold start. If docs appear, add recommended environment variables or MSBuild properties for explicit enabling/diagnostics.
- TODO: Insert official link & guidance once pages republished (R-010 remains PARTIAL until link added + benchmark performed).

#### H. Consolidated Research Task Status Delta

| ID | Status (2025-09-28) | Evidence Source | Next Action |
|----|---------------------|-----------------|-------------|
| R-001 | PARTIAL → EVIDENCE CAPTURED | Blazor render modes doc | Draft component mode candidate list & note serialization constraint |
| R-002 | UNCHANGED (OPEN) | Pending SignalR guidance fetch | Run latency experiment after hub scaffold |
| R-003 | PARTIAL (parity still unverified) | Change feed + prior Cosmos docs | Implement serialization parity test harness (Task T0xx) |
| R-004 | PARTIAL → EVIDENCE CAPTURED | OTel observability doc | Implement TelemetryConfigurator & dual exporter guard |
| R-005 | NEW EVIDENCE | Change feed processor doc | Add lease/lag metrics + idempotent projection design note |
| R-006 | NO PROGRESS (DOC GAP) | Limits page 404 | Re-attempt fetch; run empirical load baseline |
| R-007 | UNCHANGED (OPEN) | Aspire overview 404 (not yet refetched) | Fetch updated Aspire production guidance later |
| R-008 | PARTIAL (no provider-specific list) | EF Core 10 breaking changes | Add provider parity test & monitor RC notes |
| R-009 | PARTIAL → EVIDENCE CAPTURED | Microsoft Identity Web doc | Execute build matrix to validate practically |
| R-010 | PARTIAL (doc gap) | Prior release knowledge | Add benchmark + doc link when available |

Legend: "EVIDENCE CAPTURED" = authoritative doc incorporated; "PARTIAL" = some evidence but validation or source gap remains; "OPEN" = no new evidence this pass.

#### I. Immediate Follow-ups Logged

- Add serialization parity test harness early (before broad domain implementation) to limit refactor scope if divergence found.
- Schedule re-fetch attempt for SignalR limits & dynamic PGO docs (automate doc URL watch or manual weekly check).
- Insert TelemetryConfigurator skeleton prior to implementing endpoints to ensure FR event naming consistency from start.

No new blocking issues discovered; only unresolved numeric thresholds (SignalR) and missing dynamic PGO formal doc references remain.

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
