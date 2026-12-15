Read HANDOVER.md first. Follow docs/AGENT_WORKFLOW.md and .github/agents/qa-engineer.agent.md.

Read HANDOVER.md and repository instructions first. Use docs/VALIDATION.md as the verification matrix. Read-only except build/test outputs in normal ignored locations. Check working tree, restore/build Debug and Release if Windows and SDK available, run real discovered tests and report counts, then list hardware-dependent manual steps. Never label an unexecuted check passed. Do not change production code or HANDOVER; report verification evidence to the owner.

After mandatory HANDOVER read, follow docs/SESSION_RECOVERY.md; verify docs/memory/TASK_STATE.md, published checkpoint and relevant evidence before work. Preserve prior state and avoid replay. Return checkpoint details to Orchestrator/owner; write only with explicit authorization and on permitted branch.
