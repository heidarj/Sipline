# Tasks: Beer Tasting Social & Guided Event Platform

Feature Directory: `specs/001-build-an-app/`
Source Documents: plan.md, research.md, data-model.md, quickstart.md (no contracts directory yet — contract endpoints will be inferred from FRs)

## Execution Flow (Phase 3 Orchestration)

```text
1. Confirm prerequisite design docs present (plan.md, data-model.md, research.md, quickstart.md)
2. Generate test-first tasks (contract + integration) from spec FRs & quickstart scenarios
3. Enumerate entities → model tasks (parallel)
4. Define service layer tasks (admission, aggregation, recap, metrics, lineup management)
5. Define infrastructure tasks (Cosmos setup, repositories, change feed processor, telemetry)
6. Define API surface & hub contracts → failing contract tests
7. Implement core domain models & services to satisfy tests
8. Wire persistence, real-time, auth, telemetry
9. Polish: unit tests, performance harness, docs, cleanup
```

Legend: [P] = Parallelizable (different files, no dependency ordering conflicts)

---
 
## Phase 3.1: Setup

- [x] T001 Establish solution & project structure: `src/Domain`, `src/Application`, `src/Infrastructure`, `src/Web`, test projects (`tests/Unit`, `tests/Contract`, `tests/Integration`, `tests/Fixtures`) with solution file `Sipline.sln`.
- [x] T002 Add .NET SDK global version pin: create `global.json` with .NET 10 RC + roll forward minor; include note for .NET 8 fallback.
- [x] T003 Initialize projects: `dotnet new classlib` for Domain, Application, Infrastructure; `dotnet new web` (Blazor Server) for Web; test projects xUnit; add to solution.
- [x] T004 [P] Configure analyzers & style: enable nullable, treat warnings as errors, add `.editorconfig` aligned with constitution.
- [x] T005 [P] Add primary dependencies to Web/Infrastructure projects: (Microsoft.Azure.Cosmos, Microsoft.EntityFrameworkCore.Cosmos, Microsoft.Identity.Web, ApplicationInsights / OpenTelemetry packages, SignalR). Use explicit versions captured in research backlog (placeholder TODO markers pending R-003/R-008/R-009).
- [x] T005 [P] Add primary dependencies to Web/Infrastructure projects: (Microsoft.Azure.Cosmos, Microsoft.EntityFrameworkCore.Cosmos, Microsoft.Identity.Web, ApplicationInsights + OpenTelemetry packages, SignalR). Pin explicit versions with central props; insert TODO comments referencing research tasks [R-003 parity], [R-008 EF Core provider issues], [R-009 identity compat] for later confirmation/removal.
- [x] T006 Create `Directory.Build.props` centralizing versions & common settings (nullable, LangVersion latest, warnings-as-errors).
- [x] T007 [P] Add test utility packages (FluentAssertions, Bogus (optional), Microsoft.AspNetCore.SignalR.Client, Microsoft.AspNetCore.Mvc.Testing, coverlet.collector).
- [x] T008 Initialize `README.md` section referencing feature spec & constitution.

## Phase 3.2: Tests First (TDD) – Contract & Integration (must fail initially)

### Contract Surface (Inferred Endpoints & Hub Events)

HTTP Endpoints (initial skeleton):

1. POST /api/events
2. GET /api/events/{eventId}
3. POST /api/events/{eventId}/beers (external search add OR manual flag)
4. POST /api/events/{eventId}/lineup/{lineupItemId}/activate (guided advance)
5. POST /api/events/{eventId}/ratings
6. PUT /api/events/{eventId}/ratings/{ratingId}
7. POST /api/events/{eventId}/close
8. POST /api/events/{eventId}/reopen
9. GET /api/events/{eventId}/recap (final or streaming view flag)
10. POST /api/events/{eventId}/mode (switch guided/free)
11. POST /api/events/{eventId}/join (attempt join -> admission states)
12. POST /api/events/{eventId}/invites (create invites)
13. DELETE /api/events/{eventId}/invites/{inviteId} (revoke)
14. GET /api/dashboard (upcoming/past events)
15. GET /api/discovery/public-events (today public feed)
16. GET /api/admin/metrics/global (FR-049)
17. GET /api/events/{eventId}/metrics (host/admin)
18. POST /api/events/{eventId}/secret/regenerate
19. POST /api/events/{eventId}/secret/toggle (enable/disable & bypass flag)
20. DELETE /api/events/{eventId}/lineup/{lineupItemId} (remove beer)
21. GET /api/contacts/search?q=*
22. POST /api/roles/event-creator/grant
23. POST /api/roles/event-creator/revoke
24. GET /api/events/{eventId}/highlight (working aggregate)

SignalR Hub (/hubs/event) Events:

- rating.submitted
- rating.updated
- lineup.advanced
- mode.switched
- recap.delta
- metrics.tick
- invite.status
- event.closed
- event.reopened

### Contract Tests (one per endpoint)

- [X] T009 [P] Contract test POST /api/events -> 201, returns eventId, host id, initial status=draft.
- [X] T010 [P] Contract test GET /api/events/{id} -> 200 with basic fields & lineup array.
- [X] T011 [P] Contract test POST /api/events/{id}/beers (manual add) -> 201 lineup item, prevents duplicate external_id.
- [X] T012 [P] Contract test POST /api/events/{id}/ratings -> 201 rating doc, triggers hub rating.submitted.
- [X] T013 [P] Contract test PUT /api/events/{id}/ratings/{ratingId} edit allowed pre-close -> 200 revision increment.
- [X] T014 [P] Contract test POST /api/events/{id}/close -> 200 status closed, hub event.closed, recap snapshot presence.
- [X] T015 [P] Contract test POST /api/events/{id}/reopen -> 200 status active, version++.
- [X] T016 [P] Contract test GET /api/events/{id}/recap (final) -> 200 immutable after close.
- [X] T017 [P] Contract test POST /api/events/{id}/mode switch free↔guided -> 200 mode changed, hub mode.switched.
- [X] T018 [P] Contract test POST /api/events/{id}/join secret success immediate admission path.
- [X] T019 [P] Contract test POST /api/events/{id}/join wrong secret -> retry state.
- [X] T020 [P] Contract test POST /api/events/{id}/invites create -> 201 with token.
- [X] T021 [P] Contract test DELETE /api/events/{id}/invites/{inviteId} revoke -> 204.
- [X] T022 [P] Contract test GET /api/dashboard lists upcoming/past segmentation.
- [X] T023 [P] Contract test GET /api/discovery/public-events filters today & public only.
- [X] T024 [P] Contract test GET /api/admin/metrics/global unauthorized for non-admin.
- [X] T025 [P] Contract test GET /api/events/{id}/metrics host authorized; includes rating velocity.
- [X] T026 [P] Contract test POST /api/events/{id}/secret/regenerate invalidates old secret.
- [X] T027 [P] Contract test POST /api/events/{id}/secret/toggle bypass toggle semantics.
- [X] T028 [P] Contract test DELETE /api/events/{id}/lineup/{lineupItemId} soft delete when ratings exist.
- [X] T029 [P] Contract test GET /api/contacts/search?q= returns ≤10 results, mode-specific source rules.
- [X] T030 [P] Contract test POST /api/roles/event-creator/grant admin only.
- [X] T031 [P] Contract test POST /api/roles/event-creator/revoke admin only.
- [X] T032 [P] Contract test GET /api/events/{id}/highlight returns working aggregates.

### Hub Tests

- [x] T033 [P] Hub test rating.submitted broadcast after POST rating.
- [x] T034 [P] Hub test rating.updated broadcast after PUT rating.
- [x] T035 [P] Hub test lineup.advanced broadcast after activation endpoint.
- [x] T036 [P] Hub test recap.delta streaming progression pre-close (simulate change feed update).
- [x] T037 [P] Hub test metrics.tick after change feed aggregation cycle.

### Integration Tests (User Scenarios / Quickstart)

- [x] T038 [P] Integration create→add beers→free mode ratings→close→recap snapshot immutability.
- [x] T039 [P] Integration guided mode advance sequence & late join backfill.
- [x] T040 [P] Integration reopen flow (version increment & new edits allowed) then second closure snapshot distinct.
- [x] T041 [P] Integration join admission matrix (secret/approval combinations FR-041).
- [x] T042 [P] Integration polarization tie-break higher count wins.
- [x] T043 [P] Integration trending window logic (rolling delta) with synthetic timestamps.
- [x] T044 [P] Integration soft delete beer retains in recap & aggregates.
- [x] T045 [P] Integration public discovery listing vs private suppression.
- [x] T046 [P] Integration role grant/revoke impacts event creation permission.
- [x] T047 [P] Integration metrics access control (global vs event-level).

## Phase 3.3: Core Domain Models (Entity Implementations)

- [X] T048 [P] Domain entity Event (states, reopen/close, mode switch invariants) in `src/Domain/Events/Event.cs`.
- [X] T049 [P] Domain entity Beer in `src/Domain/Beers/Beer.cs`.
- [X] T050 [P] Domain entity LineupItem with soft delete in `src/Domain/Lineup/LineupItem.cs`.
- [X] T051 [P] Domain entity Rating with edit revision logic in `src/Domain/Ratings/Rating.cs`.
- [X] T052 [P] Domain entity Participant in `src/Domain/Participants/Participant.cs`.
- [X] T053 [P] Domain entity PreferenceProfile in `src/Domain/Participants/PreferenceProfile.cs`.
- [X] T054 [P] Domain entity HighlightAggregate in `src/Domain/Aggregates/HighlightAggregate.cs`.
- [X] T055 [P] Domain entity RecapSnapshot in `src/Domain/Recap/RecapSnapshot.cs`.
- [X] T056 [P] Domain entity InviteToken in `src/Domain/Invites/InviteToken.cs`.
- [X] T057 [P] Domain entity EventInvite in `src/Domain/Invites/EventInvite.cs`.
- [X] T058 [P] Domain entity UserEventRole in `src/Domain/Roles/UserEventRole.cs`.
- [X] T059 [P] Domain entity RoleAssignment in `src/Domain/Roles/RoleAssignment.cs`.
- [X] T060 [P] Domain entity InstanceConfig in `src/Domain/Config/InstanceConfig.cs`.
- [X] T061 [P] Domain entity ActivityLog entry types in `src/Domain/Audit/ActivityLogEntry.cs`.

## Phase 3.4: Application Services & Value Objects

- [ ] T062 [P] Value objects & enums (EventStatus, EventMode, Visibility, JoinResult, InviteStatus) `src/Domain/Common/Enums.cs`.
- [ ] T063 Admission service `JoinAdmissionService` `src/Application/Admission/JoinAdmissionService.cs` (FR-041 states).
- [ ] T064 Lineup management service `LineupService` (activate, soft delete, ordering restore) `src/Application/Lineup/LineupService.cs`.
- [ ] T065 Rating service (submit/edit rules, audit hook) `src/Application/Ratings/RatingService.cs`.
- [ ] T066 Aggregation update service (avg, stdev, trending ring buffer) `src/Application/Aggregation/AggregationService.cs`.
- [ ] T067 Recap streaming builder `RecapBuilder` (working state -> snapshot) `src/Application/Recap/RecapBuilder.cs`.
- [ ] T068 Metrics query service `MetricsService` (24h cache integration) `src/Application/Metrics/MetricsService.cs`.
- [ ] T069 Role management service `RoleService` (grant/revoke) `src/Application/Roles/RoleService.cs`.
- [ ] T070 Contact search strategy (private vs public) `src/Application/Contacts/ContactSearchService.cs`.
- [ ] T071 Activity logging façade `ActivityLogger` `src/Application/Audit/ActivityLogger.cs`.

## Phase 3.5: Infrastructure (Persistence, Real-Time, Telemetry)

- [X] T072 Cosmos DB client factory + configuration `src/Infrastructure/Cosmos/CosmosClientFactory.cs`.
- [X] T073 EF Core DbContext (limited entities) `src/Infrastructure/Persistence/AppDbContext.cs` (Events, Beers basic CRUD) with Cosmos provider.
- [X] T074 Repository implementations (EventRepository, RatingRepository, LineupRepository, InviteRepository) `src/Infrastructure/Repositories/*.cs`.
- [ ] T075 Change feed processor host (aggregation + recap projection) `src/Infrastructure/ChangeFeed/ChangeFeedHost.cs`.
- [ ] T076 Aggregation projection worker to update HighlightAggregate & Recap working docs `src/Infrastructure/ChangeFeed/AggregationProjector.cs`.
- [ ] T077 Telemetry configuration (AI + OTel dual) `src/Infrastructure/Telemetry/TelemetryConfig.cs`.
- [ ] T078 Identity & auth configuration (PRIVATE_ORG vs PUBLIC, policy handlers) `src/Infrastructure/Auth/AuthSetup.cs`.
- [ ] T079 SignalR hub `EventHub` broadcasting domain events `src/Web/Hubs/EventHub.cs`.
- [ ] T080 HTTP endpoint registrations (minimal APIs or controllers) `src/Web/Endpoints/EventEndpoints.cs` (group endpoints but keep small).
- [ ] T081 Contact search integration stub (Graph/personal) `src/Infrastructure/Contacts/ContactSearchProvider.cs`.
- [ ] T082 Metrics cache storage (in-memory w/ refresh) `src/Infrastructure/Metrics/MetricsCache.cs`.
- [ ] T083 Secret management helpers (hashing, rotation) `src/Infrastructure/Security/SecretHasher.cs`.
- [ ] T084 ICS generation utility `src/Infrastructure/Calendar/IcsGenerator.cs`.

## Phase 3.6: Endpoint Implementations (Making Tests Pass)

(Implement after failing contract tests exist)

- [ ] T085 Implement POST /api/events in `EventEndpoints.cs` using EventRepository + ActivityLogger.
- [ ] T086 Implement GET /api/events/{id}`.
- [ ] T087 Implement POST /api/events/{id}/beers (external/manual branching) & duplicate prevention.
- [ ] T088 Implement POST /api/events/{id}/ratings and hub broadcast.
- [ ] T089 Implement PUT /api/events/{id}/ratings/{ratingId}` with revision + broadcast.
- [ ] T090 Implement POST /api/events/{id}/mode switch logic.
- [ ] T091 Implement POST /api/events/{id}/close finalizing recap & event.closed broadcast.
- [ ] T092 Implement POST /api/events/{id}/reopen (version++ & event.reopened broadcast).
- [ ] T093 Implement GET /api/events/{id}/recap (working vs final detection).
- [ ] T094 Implement POST /api/events/{id}/join admission path.
- [ ] T095 Implement POST /api/events/{id}/invites creation & ICS attach.
- [ ] T096 Implement DELETE /api/events/{id}/invites/{inviteId} revoke.
- [ ] T097 Implement GET /api/dashboard (Upcoming + Past with completion percentages).
- [ ] T098 Implement GET /api/discovery/public-events filtering.
- [ ] T099 Implement GET /api/admin/metrics/global with ADMIN policy.
- [ ] T100 Implement GET /api/events/{id}/metrics host/admin.
- [ ] T101 Implement POST /api/events/{id}/secret/regenerate.
- [ ] T102 Implement POST /api/events/{id}/secret/toggle (enable/disable & bypass flag changes).
- [ ] T103 Implement DELETE /api/events/{id}/lineup/{lineupItemId} soft delete logic.
- [ ] T104 Implement GET /api/contacts/search?q= logic (mode aware).
- [ ] T105 Implement POST /api/roles/event-creator/grant with admin policy.
- [ ] T106 Implement POST /api/roles/event-creator/revoke with admin policy.
- [ ] T107 Implement GET /api/events/{id}/highlight working aggregate fetch.

## Phase 3.7: Hub Event Wiring

- [ ] T108 Wire EventHub methods & strongly typed clients for rating.submitted / updated.
- [ ] T109 Wire lineup.advanced & mode.switched events.
- [ ] T110 Wire recap.delta incremental pushes (subscribe to projection updates).
- [ ] T111 Wire metrics.tick timer or projection trigger.
- [ ] T112 Wire invite.status change pushes.

## Phase 3.8: Integration & Cross-Cutting

- [ ] T113 Implement ActivityLogger integration with services (emit FR code-named events).
- [ ] T114 Implement audit persistence to ActivityLog collection.
- [ ] T115 Configure authorization policies & requirement handlers (EVENT_CREATOR, ADMIN, Host/Participant scoping).
- [ ] T116 Implement secret hashing & rotation with invalidation of previous secret.
- [ ] T117 Configure change feed leases container provisioning & resilience (retry/backoff).
- [ ] T118 Implement metrics cache refresh loop.
- [ ] T119 Implement contact search strategy selection by InstanceConfig mode.
- [ ] T120 Add configuration binding & validation (InstanceConfig load on startup) with fail-fast if invalid.

## Phase 3.9: Unit Tests (Domain & Services)

- [ ] T121 [P] Unit test Event reopen/version & mode switch invariants.
- [ ] T122 [P] Unit test Rating edit revision increment & cutoff after close.
- [ ] T123 [P] Unit test JoinAdmissionService matrix logic.
- [ ] T124 [P] Unit test AggregationService stdev & trending ring buffer.
- [ ] T125 [P] Unit test RecapBuilder snapshot immutability & versioning.
- [ ] T126 [P] Unit test LineupService soft delete & active uniqueness.
- [ ] T127 [P] Unit test RoleService grant/revoke idempotency.

## Phase 3.10: Performance & Reliability

- [ ] T128 Micro-benchmark rating submission (p95 target <500ms) harness in `tests/Performance/RatingBenchmark.cs`.
- [ ] T129 Load test simulation script stub (documented scenario) `perf/rating-burst-plan.md`.
- [ ] T130 Measure dynamic PGO impact (R-010) and record results in `specs/001-build-an-app/research.md` update.

## Phase 3.10a: Research Validation & Parity Harness (Evidence Tasks)

These tasks operationalize research addendum §13.13 findings (serialization parity, telemetry dual pipeline, change feed idempotency, SignalR empirical thresholds, dynamic PGO doc gap).

- [ ] T137 Serialization parity harness (R-003): Implement `tests/Fixtures/SerializationParityTests.cs` writing sample entity via EF Core Cosmos provider and direct SDK; assert identical JSON (excluding system props) & matching partition key header.
- [ ] T138 Canonical JSON comparer & diff output utility used by T137; fail test with clear diff if divergence.
- [ ] T139 TelemetryConfigurator initial implementation (R-004) in `src/Infrastructure/Telemetry/TelemetryConfigurator.cs`: registers ActivitySource("Sipline.Core"), Meter("Sipline.Core"), sets Resource (service.name, deployment.env), wires OTel + optional AI exporter without duplicate custom FR events.
- [ ] T140 Telemetry duplication guard test (R-004): emit sample FR event (structured log + Activity) ensure exactly one exported trace + log (mock/exporter capture).
- [ ] T141 Change feed idempotency test (R-005): simulate duplicate batch delivery to projection delegate; assert aggregate result stable & version increment behaves once.
- [ ] T142 SignalR empirical scale baseline script (R-006) `perf/signalr-baseline-plan.md` + harness (optional tool) to simulate 150→500 concurrent circuits capturing CPU, memory/connection, p95 hub broadcast latency; append results to research.md.
- [ ] T143 Dynamic PGO warm vs cold benchmark extension (R-010): augment T128/T130 harness to capture cold start (first 10 requests) vs warm (after 200) latency distribution; update research with table.
- [ ] T144 Change feed lease/lag & RU instrumentation (R-005): extend `ChangeFeedHost` to log per-lease lag, RU charge, diagnostics >1s; expose metrics for future scaling decisions.

## Phase 3.11: Documentation & Polish

- [ ] T131 [P] Generate API surface markdown `docs/api-endpoints.md` from implemented endpoints.
- [ ] T132 [P] Update `quickstart.md` with any changed steps (contacts or metrics UI details).
- [ ] T133 [P] Add `CONTRIBUTING.md` section referencing constitution principles & task workflow.
- [ ] T134 [P] Add architecture diagram `docs/architecture.drawio` (Event flow, change feed projection, hub events).
- [ ] T135 License & NOTICE review (if external dependencies require attribution).
- [ ] T136 Dead code / duplication sweep & static analysis final pass.
  
---
Added Research Validation Tasks: T137–T144 (see Phase 3.10a)

## Dependencies Overview

- Setup (T001–T008) precedes all other tasks.
- Contract tests (T009–T032) + Hub tests (T033–T037) + Integration tests (T038–T047) must exist & fail before Core (T048+).
- Domain entities (T048–T061) before services (T062–T071).
- Services before endpoint implementations (T085–T107).
- Infrastructure (T072–T084) partially parallel with domain but must complete before endpoints relying on components.
- Hub wiring (T108–T112) after initial endpoints & services available.
- Integration & cross-cutting (T113–T120) after base endpoints/hub established.
- Unit tests (T121–T127) can start once corresponding domain/services implemented.
- Performance tasks (T128–T130) after endpoints stable.
- Documentation & polish (T131–T136) last.

## Parallel Execution Guidance

Example batch 1 (after setup):

```text
Tasks: T009 T010 T011 T012 T013 T014 T015 T016 T017 T018 T019 T020 T021 T022 T023 T024 T025 T026 T027 T028 T029 T030 T031 T032
Rationale: Independent contract tests each different file under tests/Contract.
```

Example batch 2:

```text
Tasks: T048 T049 T050 T051 T052 T053 T054 T055 T056 T057 T058 T059 T060 T061
Rationale: Domain entities independent (separate files) share only value enums.
```

Example batch 3:

```text
Tasks: T121 T122 T123 T124 T125 T126 T127
Rationale: Unit tests per entity/service after their implementations.
```


## Validation Checklist

- [ ] All endpoints mapped to contract tests (24 HTTP endpoints covered T009–T032)
- [ ] All entities from data-model.md have implementation tasks (T048–T061)
- [ ] Tests precede implementation (contract/integration before endpoints)
- [ ] Parallel markers only on independent files
- [ ] Research blocking tasks (R-003, R-008, R-009) surfaced via version placeholders in dependency tasks
- [ ] Research parity & telemetry harness tasks added (T137–T144) covering R-003, R-004, R-005, R-006 (empirical), R-010 (benchmark extension)

---
Generated: 2025-09-28
Aligned with Constitution v1.0.0 (evidence-based, TDD-first, simplicity retained).
