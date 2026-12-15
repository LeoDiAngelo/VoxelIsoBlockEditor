# Session and checkpoint history — append-only

## CP-INIT-V4
- Previous checkpoint: none in supplied memory.
- Date: 2026-12-16; role: package author; state: AWAITING_OWNER.
- Task SETUP-001; scope: package preparation only. No local source changes.
- Branch intended dev, actual branch/HEAD/candidate not observed; archive dc10b57626244bd69dfea99f80fb5e57afb30a46.
- Completed: static review in prior pack; v4 documentation, shared state and checkpoint protocol prepared.
- Gates: production build/tests, CI, Windows/GPU and actual delegation NOT RUN. Evidence EV-INIT-V4.
- Repair round 0; no running operations known for this packaged snapshot.
- Next: owner installs/reconciles on dev, verifies baseline, Orchestrator proposes Q1 plan and awaits approval.
- Publication marker: PUBLISHED CP-INIT-V4 (package snapshot, not verified local state).

## Format for new checkpoint entries
- Checkpoint ID, previous published ID, task ID, date/time, role/host/model (only if observed), PREPARED marker
- Actual branch/HEAD; candidate identity including staged/unstaged/untracked scope and relevant content hashes
- Owner approval reference, authorized scope, acceptance criteria, risk/repair round
- Completed stages, gate statuses/evidence IDs, incomplete or unknown operations (including partial edits), residual issues
- Next role/action and owner decision needed; handoff artifacts, memory changes
- Append PUBLISHED marker with same ID only after TASK_STATE and HANDOVER match and evidence is verified (see ../SESSION_RECOVERY.md).

Do not erase history; if local repo differs, append a reconciliation record after owner confirms. Do not turn an interruption into a false completion. Use short records, not transcripts; redact secrets.
