# Agent entry point

Shared process authority: [docs/AGENT_RULES_V5.md](docs/AGENT_RULES_V5.md). Orchestrator loads core state; specialists use a scoped handoff and only task-relevant files.

Follow docs/AGENT_RULES_V5.md. Orchestrator reads HANDOVER.md in full and the recovery core; a delegated specialist uses its scoped handoff and relevant files, not every root document. Check Git branch/status immediately before every edit: write only on dev or an owner-approved feature branch; main is release-only. Never silently change branches, reset, merge, commit or push. Read-only requests never authorize tracked-file changes. Orchestrator alone updates shared memory in coordinated work; specialists return evidence. If handover/checkpoint is stale, reconcile before proceeding. One writer at a time; owner approves next actions.

For coordinated work select Orchestrator (.github/agents/orchestrator.agent.md). Delegate sequentially when supported; otherwise report the next manual handoff. Follow docs/AGENT_WORKFLOW.md and docs/CI_QUALITY_GATE.md. No fabricated agent activity or test evidence.
