# Sipline

Beer Tasting Social & Guided Event Platform

## Documents

- Feature Spec: `specs/001-build-an-app/spec.md`
- Implementation Plan: `specs/001-build-an-app/plan.md`
- Research & Evidence: `specs/001-build-an-app/research.md`
- Data Model: `specs/001-build-an-app/data-model.md`
- Quickstart Validation: `specs/001-build-an-app/quickstart.md`
- Tasks: `specs/001-build-an-app/tasks.md`
- Constitution: `.specify/memory/constitution.md`

## Solution Structure

```text
src/
  Domain/
  Application/
  Infrastructure/
  Web/

tests/
  Unit/
  Contract/
  Integration/
  Fixtures/
```

## Development

1. .NET SDK pinned via `global.json` (10 RC) with fallback strategy (matrix includes .NET 8 in CI).
2. TDD-first: add failing contract tests before implementing endpoints.
3. Research tasks R-003/R-004/R-005/R-006/R-008/R-009/R-010 tracked in `research.md` with corresponding implementation or test harness tasks (T137–T144).
4. Telemetry dual pipeline (OpenTelemetry + Application Insights) implementation deferred until TelemetryConfigurator (T139).

## Build

Run all tests:

```bash
 dotnet test
```

(Performance and load test harness docs will appear under `perf/` as tasks progress.)

## License

TBD
