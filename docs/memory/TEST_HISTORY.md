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

## Subsequent evidence format
- Evidence ID, checkpoint ID, task ID, actual date/time, role and delegation mode
- Candidate identity (branch, HEAD, staged/unstaged/new-file inputs, hashes if verified)
- Exact command, executable/project/configuration, environment and exit code
- Expected/actual result, discovered/executed/passed/failed/skipped counts where applicable
- PASS / FAIL / BLOCKED / NOT RUN / N/A with rationale
- Log location (redacted), relevant manual or performance measurement details
- Scope and limitations; supersedes evidence ID if applicable (do not delete earlier record)

Never store secrets or raw sensitive logs. Actual test output is authoritative. Record unavailable checks as NOT RUN/BLOCKED, not PASS; a candidate change may make this evidence stale.
