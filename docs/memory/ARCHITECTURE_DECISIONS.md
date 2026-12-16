# Architecture decision log

Initial constraints from README, project code and historical verification notes; do not imply new owner approval. Add new records with ID, date, proposal/accepted/superseded status, evidence, approval reference, alternatives, consequences and validation. Never erase decisions; owner approval is required for incompatible changes.

| ID | Status | Decision / source |
|---|---|---|
| ADR-001 | Inherited baseline | .NET 8 Windows WPF, WpfInterop 1.9.2; preserve stack unless approved. csproj/README. |
| ADR-002 | Inherited baseline | 256³ grid max, 32³ chunks, CoordinateHelper layout. |
| ADR-003 | Inherited baseline | Normal sparse scene and packed procedural full grid separate. |
| ADR-004 | Inherited baseline | CPU mesh workers use snapshots; GPU resources belong to owning render/UI thread. Verify implementation. |
| ADR-005 | Inherited baseline | Keep IBOX v2 and legacy input compatibility; test actual v1/JSON fixtures. |
| ADR-006 | Inherited baseline | Keep v140.x family, no v141–144 experiments or unrequested migrations. |
| ADR-007 | Workflow policy | dev integration; main release only, owner authorizes Git operations separately. |
| ADR-008 | Workflow policy | One writer, sequential roles, owner controls scope; repository-local checkpoint memory, no automatic cloud usage. |
| ADR-009 | Accepted 2026-12-16, owner-approved AEF5-001 | Keep seven delegated roles; centralize shared rules; Orchestrator alone writes shared memory. New histories are append-only (≤100 posts/file; ≤2 lines and ≤300 chars/post); read latest ten total. Maintain a 10–15-task incremental roadmap and retain current state/blockers outside history. Evidence: `docs/memory/AEF5-001-EVIDENCE.md`. |
