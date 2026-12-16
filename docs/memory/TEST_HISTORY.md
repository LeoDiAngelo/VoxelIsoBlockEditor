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
