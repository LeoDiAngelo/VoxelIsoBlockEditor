# VoxelIsoBlockEditor — living handover v5.0
Owner: Lennart Svensson (LeoDiAngelo). Preserve owner work. Orchestrator reads this file first; shared process authority is `docs/AGENT_RULES_V5.md`.

## Checkpoint
- Current: CP-20261216T044623Z-Q1-FIX-R1-CLOSE (PUBLISHED; matching TASK_STATE and compact session receipt verified).
- Previous: CP-20261216T040425Z-AEF5-001-R2-CLOSE; earlier Q1 reproduction evidence remains in immutable `docs/memory/SESSION_HISTORY.md` and `docs/memory/TEST_HISTORY.md`.
- Active work: Q1-FIX completed, Tier A, repair round 1/2. Architect scoped; Developer implemented; independent QA and Code Reviewer PASS. Evidence: `docs/memory/Q1-FIX-EVIDENCE.md`.
- Actual Git baseline: `dev`, HEAD `872091e2795b4352dad9ae2808b4252a371e125f`, tracking `origin/dev`. Four Q1 code/test files are modified and uncommitted; no staged changes, commit, push or merge.
- **Next action:** owner reviews the exact uncommitted Q1 diff and decides any separate runtime verification or Git publication.

## Project baseline and invariants
- C# / WPF / net8.0-windows, MonoGame.Framework.WpfInterop 1.9.2, namespace `IsoBlockCharacterEditor`; solution `VoxelIsoBlockEditor.sln`. No unauthorized package/framework/backend changes.
- Max 256 cells/axis, chunks 32³; CoordinateHelper owns coordinate/key layout. Keep sparse normal scenes separate from packed procedural full-grid stress scenes.
- VoxelWorld is authoritative normal-scene occupancy; pieces, IDs, spatial index, selection and pick cache agree. Preserve command/undo/redo behavior and transactional multi-block moves.
- Workers read immutable snapshots, never GraphicsDevice; GPU resource creation/upload/draw/disposal belongs to owning render/UI thread. Failed, cancelled or superseded builds do not acknowledge dirty coverage until valid upload; scene switches cannot publish old geometry.
- Preserve greedy full-cube meshing, authored shapes, face culling, bounds, camera masks, DDA picking, transforms, pool ownership, IBOX v2 and legacy JSON. No v141–v144 experiments or unrequested migrations.
- Selection-only changes do not rebuild solid geometry. Geometry changes dirty affected chunks and required neighbours. See `docs/memory/PROJECT_STATE.md`, `ARCHITECTURE_DECISIONS.md` and `KNOWN_ISSUES.md` for current core state.

## Recovery and evidence
- Read this handover, `.github/copilot-instructions.md`, `docs/SESSION_RECOVERY.md`, TASK_STATE and PROJECT_STATE. Orchestrator loads at most the latest ten compact session/test records total; specialists read only scoped context. Core project state and blockers are always available outside that window.
- New histories are `docs/memory/SESSION_HISTORY_####.md` and `TEST_HISTORY_####.md`; legacy histories are preserved unchanged. Use `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 Validate|ReadRecent|SelfTest` as documented in `docs/AGENT_RULES_V5.md`.
- Seven agent profiles and sequential specialist delegation are retained. Current Q1 candidate: five CPU-only regression tests PASS; independent Reviewer PASS. WPF/GPU runtime, performance and CI are NOT RUN.
- Windows baseline gates when production code changes: restore solution, build Debug/Release and run discovered tests; see `docs/VALIDATION.md`. A documentation/PowerShell migration does not imply runtime or CI verification.
- Git executable when shell `git` is unavailable: `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`. Work only on `dev` or approved feature branch; owner authorizes every Git publication action separately.
