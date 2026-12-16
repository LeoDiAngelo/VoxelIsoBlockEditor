# VoxelIsoBlockEditor — living handover
Owner: Lennart Svensson (LeoDiAngelo)
Initialized from supplied archive, 2026-12-15; engineering-agent pack v4 prepared 2026-12-16. **Read this file first on every task.**

## Latest published checkpoint
- ID: CP-20261216T025428Z-Q1-001-CLOSE (PUBLISHED; verify matching TASK_STATE and SESSION_HISTORY markers before resuming).
- Read docs/SESSION_RECOVERY.md and docs/memory/TASK_STATE.md immediately after repository instructions. Verify matching publication markers in docs/memory/SESSION_HISTORY.md before resuming.
- Previous checkpoint: CP-20261216T023838Z-Q1-001-DEV-R2 (PUBLISHED; preserved in SESSION_HISTORY).
- Next: Q1-001 test-project setup and expected-red regression tests are complete; QA and Code Reviewer reviewed the frozen test candidate. The known P1 dirty-coverage production defect remains unfixed. Await owner decision before authorizing any production fix or further repair.
- Update this pointer and next action only through the authorized single-writer checkpoint protocol. Preserve the baseline and earlier session records.

## Baseline and evidence
Archive: VoxelIsoBlockEditor-main.zip, archive commit comment dc10b57626244bd69dfea99f80fb5e57afb30a46. Latest historical verification note v140.11 (multi-block move); do not conflate README/v140.9 or old AAA_STATUS.md v89-v95 with current state. Live Git was verified on 2026-12-16: branch `dev`, HEAD `d46b1c6`, tracking `origin/dev`; `d46b1c6` is a memory-only commit after `73dcc77`. Current working tree contains the uncommitted Q1 code/test candidate and checkpoint documentation changes; no commit, push or merge was made. Visual Studio Git executable verified at `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`; use its absolute path if `git` is unavailable in the shell, without changing PATH or installing Git.

Read in order: this file → .github/copilot-instructions.md → docs/SESSION_RECOVERY.md → docs/memory/TASK_STATE.md → docs/memory/PROJECT_STATE.md → relevant memory/evidence → README.md → docs/QUALITY_REVIEW.md → docs/VALIDATION.md → affected source and relevant historical notes. Start with versions/AAA_VERIFICATION_v140_3_WPF_RENDERER_ARCHITECTURE_REFACTOR.txt, AAA_VERIFICATION_v140_5_WPF_VIEWPORT_COMPONENT_REFACTOR.txt, AAA_VERIFICATION_v140_10_WPF_GREEDY_CUBE_CAVITY_DISPOSE_README.txt and AAA_VERIFICATION_v140_11_MULTI_BLOCK_MOVE_TRANSACTION.txt (same folder). Historical verification notes are not fresh runtime evidence.

Stack: .NET 8 Windows / WPF / MonoGame.Framework.WpfInterop 1.9.2; namespace IsoBlockCharacterEditor. Primary solution VoxelIsoBlockEditor.sln. Grid max 256³, chunk 32³, 8-bit-per-axis keys; packed mode is procedural surface rendering, distinct from sparse scene. No v141–v144 pan/scroll work, no unrequested framework upgrade.

## Branch policy and workflow
Work only on dev or an explicitly approved feature branch; main is release-only. Verify branch/dirty state before every edit. Read docs/AGENT_WORKFLOW.md. Seven profiles are configured, including Orchestrator. Use verified sequential delegation when the host supports it; otherwise use separate sessions and manual handoffs.
Host verification: Visual Studio 2026 version 18.13.1 with the new Copilot Chat experience completed an actual automatic delegation to Architect and returned its README review for DELEGATION-SMOKE-001. See EV-20261216T003400Z-SETUP-002; this records the observed call/result and owner-confirmed host version, not a claim about all host versions.
Current implementation task: Q1-001, Developer repair round 2/2, QA, and Code Reviewer are complete. See the latest checkpoint and evidence records below. The production dirty-coverage correction remains outside the owner's authorization.

## Current state
- Latest live candidate verification: 2026-12-16, branch `dev`, HEAD `d46b1c645d555340bdca947387b9697eee26e77d`; five tracked code/project files modified and two test files untracked, plus checkpoint documentation changes. Q1-001 repair round 2/2 added test-only worker-completion instrumentation and deterministic regression assertions; no dirty-coverage production fix.
- Current stage: Developer implementation, QA and Code Reviewer complete. Exactly two tests are discovered; both intentionally fail on missing dirty coverage (sparse chunk coverage and packed cavity geometry). Developer reports baseline/final Debug and Release builds passed; final QA reran the two expected-red tests. The test-candidate review passed; application correctness remains blocked by the known P1 defect. Evidence and hashes are in `docs/memory/TASK_STATE.md` and `docs/memory/TEST_HISTORY.md`.
- Existing features: editor commands, shape library, normal and packed scenes, save/load, async CPU mesh build, GPU chunk stores, picking and instrumentation.
- Architecture and known risks are described in docs/QUALITY_REVIEW.md. The initial archive had no formal test project; Q1-001 has since added an xUnit project. The current two tests reproduce the still-unfixed issue. No WPF/GPU runtime, GPU timing or measured 60-FPS result is established here.
- Windows restore and baseline Debug/Release builds were reported successful by Developer; baseline builds had one existing NETSDK1206 warning each. Final candidate Debug/Release solution builds were reported successful with zero warnings/errors. QA did not repeat the full builds. Do not treat build results as production correctness or runtime verification.
- Q1-001: deterministic sparse and packed dirty-coverage tests are implemented and expected-red. No production fix is authorized in this task; owner decision is needed before addressing the production dirty-coverage defect.

## Pending work (not completed)
1. Q1: owner decision on a production dirty-coverage fix after QA/Reviewer examine the expected-red sparse and packed regressions.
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
- CI workflow is provided but has not run. At package preparation, build, automated tests, GUI/GPU runtime and host delegation were unverified. The host’s Architect delegation/result return was subsequently verified for DELEGATION-SMOKE-001; see EV-20261216T003400Z-SETUP-002. The initial archive had no test project; see docs/CI_QUALITY_GATE.md.

Shared project memory lives in docs/memory/. At safe milestones, publish a checkpoint if authorized, including incomplete operations and gate evidence. If context is low or host cannot delegate, return a manual recovery/handoff prompt. No claim of automatic session startup or full conversational recall.
