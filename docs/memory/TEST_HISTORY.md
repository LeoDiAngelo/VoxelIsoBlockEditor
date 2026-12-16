# Test and validation evidence — append-only

## EV-INIT-V4
- Checkpoint: CP-INIT-V4; task SETUP-001; package preparation
- Candidate: supplied archive baseline and instruction package; live repository unknown
- Production restore/build Debug/Release: NOT RUN
- Automated tests: NOT RUN; no formal test project in supplied solution; actual discovered/passed counts unknown, not zero-success
- WPF/GPU/manual smoke: NOT RUN
- Performance: NOT RUN
- CI: NOT RUN
- Live agent delegation: NOT RUN
- Static source review: see ../QUALITY_REVIEW.md; not a runtime test or exhaustive audit

## EV-20261216T003400Z-SETUP-002
- Checkpoint: CP-20261216T003400Z-Q1-001; task SETUP-002; 2026-12-16.
- Candidate baseline before documentation edits: repository `C:\Users\svele\source\repos\VoxelIsoBlockEditor`, branch `dev`, HEAD `b6c18ab`, clean and tracking `origin/dev`.
- Git verification: PASS. Checked the supplied Visual Studio Git path exists, then invoked it with `-C <repo>` for `rev-parse --show-toplevel`, `branch --show-current`, `rev-parse --short HEAD`, `status --short --branch`, and `remote -v`. Results: expected repo root; `dev`; `b6c18ab`; `## dev...origin/dev`; origin fetch/push URL `https://github.com/LeoDiAngelo/VoxelIsoBlockEditor.git`.
- Executable: `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`; no PATH modification or installation.
- Automatic delegation/result return: PASS for this host session. Parent invoked `functions.task` with agent type `architect`, name `Architect`, synchronous mode, for read-only review of README.md (DELEGATION-SMOKE-001); specialist returned its findings. Owner confirmed Visual Studio 2026 version 18.13.1 and accepted the delegation verification. This is not a claim about every host/version.
- Documentation review results: three P2 observations returned (unverified 60-FPS/performance claim; imprecise absolute Draw wording; unverified absolute stale-geometry guarantees). No code changes or review fixes requested.
- Documentation-only edits: approved filenames corrected and host/Git/checkpoint facts recorded. SHA-256 candidate hashes will be reported in the completion handoff; not stored here to avoid self-referential hashes of the checkpoint files.
- Verification note: the first post-edit diff-check command used a mistakenly abbreviated path that omitted `Team Explorer` and did not execute. Confirmed the documented full path exists, then reran `git status --short --branch`, `git diff --check` and `git diff --stat` successfully with the corrected path.
- Windows restore/build: NOT RUN; unit tests/Q1 reproduction: NOT RUN; WPF/GPU/performance/CI: NOT RUN. The approved Q1-001 work has not started.
- Status: Git/delegation evidence PASS; production validation NOT RUN and outside this docs-only task. No commit, push or merge.

## Subsequent evidence format
- Evidence ID, checkpoint ID, task ID, actual date/time, role and delegation mode
- Candidate identity (branch, HEAD, staged/unstaged/new-file inputs, hashes if verified)
- Exact command, executable/project/configuration, environment and exit code
- Expected/actual result, discovered/executed/passed/failed/skipped counts where applicable
- PASS / FAIL / BLOCKED / NOT RUN / N/A with rationale
- Log location (redacted), relevant manual or performance measurement details
- Scope and limitations; supersedes evidence ID if applicable (do not delete earlier record)

Never store secrets or raw sensitive logs. Actual test output is authoritative. Record unavailable checks as NOT RUN/BLOCKED, not PASS; a candidate change may make this evidence stale.

## EV-20261216T023838Z-Q1-001-DEV-R2
- Checkpoint: CP-20261216T023838Z-Q1-001-DEV-R2; task Q1-001; 2026-12-16; role Developer; model not exposed.
- Baseline/candidate: repository `C:\Users\svele\source\repos\VoxelIsoBlockEditor`; branch `dev`; HEAD/base `d46b1c645d555340bdca947387b9697eee26e77d`; no staged changes. Exact seven code/project/test paths and their SHA-256 values plus aggregate content fingerprint are recorded in TASK_STATE.md. Five tracked code/project modifications and two untracked test files; no other code paths.
- Scope: add an internal, test-hook-only reference to actual `Task.Run` worker completion, use bounded worker joins in test cleanup without disposing renderer/gate while a worker remains, and compare mesh triangle multisets invariant to triangle list/cyclic start ordering while preserving winding, geometry, color and multiplicity. No dirty-coverage production fix.
- Test discovery: `dotnet test tests\VoxelIsoBlockEditor.Tests\VoxelIsoBlockEditor.Tests.csproj --no-restore --list-tests` — exit 0; exactly two discovered: sparse full-build superseded by partial build; packed partial build superseded by newer partial build.
- Regression execution: `dotnet test tests\VoxelIsoBlockEditor.Tests\VoxelIsoBlockEditor.Tests.csproj --no-restore --logger "console;verbosity=normal"` — exit 1, expected-red only; 2 total, 2 failed, 0 passed, 0 skipped. Packed fails because chunk 0 lacks the expected triangle with vertices (1,1,1), (1,1,2), (1,2,2), identifying cavity geometry lost by superseded dirty coverage. Sparse expected chunk keys `[0, 65536]`; actual `[65536]`. No timeout, worker leak, or cleanup error occurred.
- Build: `dotnet build VoxelIsoBlockEditor.sln -c Debug --no-restore` — exit 0, 0 warnings, 0 errors. `dotnet build VoxelIsoBlockEditor.sln -c Release --no-restore` — exit 0, 0 warnings, 0 errors.
- Formatting: `git diff --check` — exit 0.
- Cleanup branches exercised: tests completed their actual worker Tasks before normal renderer/gate disposal, including assertion-failure finally cleanup. Join-timeout/deferred-lifetime, worker-fault, gate-set-failure and dispose-failure branches NOT RUN. No claim of universal cleanup.
- Windows environment; test runner reported .NET 8.0.34. Restore, interactive WPF/GPU runtime, performance and CI NOT RUN. Exact prior QA findings A/B are addressed within approved test scope; QA/Reviewer handoff pending. No commit/push/merge.

## EV-20261216T025428Z-Q1-001-QA-R2
- Checkpoint: CP-20261216T025428Z-Q1-001-CLOSE; task Q1-001; 2026-12-16; role QA Engineer; model not exposed.
- Candidate: exact seven code/test paths and hashes in TASK_STATE.md; hashes verified before and after QA. Branch `dev`, HEAD/base `d46b1c645d555340bdca947387b9697eee26e77d`; no candidate changes during QA.
- `dotnet test tests\VoxelIsoBlockEditor.Tests\VoxelIsoBlockEditor.Tests.csproj --no-restore --list-tests` — exit 0; exactly two discovered.
- `dotnet test tests\VoxelIsoBlockEditor.Tests\VoxelIsoBlockEditor.Tests.csproj --no-restore --logger "console;verbosity=normal"` — exit 1; 2 executed, 0 passed, 2 failed, 0 skipped. Sparse expected keys `[0, 65536]`, actual `[65536]`. Packed output omitted cavity triangle with vertices `(1,1,1)`, `(1,1,2)`, `(1,2,2)` from chunk 0. Both are expected-red evidence of Q1 dirty-coverage loss, not an accepted application correctness result.
- Compile isolation PASS (`dotnet msbuild VoxelIsoBlockEditor.csproj -getItem:Compile` exit 0; no `tests/**/*.cs` Compile items). CPU-only fake store, no sleeps/randomness, bounded waits and actual worker Task joins confirmed by source review. Normal expected-red cleanup completed; timeout/deferred-lifetime and exception branches NOT RUN. `git diff --check` exit 0.
- Debug/Release full solution builds, restore, WPF/GPU, performance and CI NOT RUN by QA; Developer reports restore and builds passed. No edits or Git actions.

## EV-20261216T025428Z-Q1-001-REVIEW-R2
- Checkpoint: CP-20261216T025428Z-Q1-001-CLOSE; task Q1-001; 2026-12-16; role Code Reviewer; model not exposed.
- Exact code/test candidate identity matched the seven hashes in TASK_STATE.md. Reviewer verdict PASS for test/instrumentation changes only; no new P0/P1 candidate defect. Underlying dirty-coverage defect remains P1 and is not authorized for fixing here.
- Source review confirms test-only internal hooks/default production construction unchanged; bounded Task join/deferred resource lifetime; order-independent triangle multiset preserves winding, position, color and multiplicity; solution/test project wiring and compile isolation are scoped.
- Reviewer did not rerun builds/tests and found no raw TRX/binlog/log artifact. QA's actual test run is the independent test evidence; Developer's Debug/Release build results are reported evidence, not independently rerun by reviewer.
- Timeout/fault cleanup branches, WPF/GPU runtime, performance and CI NOT RUN. No edits, commit, push or merge.
