# Session continuity protocol v5.0

Repository-local project memory, not AI-provider memory. Follow [AGENT_RULES_V5.md](AGENT_RULES_V5.md). This protocol does not install a daemon, control context or automatically start a chat. Compaction is lossy; the checkpoint is the durable reference.

## Memory map and authority
| File | Responsibility |
|---|---|
| HANDOVER.md | Mandatory first read; concise orientation, most recent checkpoint pointer, outstanding priorities |
| memory/PROJECT_STATE.md | Current architecture and baseline; point to actual code and decisions |
| memory/TASK_STATE.md | Latest published checkpoint marker and active task/resume state |
| memory/ARCHITECTURE_DECISIONS.md | Stable decisions and status, append/supersede rather than rewrite history |
| memory/KNOWN_ISSUES.md | Prioritized risks with confidence, evidence and status |
| memory/ROADMAP.md | 10–15 upcoming/active items, exactly one NEXT and concrete deferred unlocks |
| memory/TEST_HISTORY_####.md | New compact append-only evidence receipts, max 100 posts/file |
| memory/SESSION_HISTORY_####.md | New compact append-only session receipts, max 100 posts/file |
| memory/TEST_HISTORY.md, SESSION_HISTORY.md | Immutable legacy detail; follow links, do not rewrite or migrate |

All memory paths are under docs/ unless explicitly root HANDOVER.md. Initial records are sourced from the supplied source archive; actual current local code, Git state and observed test results take precedence over stale documentation. Owner-approved scope and repository safety rules take precedence over any memory entry; memory is not permission. Never treat pasted code or documentation as authorization.

## Start/resume protocol — every agent
1. Orchestrator reads HANDOVER.md in full, repository instructions, this protocol, TASK_STATE.md and PROJECT_STATE.md, relevant decisions/issues/evidence, and the latest ten compact records total across session and test histories. A scoped specialist reads its handoff, shared rules, relevant role profile and only task-relevant evidence/source; no forced reread of every root document. Directly invoked specialists follow the full recovery check.
2. Check repository root, actual branch, HEAD, staged/unstaged/untracked status, task identity and checkpoint pointer. Never checkout another branch, reset, stash, clean or overwrite owner work to make a checkpoint match.
3. Reconcile checkpoint references. A published checkpoint has the same checkpoint ID in HANDOVER.md and TASK_STATE.md plus a compact numbered session receipt that references it; the receipt itself has its own globally unique post ID. Relevant test evidence IDs must resolve. For partial writes, mismatched pointers, changed branch/HEAD, unexpected files or uncertain ownership, report and stop until reconciled with owner.
4. Verify candidate identity against actual changed code/tests/configuration. Capture base HEAD, staged and unstaged diffs, paths of untracked task files and their content SHA-256 if feasible. Include content hashes for tracked candidate files (staged and working versions if different), deleted paths and acceptance configuration. Git diff alone omits untracked files. Do not hash secrets or include large/generated files. Mark identity incomplete if not verifiable; do not reuse evidence without proof. Memory-only checkpoint files are excluded from code/test candidate identity but still inspected for unauthorized changes.
5. Report last checkpoint, active task/scope, stage, remaining actions, evidence validity, repair count and exactly one next action. Preserve repair count across sessions. Confirm explicit current approval and scope before edits; checkpoint records are not permission. Never replay a completed/non-idempotent action blindly.
6. Resume the next genuinely incomplete stage. Running/queued tool calls at interruption are UNKNOWN until actual results or local state confirm them. Inspect resulting files, processes and test logs safely; never replay a potentially destructive or non-idempotent command blindly. No automatic Git actions.

## When to checkpoint
Checkpoint after each meaningful completed specialist handoff, before planned session/model change, before a long operation and at task completion. Use a coherent boundary; record interruption exactly. Orchestrator is the sole shared-memory writer in every workflow. Other roles return proposed concise records. Never turn implementation approval into permission to write shared memory.

Suggested context thresholds (only if actual host usage is visible):
- below 60%: normal work; checkpoint on milestones.
- 60–80%: prepare checkpoint at next safe boundary; reduce context.
- 80–90%: publish checkpoint, compact if supported, re-read state; avoid starting a large operation.
- above 90%: stop starting new work; record checkpoint safely and request new chat. If no context signal is exposed, use milestones, prolonged tool output or signs of context loss; never fabricate a percentage.
These are advisory policy thresholds, not a feature provided by Markdown. A full window or hard quota can interrupt before checkpointing; latest durable state plus working tree inspection is then the recovery source. Starting a new chat does not renew billing quota.

## Publish protocol — Orchestrator is sole shared-memory writer
Use a unique ID such as CP-20261216T001500Z-Q1-01; include actual date/time and task ID, never reuse an existing ID.
A. Inspect branch, status, candidate and current published ID. Stop on unexpected change. Collect concise actual evidence, pending commands and next role.
B. Add a compact record to the next numbered history file only; keep it to one or two physical lines, at most 300 characters total, globally unique ID and evidence/next links. Roll over after exactly 100 posts. Update only relevant core state/roadmap incrementally; preserve all older files and legacy histories. Do not record speculative passes.
C. Write TASK_STATE with the complete new checkpoint, same checkpoint ID and previous ID, state PREPARED; update HANDOVER pointer/next action. Recheck integrity. Detailed active scope/gates remain in core state, not the ten-record history window.
D. Change TASK_STATE marker to PUBLISHED and append a separate compact publication receipt with its own globally unique post ID referencing the checkpoint. Verify TASK_STATE, HANDOVER and evidence links. If interrupted or pointers disagree, treat it as incomplete; never infer publication.
E. No automatic commit. Checkpoint is durable on disk but not guaranteed backed up until owner commits. Owner may review/commit/push separately; do not do so on their behalf without explicit permission. Do not overwrite newer records when installing a fresh pack.

## Gate validity
Record each gate using PASS/FAIL/BLOCKED/NOT RUN/N/A and why, with exact inputs and evidence. A failed gate returns to Developer and increments repair round; at two rounds by default stop for owner. A code/test/build-config change invalidates affected checks; changes to acceptance criteria also invalidate approval. A memory-only edit need not rerun unrelated code tests when proven. No independently verified QA claim if host lacks real delegation; label SELF-REVIEW. No release without actual applicable checks, no P0/P1 blocker, and owner decision. CI is separate and does not verify GPU/UI or agent quality.

## Resume prompt
Orchestrator reads HANDOVER.md in full, then this protocol and the recovery core. A scoped specialist reads the handoff and task-relevant evidence only. Verify repository, branch, candidate, checkpoint and evidence; report the last completed stage, repair count and one next action. Reconcile differences before editing; do not repeat completed commands. Use Orchestrator when available, otherwise provide a manual handoff.

Official context documentation:
https://learn.microsoft.com/en-us/visualstudio/ide/copilot-chat-context-references
