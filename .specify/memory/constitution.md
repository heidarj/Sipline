<!--
Sync Impact Report
Version change: (none prior) → 1.0.0
Modified principles: (initial creation)
Added sections: Core Principles (3), Non-Functional Standards, Development Workflow & Quality Gates, Governance
Removed sections: Template placeholders for Principles 4 & 5 (unused)
Templates requiring updates:
	.specify/templates/plan-template.md → ✅ updated version reference
	.specify/templates/spec-template.md → ✅ no change required (already aligned)
	.specify/templates/tasks-template.md → ✅ no change required (tasks already enforce quality & test discipline)
Deferred TODOs: NONE
-->

# Sipline Project Constitution

## Core Principles

### 1. Non‑Negotiable Code Quality & Test Discipline

All production code MUST be preceded by automated tests (contract, unit, integration) that fail before
implementation (Red‑Green‑Refactor). Every change MUST: (a) include static analysis (linters/formatters),
(b) keep cyclomatic complexity per function low (≤10 unless justified in PR), (c) maintain or raise overall
test coverage (no net negative without explicit rationale), (d) provide clear, intention‑revealing naming and
small focused functions. Dead code, speculative abstractions, and premature optimization are prohibited.
Security, performance, and error‑handling paths MUST be exercised by tests—“tested or it does not exist.”
Rationale: Ensures reliability, lowers long‑term maintenance cost, and makes refactoring safe.

### 2. Evidence‑Based Research & External Knowledge Integration

Before selecting or introducing a technology, pattern, or third‑party dependency, contributors MUST perform
lightweight comparative research (minimum: 2–3 credible sources: official docs, standards, reputable blog or
benchmark). Each decision in `research.md` MUST record: Decision, Rationale, Alternatives Considered,
Trade‑offs. Unverified assumptions MUST be labeled [NEEDS CLARIFICATION] and resolved prior to design lock.
Copy‑pasting code from online sources requires attribution (comment header with URL + license compatibility
confirmation). Rationale: Prevents cargo‑cult adoption, reduces rework, and documents architectural intent.

### 3. Consistent, Accessible & Cohesive User Experience

All user‑facing interactions (CLI commands, API responses, docs, logs, error messages) MUST follow a unified
style: predictable verbs/nouns, consistent casing, structured JSON for machine output, human‑friendly plain
text mode, and stable semantic meaning. Error messages MUST state: what failed, why, and actionable next
step. Accessibility: Text output MUST avoid relying solely on color; docs MUST include concise examples.
Any breaking UX change (output shape, command flag rename) requires a documented migration note. Rationale:
Consistency reduces cognitive load and accelerates user adoption.

## Non‑Functional Standards

Performance: Each feature defines explicit p95 latency or runtime target before implementation; failing to
define is a planning error. Security: Input validation and explicit error handling required—no silent
failures. Observability: Structured logging (level, timestamp, correlation id when applicable) and minimal
metrics (success/failure counts, latency) MUST accompany new externally visible behaviors. Backwards
Compatibility: Public contracts (CLI flags, API schemas) follow semantic versioning discipline—breaking
changes only in MAJOR increments with migration guidance. Simplicity: Prefer the minimal viable abstraction;
escalate complexity only when a concrete, present requirement demands it (document rejected simpler option).

## Development Workflow & Quality Gates

Planning: `/spec` produces testable requirements; unresolved items stay [NEEDS CLARIFICATION] and block
progress to implementation. `/plan` MUST include a Constitution Check mapping each principle to concrete
verifications (e.g., “Tests enumerated before code”, “Research decisions recorded”). Research Phase (Phase 0):
All unknowns closed or explicitly deferred with risk note. Design Phase (Phase 1): Contracts + data model
produced; failing tests authored. Task Generation (Phase 2): Tasks enforce TDD ordering. Implementation (Phase
3+): No task marked complete until associated tests pass. PR Review Checklist MUST include: (1) Test coverage
added, (2) Research evidence present for new tech, (3) UX consistency (naming, error format), (4) No orphan
complexity. Any gate failure blocks merge.

## Governance

Authority: This Constitution supersedes ad‑hoc preferences. Compliance is REQUIRED for merge approval. Review
Cadence: Quarterly governance review (or sooner if principle breach patterns observed). Amendment Process: (1)
Propose change via PR modifying this file, (2) Classify version bump (Patch = wording/clarity; Minor = new or
materially expanded principle/section; Major = removal or incompatible redefinition), (3) Provide migration
impact + examples. Required Approvals: At least 1 maintainer + 1 independent reviewer not authoring the
change. Versioning Policy: Semantic versioning (MAJOR.MINOR.PATCH) applied to governance scope. Compliance
Verification: Automated tooling (linters/tests) + reviewer checklist; unresolved violations require explicit
`JUSTIFICATION:` note in the PR description. Exceptions: Time‑boxed, must include remediation task within the
same PR or next milestone. Archival: Superseded versions retained in git history; no separate archive needed.
Sunset of Principles: Only via MAJOR version with rationale documenting risk mitigation.

**Version**: 1.0.0 | **Ratified**: 2025-09-27 | **Last Amended**: 2025-09-27
