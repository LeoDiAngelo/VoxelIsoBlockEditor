# Agent entry point

Read HANDOVER.md in full first, then .github/copilot-instructions.md and relevant project docs. Follow docs/AGENT_WORKFLOW.md and docs/VALIDATION.md. Check Git branch/status immediately before every edit: write only on dev or an owner-approved feature branch; main is release-only. Never silently change branches, reset, merge, commit or push. Read-only requests never authorize tracked-file changes. After authorized implementation update HANDOVER with actual verification and remaining risks. If handover is missing or stale, stop or reconcile before proceeding. No parallel writes to a shared working tree. Owner approves next actions.

For coordinated work select Orchestrator (.github/agents/orchestrator.agent.md). Delegate sequentially when supported; otherwise report the next manual handoff. Follow docs/AGENT_WORKFLOW.md and docs/CI_QUALITY_GATE.md. No fabricated agent activity or test evidence.

Every session: after HANDOVER, read docs/SESSION_RECOVERY.md, docs/memory/TASK_STATE.md and relevant project memory. Reconcile checkpoint before resuming. Only authorized single writer publishes checkpoints; read-only roles return evidence in chat. Never infer permissions or completed tests from memory.
