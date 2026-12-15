# VoxelIsoBlockEditor — living handover
Owner: Lennart Svensson (LeoDiAngelo)
Initialized from supplied archive, 2026-12-15; engineering-agent pack v4 prepared 2026-12-16. **Read this file first on every task.**

## Latest published checkpoint
- ID: CP-INIT-V4 (package snapshot; local installation still unverified).
- Read docs/SESSION_RECOVERY.md and docs/memory/TASK_STATE.md immediately after repository instructions. Verify matching publication markers in docs/memory/SESSION_HISTORY.md before resuming.
- Next: owner installs/reconciles on dev and verifies local baseline and delegation; Orchestrator proposes a scoped Q1 plan. Do not infer approval or live results from this initial record.
- Update this pointer and next action only through the authorized single-writer checkpoint protocol. Preserve the baseline and earlier session records.

## Baseline and evidence
Archive: VoxelIsoBlockEditor-main.zip, archive commit comment dc10b57626244bd69dfea99f80fb5e57afb30a46. Latest historical verification note v140.11 (multi-block move); do not conflate README/v140.9 or old AAA_STATUS.md v89-v95 with current state. Archive has no .git history; verify current local HEAD and branch. No source changes have been made by the instruction-pack author. This handover is newly created; no original handover was supplied.

Read in order: this file → .github/copilot-instructions.md → docs/SESSION_RECOVERY.md → docs/memory/TASK_STATE.md → docs/memory/PROJECT_STATE.md → relevant memory/evidence → README.md → docs/QUALITY_REVIEW.md → docs/VALIDATION.md → affected source and relevant historical notes. Start with versions/AAA_VERIFICATION_v140_3_WPF_RENDERER_ARCHITECTURE_REFACTOR.txt, v140_5_WPF_VIEWPORT_COMPONENT_REFACTOR.txt, v140_10_WPF_GREEDY_CUBE_CAVITY_DISPOSE_README.txt and v140_11_MULTI_BLOCK_MOVE_TRANSACTION.txt (same folder). Historical verification notes are not fresh runtime evidence.

Stack: .NET 8 Windows / WPF / MonoGame.Framework.WpfInterop 1.9.2; namespace IsoBlockCharacterEditor. Primary solution VoxelIsoBlockEditor.sln. Grid max 256³, chunk 32³, 8-bit-per-axis keys; packed mode is procedural surface rendering, distinct from sparse scene. No v141–v144 pan/scroll work, no unrequested framework upgrade.

## Branch policy and workflow
Owner has shown dev checked out and successfully published to origin in Visual Studio. This is historical UI evidence, not a live check of the repository. Work only on dev or an explicitly approved feature branch; main is release-only. Verify branch/dirty state before every edit. Read docs/AGENT_WORKFLOW.md. Seven profiles are configured, including Orchestrator. Use verified sequential delegation when the host supports it; otherwise use separate sessions and manual handoffs.
Current task: SETUP-001 — install v4 instruction pack on dev, review documentation/configuration-only diff, then owner decides commit/push. No production changes or test passes claimed. Do not overwrite any local handover entries from subsequent work.

## Current state
- Existing features: editor commands, shape library, normal and packed scenes, save/load, async CPU mesh build, GPU chunk stores, picking and instrumentation.
- Architecture and known risks are described in docs/QUALITY_REVIEW.md. No formal test project supplied. No .NET SDK present in review environment; no build, automated tests, Windows/WPF run, GPU timing or claims of 60 FPS verified by this review.
- Existing Windows build status is UNKNOWN until baseline is built locally. Do not treat Error List 0 as proof of compile success.
- First priority: review/reproduce pending-build dirty coverage issue before any broad performance work. Do not fix it without agreed scope and baseline.

## Pending work (not completed)
1. Q1: deterministic test of superseded in-flight dirty/full build (normal and packed); ensure dirty work remains until acknowledged and partial results converge.
2. Q2: fault/cancellation recovery, observable worker exceptions, GPU upload failure handling.
3. Q3: bounded, defensive scene parser; atomic save; failed load must preserve prior scene. Preserve IBOX v1/v2 and JSON support subject to actual compatibility tests.
4. Q4: command/occupancy invariants, palette exhaustion and malformed input regressions.
5. Q5: WPF/MonoGame lifecycle and resize/reload checks.
6. Establish automated regression suite and reproducible performance baseline before further optimizing. See validation matrix.

## Session exit record (use in SESSION_HISTORY; keep this handover concise)
- Date, agent/model (if known), branch, base/current revision:
- Objective and acceptance criteria:
- Files changed and rationale:
- Invariants preserved / consciously changed with owner approval:
- Commands actually run and exact outcomes (test counts, logs):
- Tests or manual checks not run and why:
- Performance evidence (hardware, resolution, scenario, before/after; or N/A):
- Open risks, blockers, user changes preserved:
- Next concrete action:
- Git status (no commit/push unless explicitly authorized):

Record initial state: instruction pack v4 prepared; orchestrator, six specialist profiles and proposed Windows CI gate added; no code changes; static review only; owner to install rules, start a read-only review and establish Windows baseline.

## v4 setup note
- This is an instruction-package replacement, not a new code release. Preserve any newer local HANDOVER entries before replacing.
- CI workflow is provided but has not run. Build, automated tests, GUI/GPU runtime and delegation on the owner’s installation remain unverified. No test project existed in supplied solution; see docs/CI_QUALITY_GATE.md.

Shared project memory lives in docs/memory/. At safe milestones, publish a checkpoint if authorized, including incomplete operations and gate evidence. If context is low or host cannot delegate, return a manual recovery/handoff prompt. No claim of automatic session startup or full conversational recall.
