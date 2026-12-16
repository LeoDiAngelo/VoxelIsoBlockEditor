# Agent workflow v5.0

Owner: Lennart Svensson. Shared rules are in [AGENT_RULES_V5.md](AGENT_RULES_V5.md); this file defines the workflow. Orchestrator coordinates six specialist profiles. Rules are guidance, not a deterministic execution engine or security boundary. Verify actual delegation capability; otherwise provide a manual handoff and never invent activity. Profiles use supported name/description frontmatter only; no hardcoded model/platform tool names.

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

Read-only requests stop after relevant analysis. Use the Tier A/B/C routing below; no tier bypasses owner approval or applicable validation/review gates. Performance and Release are invoked only when relevant/requested. Documentation-only changes do not need GPU tests. Reuse unchanged baseline evidence rather than repeating full audits.

## Shared memory and session lifecycle
- Follow docs/SESSION_RECOVERY.md before dispatch and on resume. The Orchestrator reads mandatory state then selects relevant role, passing checkpoint ID, branch/candidate, approved scope, unresolved gates, repair count and focused evidence.
- Orchestrator alone persists shared-memory checkpoints; specialists return compact evidence. Checkpoint before context compaction/model switch when possible; if unavailable ask owner to save/continue manually. Never assume a new session inherits chat history or that a quota resets.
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

## Tiering (all relevant gates remain required)
- **A:** architecture-critical boundaries, concurrency, persistence, command/index invariants or significant risk. Use Architect → Developer → QA → Reviewer; Performance only for measurable performance scope, Release only when requested.
- **B:** bounded work following an established pattern. Developer, focused QA and Reviewer; add Architect when a contract/invariant is affected. Reuse unchanged evidence.
- **C:** mature, very-low-risk work. Minimum scoped implementation, relevant validation and diff review. Do not waive applicable tests or approvals; documentation-only edits do not need GPU validation.
- Orchestrator labels the tier and ends every handoff with one concrete next step. Do not create admin-only iterations or repeat full scans without changed evidence.

## Context and budget
Orchestrator loads core checkpoint/project state and the latest ten compact history posts total; specialists consume focused handoffs and only task-relevant files. Shared rules define single-writer memory, immutable legacy histories and roadmap format. Plan within 35,000 tokens per round and state actual usage only when observable; otherwise report unavailable.

Official references:
- https://learn.microsoft.com/visualstudio/ide/copilot-specialized-agents
- https://learn.microsoft.com/en-us/visualstudio/releases/2026/release-notes
- https://docs.github.com/en/copilot/how-tos/copilot-sdk/features/custom-agents
