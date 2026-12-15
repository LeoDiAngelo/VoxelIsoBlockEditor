# Task handoff template (copy into chat; do not overwrite this template)

- Task ID / date / role / model (if known):
- Current published checkpoint ID / previous checkpoint ID / requested next stage:
- Last completed action / next incomplete action / running or uncertain operations and partial files:
- Evidence IDs and candidate checks invalidated since previous checkpoint:
- Execution mode: observed delegated agent / separate manual session / SELF-REVIEW; actual agent activity evidence if available:
- Repair round (0–2 by default), prior gate affected, and remaining scope:
- Branch / base revision / current HEAD:
- Candidate identity: current HEAD plus reviewed diff; include modified/staged/untracked paths and a diff hash if available; note test fixture changes:
- Owner authorization and approved scope:
- Acceptance criteria and invariant(s):
- Files changed / reviewed:
- Commands actually run (include configuration, environment, exit code and relevant output):
- Checks:
  - criterion | PASS / FAIL / BLOCKED / NOT RUN / N/A | evidence and explanation
- Tests discovered / passed / failed / skipped:
- Performance evidence or NOT RUN/N/A (justify):
- Findings and residual risks (P0–P3, file/method/line, reproduction, proposed correction):
- Handover changes (if authorized):
- Recommended next agent / owner decision:
- Git status and actions (no unauthorized commits, pushes or merges):

PASS = evidence supports criterion. FAIL = failed criterion. BLOCKED = cannot complete due to prerequisite. NOT RUN = not executed. N/A = explicitly irrelevant with justification. Never substitute one for another. Use exact candidate identity so another role can invalidate stale evidence after a change.
