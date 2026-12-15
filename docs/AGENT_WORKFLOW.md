# Engineering workflow v4

Owner: Lennart Svensson. Orchestrator coordinates six specialist profiles. Rules are guidance, not a deterministic execution engine or security boundary. Current Visual Studio new Chat supports eligible custom-agent delegation; legacy Chat may require manual sessions. Verify actual tool availability; do not invent invocations. Profile files use documented name/description only; no hardcoded model or platform-specific tool names.

## Branch policy
- main: release baseline; read-only. Work on dev or explicitly approved feature branch based on dev.
- Before edits check branch, HEAD, staged/unstaged/untracked state; preserve all owner changes. Never silently switch, reset or overwrite. Stop on unexpected change. One writer at a time.
- Owner authorizes every commit/push/PR/merge/rebase/tag separately. No force-push. Main receives owner-approved PR from dev after gates. Branch protection must be configured by owner; instructions alone do not enforce it.

## State machine
| State / role | Inputs and outputs | Gate |
|---|---|---|
| Start / Orchestrator | Read HANDOVER first, verify Git and task, choose appropriate path | known baseline |
| Architect | relevant source, reproduction, invariants, scope, acceptance criteria | owner approves plan |
| Developer | approved plan, baseline checks, minimal change, exact candidate and handoff | applicable build/check evidence |
| QA | actual candidate, independent expected results, real tests, failure paths | applicable tests and manual evidence |
| Performance | measured baseline/candidate when relevant | agreed threshold; else justified N/A |
| Reviewer | frozen candidate and tests, exact diff, severity-ranked findings | no outstanding P0/P1 |
| Release | same candidate, all relevant gate records, action recommendation | owner approval; no missing mandatory evidence |
| Finish / Orchestrator | consolidate authorized HANDOVER update, summarize findings | owner reviews diff |

Read-only requests stop after relevant analysis. Routine implementation uses Architect → Developer → QA → Reviewer; Performance and Release only when relevant/requested. Narrow tasks may have a short architecture plan, but no bypass of acceptance approval or required checks. A trivial documentation-only change does not require GPU tests. Record justified N/A. Full baseline audits are not repeated for every role.

## Shared memory and session lifecycle
- Follow docs/SESSION_RECOVERY.md before dispatch and on resume. The Orchestrator reads mandatory state then selects relevant role, passing checkpoint ID, branch/candidate, approved scope, unresolved gates, repair count and focused evidence.
- Persist milestone handoffs through an authorized single-writer checkpoint; read-only roles return evidence. Checkpoint before context compaction/model switch when possible; if unavailable ask owner to save/continue manually. Never assume a new session inherits chat history or that a quota resets.
- Session restart does not restart the task or the repair budget. Only resumed, verified incomplete work may proceed, after reconciling actual Git state. On partial publication or pending operations, stop and inspect before replay.
- Gate results belong to a candidate, not an agent or session. Preserve history; re-run affected gates if candidate/acceptance changes.

## Feedback and evidence
- Sequential calls; no parallel writes. Agents return to Orchestrator, which owns ordering; no recursive delegation. Pass task ID, branch/base, exact changed paths/diff, relevant evidence and permission limits rather than the whole conversation.
- On correctness failure or actionable review verdict, return findings to Developer. Freeze new candidate and rerun affected gates. Two repair rounds maximum by default; stop if blocked, repeated failure, new scope, budget concern or unresolved risk.
- QA never fixes production code; tests only when owner explicitly approves. QA test additions create a new candidate. Reviewer/Performance/Release are read-only by default. Never weaken a test or edit results.
- PASS only for actual evidence; FAIL, BLOCKED, NOT RUN and N/A are distinct. Missing mandatory evidence blocks release. Explicit owner exceptions remain documented as unverified, never PASS. No independent review claim for one assistant role-playing.
- Record candidate identity with HEAD, staged/unstaged diffs, and new-file contents/hashes, including test inputs. Recheck after changes; docs-only recording does not invalidate unrelated evidence but changes to acceptance criteria do.
- Consolidate HANDOVER after authorized implementation. Read-only analysis returns proposed notes in chat. Preserve previous handover records. Use docs/HANDOFF_TEMPLATE.md.
- Use existing local checks before AI reanalysis. No automatic paid model switch, cloud agent, remote benchmark or usage-budget change. Do not request long repeated tasks without explaining why.

## Host compatibility
Select Orchestrator in new Chat, verify it can use an eligible specialist through actual delegation, and inspect evidence of returned subagent activity. If unavailable, Orchestrator must output the next manual handoff; select that role in a fresh session and pass report. An explicitly requested single-agent sequential review is labelled SELF-REVIEW, not independent QA. GitHub Actions CI is a separate deterministic build/test check (see docs/CI_QUALITY_GATE.md), not an AI agent.

Official references:
- https://learn.microsoft.com/visualstudio/ide/copilot-specialized-agents
- https://learn.microsoft.com/en-us/visualstudio/releases/2026/release-notes
- https://docs.github.com/en/copilot/how-tos/copilot-sdk/features/custom-agents
