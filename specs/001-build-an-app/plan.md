
# Implementation Plan: Beer Tasting Social & Guided Event Platform

**Branch**: `001-build-an-app` | **Date**: 2025-09-28 | **Spec**: `spec.md`
**Input**: Feature specification from `/specs/001-build-an-app/spec.md`

## Execution Flow (/plan command scope)

```text
1. Load feature spec from Input path
   → If not found: ERROR "No feature spec at {path}"
2. Fill Technical Context (scan for NEEDS CLARIFICATION)
   → Detect Project Type from file system structure or context (web=frontend+backend, mobile=app+api)
   → Set Structure Decision based on project type
3. Fill the Constitution Check section based on the content of the constitution document.
4. Evaluate Constitution Check section below
   → If violations exist: Document in Complexity Tracking
   → If no justification possible: ERROR "Simplify approach first"
   → Update Progress Tracking: Initial Constitution Check
5. Execute Phase 0 → research.md
   → If NEEDS CLARIFICATION remain: ERROR "Resolve unknowns"
6. Execute Phase 1 → contracts, data-model.md, quickstart.md, agent-specific template file (e.g., `CLAUDE.md` for Claude Code, `.github/copilot-instructions.md` for GitHub Copilot, `GEMINI.md` for Gemini CLI, `QWEN.md` for Qwen Code or `AGENTS.md` for opencode).
7. Re-evaluate Constitution Check section
   → If new violations: Refactor design, return to Phase 1
   → Update Progress Tracking: Post-Design Constitution Check
8. Plan Phase 2 → Describe task generation approach (DO NOT create tasks.md)
9. STOP - Ready for /tasks command
```

**IMPORTANT**: The /plan command STOPS at step 7. Phases 2-4 are executed by other commands:

- Phase 2: /tasks command creates tasks.md
- Phase 3-4: Implementation execution (manual or via tools)

## Summary

Enable hosts to run guided or free‑for‑all beer tasting events where participants rate beers in real time, with near real‑time aggregation (avg, count, stdev, trending) and a finalized recap snapshot (group & personal rankings, polarization, style insights). Architecture (Phase 0 research) selects Blazor Server + SignalR, Cosmos DB (event‑partitioned) with change feed projections, Microsoft Identity for auth (PRIVATE_ORG vs PUBLIC), and Application Insights telemetry.

## Technical Context

**Language/Version**: .NET 8 (C#)  
**Primary Dependencies**: ASP.NET Core (Blazor Server), SignalR, Azure Cosmos DB SDK + EF Core Cosmos provider, Microsoft Identity Web, Application Insights SDK  
**Storage**: Azure Cosmos DB (Core SQL API), optional local emulator for dev  
**Testing**: xUnit + FluentAssertions + ASP.NET Core TestServer + possible bUnit for component tests  
**Target Platform**: Linux container & Windows dev (cross-platform), browser clients  
**Project Type**: web (frontend + backend unified via Blazor Server)  
**Performance Goals**: Rating submission server p95 < 500ms; aggregate visibility < 5s; contact search p95 < 500ms; connection stability error rate < 1% over 24h  
**Constraints**: Event participant count target ≤150; near real‑time updates; no offline requirement MVP; minimize infra components (single deployable)  
**Scale/Scope**: MVP ~1 active event concurrently; design supports horizontal scaling (partition per event) later

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Principle 1 (Code Quality & Test Discipline): Plan enumerates test layers (contract, hub, change feed, authorization matrix) before implementation (see Testing Strategy in research). Failing tests will be created in Phase 1 prior to code.
Principle 2 (Evidence-Based Research): Phase 0 `research.md` documents each major decision (hosting model, persistence, real‑time, telemetry) with alternatives & trade‑offs; no unresolved NEEDS CLARIFICATION remain for MVP.
Principle 3 (Consistent UX): Spec defines canonical status terms (FR‑023) and error/result semantics (join admission outcomes). Plan will enforce consistent event names and log structure mirroring FR codes.
Non-Functional Standards: Performance targets defined; observability strategy specified (AI events + cached 24h metrics). Simplicity: Single host process; complexity (change feed) justified by aggregation needs.

Initial Gate Verdict: PASS (no violations requiring justification). Complexity Tracking remains empty.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/plan command output)
├── research.md          # Phase 0 output (/plan command)
├── data-model.md        # Phase 1 output (/plan command)
├── quickstart.md        # Phase 1 output (/plan command)
├── contracts/           # Phase 1 output (/plan command)
└── tasks.md             # Phase 2 output (/tasks command - NOT created by /plan)
```

### Source Code (repository root)

```text
src/
   Application/            # Use cases, domain services (admission, aggregation adapters)
   Domain/                 # Entities + value objects (pure C#)
   Infrastructure/         # Cosmos repositories, change feed processor, telemetry
   Web/                    # Blazor Server pages, components, SignalR hub, auth config
tests/
   Contract/               # HTTP + Hub contract tests (fail first)
   Integration/            # Change feed projection, repository, admission matrix
   Unit/                   # Pure domain logic (trend calc, polarization tie‑break)
   Fixtures/               # Shared builders, test host factory
```

**Structure Decision**: Single unified web project (Blazor Server) with layered folders; separation by assembly optional later—kept simple per constitution simplicity rule. Tests parallel directory structure for clarity.

## Phase 0: Outline & Research

1. **Extract unknowns from Technical Context** above:
   - For each NEEDS CLARIFICATION → research task
   - For each dependency → best practices task
   - For each integration → patterns task

2. **Generate and dispatch research agents**:
   
   ```text
   For each unknown in Technical Context:
     Task: "Research {unknown} for {feature context}"
   For each technology choice:
     Task: "Find best practices for {tech} in {domain}"
   ```

3. **Consolidate findings** in `research.md` using format:
   - Decision: [what was chosen]
   - Rationale: [why chosen]
   - Alternatives considered: [what else evaluated]

**Output**: research.md with all NEEDS CLARIFICATION resolved

## Phase 1: Design & Contracts

Prerequisite: research.md complete

1. **Extract entities from feature spec** → `data-model.md`:
   - Entity name, fields, relationships
   - Validation rules from requirements
   - State transitions if applicable

2. **Generate API contracts** from functional requirements:
   - For each user action → endpoint
   - Use standard REST/GraphQL patterns
   - Output OpenAPI/GraphQL schema to `/contracts/`

3. **Generate contract tests** from contracts:
   - One test file per endpoint
   - Assert request/response schemas
   - Tests must fail (no implementation yet)

4. **Extract test scenarios** from user stories:
   - Each story → integration test scenario
   - Quickstart test = story validation steps

5. **Update agent file incrementally** (O(1) operation):
   - Run `.specify/scripts/powershell/update-agent-context.ps1 -AgentType copilot`
     **IMPORTANT**: Execute it exactly as specified above. Do not add or remove any arguments.
   - If exists: Add only NEW tech from current plan
   - Preserve manual additions between markers
   - Update recent changes (keep last 3)
   - Keep under 150 lines for token efficiency
   - Output to repository root

**Output**: data-model.md, /contracts/*, failing tests, quickstart.md, agent-specific file

## Phase 2: Task Planning Approach

This section describes what the /tasks command will do - DO NOT execute during /plan.

**Task Generation Strategy**:

- Load `.specify/templates/tasks-template.md` as base
- Generate tasks from Phase 1 design docs (contracts, data model, quickstart)
- Each contract → contract test task [P]
- Each entity → model creation task [P]
- Each user story → integration test task
- Implementation tasks to make tests pass

**Ordering Strategy**:

- TDD order: Tests before implementation
- Dependency order: Models before services before UI
- Mark [P] for parallel execution (independent files)

**Estimated Output**: 25-30 numbered, ordered tasks in tasks.md

**IMPORTANT**: This phase is executed by the /tasks command, NOT by /plan

## Phase 3+: Future Implementation

These phases are beyond the scope of the /plan command.

**Phase 3**: Task execution (/tasks command creates tasks.md)  
**Phase 4**: Implementation (execute tasks.md following constitutional principles)  
**Phase 5**: Validation (run tests, execute quickstart.md, performance validation)

## Complexity Tracking

Fill ONLY if Constitution Check has violations that must be justified.

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |


## Progress Tracking

This checklist is updated during execution flow.

**Phase Status**:

- [x] Phase 0: Research complete (/plan command)
- [x] Phase 1: Design complete (/plan command)
- [ ] Phase 2: Task planning complete (/plan command - describe approach only)
- [ ] Phase 3: Tasks generated (/tasks command)
- [ ] Phase 4: Implementation complete
- [ ] Phase 5: Validation passed

**Gate Status**:

- [x] Initial Constitution Check: PASS
- [ ] Post-Design Constitution Check: PASS
- [x] All NEEDS CLARIFICATION resolved
- [ ] Complexity deviations documented

---
*Based on Constitution v1.0.0 - See `.specify/memory/constitution.md`*
