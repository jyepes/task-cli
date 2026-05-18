# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]

**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., Python 3.11, Swift 5.9, Rust 1.75 or NEEDS CLARIFICATION]

**Primary Dependencies**: [e.g., FastAPI, UIKit, LLVM or NEEDS CLARIFICATION]

**Storage**: [if applicable, e.g., PostgreSQL, CoreData, files or N/A]

**Testing**: [e.g., pytest, XCTest, cargo test or NEEDS CLARIFICATION]

**Target Platform**: [e.g., Linux server, iOS 15+, WASM or NEEDS CLARIFICATION]

**Project Type**: [e.g., library/cli/web-service/mobile-app/compiler/desktop-app or NEEDS CLARIFICATION]

**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]

**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]

**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Verify compliance with the [project constitution](.specify/memory/constitution.md) (v1.0.0):

- [ ] **I. Language & Runtime** — feature uses only .NET 10 / C#; TFM is `net10.0`.
- [ ] **II. Flat Structure** — source organized under `commands/`, `db/`, `utils/` only;
      no new top-level folders without a Complexity Tracking entry.
- [ ] **III. Code Style** — PascalCase for types/methods, camelCase for locals;
      file names match primary type.
- [ ] **IV. Error Handling** — top-level catch in every command handler; no stack traces
      to user; exit code 0/1 enforced.
- [ ] **V. Unit Testing** — all business logic has at least one test; tests run with
      `dotnet test`; DB tests use temp/in-memory SQLite.
- [ ] **VI. No Unnecessary Deps** — no new NuGet packages without documented justification;
      allowed without approval: `Microsoft.Data.Sqlite`, `System.CommandLine`, `xUnit`.
- [ ] **VII. Terminal Output** — lists rendered as aligned tables; colors only for status
      and priority; errors to `stderr`.
- [ ] **VIII. SQLite Storage** — data file at `~/.task-cli/tasks.db`; directory
      auto-created on first run; schema via idempotent DDL.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# task-cli flat structure (Constitution II)
commands/       ← one .cs file per CLI command
db/             ← schema creation, queries, migrations
utils/          ← shared helpers (formatting, parsing, etc.)

tests/          ← xUnit project mirroring source layout
├── commands/
├── db/
└── utils/
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
