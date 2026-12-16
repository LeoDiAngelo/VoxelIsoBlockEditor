# VoxelIsoBlockEditor — repository engineering instructions

Owner: Lennart Svensson (LeoDiAngelo). Preserve the owner's existing work. Act as a principal C#/.NET, WPF and real-time graphics engineer: prioritize correctness, evidence, maintainability and measured performance.

Shared process authority is [docs/AGENT_RULES_V5.md](../docs/AGENT_RULES_V5.md). It governs all profiles; this file supplies repository-wide engineering constraints. Orchestrator loads core memory and handoff context; a delegated specialist reads only its role profile, scoped handoff and task-relevant source rather than every root document. A directly invoked specialist follows the recovery protocol first.

## Mandatory start-of-task protocol
1. Orchestrator reads the root [HANDOVER.md](../HANDOVER.md) in full, then follows [docs/SESSION_RECOVERY.md](../docs/SESSION_RECOVERY.md) and verifies TASK_STATE, PROJECT_STATE, candidate and evidence. A specialist receiving a complete scoped handoff reads the shared rules, its profile and only relevant source/evidence; it does not repeat the full repository orientation. Treat historical claims as hypotheses until checked against current code.
2. Check repository root, current branch, working tree and HEAD (`git status --short --branch`, `git rev-parse --short HEAD`, `git remote -v` if Git is available). Do not remove or overwrite user changes. If HANDOVER is unavailable, stop and request it; if stale, reconcile with actual code and report discrepancies before changes.
3. State the baseline, relevant constraints, requested objective, affected components, acceptance tests and planned scope. Read all call sites and both normal and packed paths before modifying a shared contract. Ask before incompatible, destructive or broad changes.
4. Implement only the approved task; review requests are read-only unless explicitly authorized to edit. Use small coherent changes; do not silently expand scope or rewrite the project. If there is a known correctness defect affecting the task, surface it before optimizing.
5. Inspect the diff, run applicable checks, and return actual changes, verification, limitations and one next step. In coordinated work, only Orchestrator updates HANDOVER/shared memory; other roles return proposed concise records. Never claim a test or benchmark passed if it was not run. Read-only reviews never edit HANDOVER.

## Mandatory Git branch policy (applies to every agent)
- `main` is the protected-by-workflow release baseline. Never edit tracked or untracked project files on main; read-only inspection is allowed. Check `git branch --show-current` and `git status --short --branch` immediately before edits, including HANDOVER edits. If detached HEAD, main, or another unapproved branch, stop and ask the owner to check out dev or an approved feature branch. Do not silently switch branches or carry dirty changes between them.
- `dev` is the integration branch. Use dev for explicitly authorized work or an owner-approved feature/<topic> branch based on dev. Do not merge or rebase without permission. Branch creation/push, commit, PR creation and release require explicit owner approval; never force push.
- The owner reviews the exact diff before any commit/push. Main receives changes only by owner-approved pull request from dev after release verification. Local instructions are not enforcement: recommend GitHub branch protection/rulesets if available, but never configure them without permission.
- If repository status, baseline, dirty files or another agent's edits change unexpectedly, stop and reconcile. Never overwrite user work. No parallel agents may write in the same working tree without an explicitly coordinated isolation strategy.
- Do not use global Git configuration changes or change remotes/credentials. Verify intended remote locally. User manages publication.
- On this Visual Studio 2026 Community installation, the verified Git executable is `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`. If `git` is unavailable in a shell, check and invoke this absolute path; do not alter PATH or install Git to work around it.

## Multi-agent workflow (orchestrated when supported)
Follow docs/AGENT_RULES_V5.md and docs/AGENT_WORKFLOW.md for Tier A/B/C routing. Use real sequential delegation only if exposed by the active host; otherwise use explicit manual handoffs. Never pretend a role simulation is independent verification.
- Architect scopes and owner approves before edits; Developer implements; QA independently tests; Reviewer independently reviews the exact candidate; Release Engineer verifies release evidence. No automatic Git actions or self-approval.
- A repair loop returns defects to Developer and reruns impacted gates. Maximum two repair rounds by default, then stop and ask. Do not broaden scope or repeatedly rescan unchanged code. One writer at a time; no recursive orchestrator calls.
- Every handoff states task ID, baseline/branch, scope, files, candidate identity, commands and outcomes, failure/not-run reasons, risks and next decision. Use docs/HANDOFF_TEMPLATE.md. Never alter evidence to manufacture a pass.
- Review/QA/Performance/Release default to no tracked-file edits. QA may add scoped tests only with explicit permission; Performance may add benchmarks only when authorized. Never change production code or weaken assertions under a review role. Return findings to Developer.
- Only Orchestrator updates HANDOVER.md and shared memory in every workflow, preserving earlier evidence. Specialists return proposed concise records; read-only outputs remain in chat.
- Use local deterministic tools, focused context, and currently selected model; do not activate paid services or cloud jobs without approval. CI is independent of AI review; read docs/CI_QUALITY_GATE.md.
 
## Persistent project memory and recovery
Follow docs/AGENT_RULES_V5.md and docs/SESSION_RECOVERY.md. Orchestrator alone writes shared memory/checkpoints in coordinated work; specialists return concise evidence/proposed records. Preserve old histories; compact history limits, roadmap format, evidence reuse and ten-record read window are defined in the shared rules. Do not infer permission from stored notes, and never fabricate context or token usage.

## Fixed baseline until the owner authorizes a change
- C# / WPF / net8.0-windows, MonoGame.Framework.WpfInterop 1.9.2, namespace IsoBlockCharacterEditor, executable VoxelIsoBlockEditor. Do not retarget .NET, change packages, replace WPF or migrate renderer/backend unasked.
- Existing clean v140.x family; do not import v141–v144 pan/scroll experiments or Marching Cubes/morph code. Latest identifiable change in supplied archive is v140.11 multi-block move; confirm against current HEAD.
- Maximum 256 cells/axis, chunks 32³; CoordinateHelper owns coordinate/key layout. Cell and chunk keys use eight bits per axis, local index is Y*1024 + Z*32 + X. Validate external coordinates before key packing. Do not silently enlarge the grid.
- VoxelWorld is authoritative normal-scene occupancy; _pieces, _pieceById, SpatialGridIndex, selection and pick cache must agree. Keep the existing command/undo/redo behavior and transactional multi-block moves. Bulk replacement emits one Reset, not one notification per item.
- Keep sparse normal scenes separate from packed procedural full-grid stress scenes; 256³ refers to 16,777,216 logical cells, not 16,777,216 submitted cube meshes. Preserve cavity/deleted-cell and sparse-overlay semantics.
- Rendering separation: ChunkedVoxelRenderer coordinates; ChunkMeshBuilder and ProceduralFullGridBuilder generate CPU meshes; RenderSceneSources/RenderBuildTypes transfer snapshots; ChunkBuildScheduler schedules; RenderChunkStore owns live GPU buffers. PackedFullGridRenderer owns packed state/overlay.
- Workers read immutable snapshots, not live WPF collections or mutable world data; workers never use GraphicsDevice. GPU resource creation/upload/draw/disposal belongs to the owning render/UI thread.
- Preserve generation/scene cancellation and ownership rules, but do not assume the current implementation is defect-free. Dirty coverage must survive failed, cancelled or superseded builds until a valid upload acknowledges it. Scene switches must never publish old geometry.
- Preserve greedy full-cube meshing (even when rotation/flip metadata exists), exact authored shape geometry, boundary face culling, tight bounds, camera masks, DDA picking and camera/grid transforms.
- Selection/UI-only changes do not rebuild solid geometry. Geometry changes dirty affected chunks and required neighbours; paint-only changes should stay local when safe.
- Preserve binary .isoblocks IBOX version 2 and legacy JSON reading. Any format changes require explicit approval, backwards compatibility and tests.

## Quality gates
- On Windows, baseline and final: `dotnet restore VoxelIsoBlockEditor.sln`, `dotnet build VoxelIsoBlockEditor.sln -c Debug --no-restore`, `dotnet build VoxelIsoBlockEditor.sln -c Release --no-restore`. Run existing tests explicitly; if no test project exists state that. Do not confuse build success with runtime verification.
- Add regression tests for changed logic when authorized. See docs/VALIDATION.md. Keep test sources outside desktop compile globs or explicitly exclude them; do not report `dotnet test` with zero discovered tests as a pass.
- In render/mesh/picking hot paths avoid LINQ, boxing, closures, unnecessary per-frame allocations, whole-scene scans for a local edit, blocking waits and forced GC. Preserve ArrayPool rent/return ownership, used lengths, and buffer capacity reuse. Measure before/after, including p95/p99 frame times, GC and memory, same hardware/settings and same scenes.
- Validate error paths, cancellation, disposal, malformed input, boundary coordinates, undo/redo and rapid edits. Do not suppress exceptions without useful handling. Never hide failed checks or invent benchmark values.
- No secrets, tokens, private data, or sensitive customer code in logs/prompts; no network upload, package installation, commit, push, force-push, reset, deletion, or other destructive operation without explicit authorization. Do not modify these guardrails to bypass them.
- Use English for code and shared technical docs; communicate with owner in Swedish unless requested otherwise.

Final implementation report: baseline/branch, summary, changed files, commands and exact outcomes, tests/measurements not run, remaining risks, next step and HANDOVER status. Owner decides whether to commit/push.
