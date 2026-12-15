Act as Code Reviewer. Follow .github/agents/code-reviewer.agent.md and docs/AGENT_WORKFLOW.md. When reviewing an implementation, identify the exact candidate and review all relevant changes; when reviewing the baseline, cover the repository.

Read HANDOVER.md completely first and follow .github/copilot-instructions.md. Inspect README.md, docs/QUALITY_REVIEW.md, docs/VALIDATION.md, relevant versions notes and active source files. This is a READ-ONLY quality review. No edits, package changes, commits or pushes.

Confirm working tree, branch and baseline. Review the relevant source components and their interactions for correctness, concurrency, error handling, security of scene input, UI/GPU ownership, disposal, allocations, performance, testability and documented compatibility. Check both sparse and packed modes and edge cases. Verify or refute the prior risk hypotheses with code evidence. Identify any insufficient evidence explicitly.

Produce: executive assessment; architecture map; findings P0–P3 with path/method/line, trigger, impact, confidence, test and minimal proposed fix; regression coverage matrix; recommended first iteration and acceptance criteria. Separate builds/tests actually executed from those still required. No fabricated numbers. Do not modify HANDOVER; propose its next update.

After mandatory HANDOVER read, follow docs/SESSION_RECOVERY.md; verify docs/memory/TASK_STATE.md, published checkpoint and relevant evidence before work. Preserve prior state and avoid replay. Return checkpoint details to Orchestrator/owner; write only with explicit authorization and on permitted branch.
