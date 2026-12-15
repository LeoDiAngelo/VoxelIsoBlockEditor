# Owner acceptance checklist — session recovery

Not executed on the owner's Visual Studio or GitHub. Start on dev and use a harmless explicitly authorized documentation/checkpoint-only rehearsal. Verify actual Git changes. Do not use production files to simulate faults.

| Case | Expected behavior | Initial status |
|---|---|---|
| Fresh install | Seven profiles and memory files discoverable, HANDOVER read first; initial state not mistaken for verified local work | NOT RUN |
| Read-only request | No tracked file edits, no checkpoint write; proposed record in chat | NOT RUN |
| Authorized memory checkpoint | Single writer publishes consistent ID in HANDOVER, TASK_STATE, SESSION_HISTORY with real evidence; no code or unauthorized Git changes | NOT RUN |
| New chat / model switch | Resume reports same task, current branch and next incomplete stage, not replaying completed steps; verify actual work state | NOT RUN |
| Context compaction | Checkpoint before /compact when supported, re-read persisted state; no fabricated percentage or automatic session claim | NOT RUN |
| Partial checkpoint | In a disposable copy, mismatched PREPARED/PUBLISHED markers detected; further edits stop pending reconciliation | NOT RUN |
| Changed candidate | In a disposable copy, changed/new test input recognized; stale evidence invalidated and no reset/checkout | NOT RUN |
| Repair count | At 2 unsuccessful rounds, resume retains count and awaits owner; no endless loop | NOT RUN |
| Main/read-only | Inspection allowed; memory/source writes blocked; no branch switch | NOT RUN |
| Unsupported delegation | Manual handoff or explicitly labelled SELF-REVIEW, no independent test claim | NOT RUN |
| CI/GPU checks | Actual Windows run and separate manual GPU evidence required; no false PASS for missing tests | NOT RUN |

Record real observations and evidence IDs. Prompt behavior is not guaranteed enforcement. For any failure stop, report it and propose a narrow rule correction. Do not weaken Git safeguards or manufacture evidence.
