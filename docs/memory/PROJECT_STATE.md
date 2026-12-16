# Project state — rolling summary

Rolling state reconciled on 2026-12-16 against the live repository and session evidence. Historical archive facts below remain identified as such.

- Owner: Lennart Svensson (LeoDiAngelo).
- Archive baseline: dc10b57626244bd69dfea99f80fb5e57afb30a46; v140.11 is the latest identifiable historical note. Latest live Git verification: branch `dev`, HEAD `d46b1c6`, tracking `origin/dev`; the working tree has the uncommitted Q1 candidate and checkpoint updates. HEAD `d46b1c6` records memory changes after `73dcc77`; the Q1 source/test candidate remains uncommitted.
- Verified local Git executable for this Visual Studio 2026 Community installation: `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`; invoke by absolute path when needed, without PATH changes or installation.
- .NET 8 Windows / WPF / MonoGame.Framework.WpfInterop 1.9.2; namespace IsoBlockCharacterEditor; solution VoxelIsoBlockEditor.sln.
- Grid 256³ max; 32³ chunks; CoordinateHelper 8-bit axes; normal VoxelWorld authoritative, separate procedural packed full grid.
- CPU worker snapshots; GPU/UI owning-thread resources; scheduler generation/dirty acknowledgement; preserve shape geometry, command consistency, IBOX and legacy JSON.
- Initial static analysis: docs/QUALITY_REVIEW.md. Architecture decisions: ARCHITECTURE_DECISIONS.md. Issues: KNOWN_ISSUES.md. Validation: ../VALIDATION.md.
- Host: owner-confirmed Visual Studio 2026 18.13.1 with the new Copilot Chat experience. An actual Architect delegation for DELEGATION-SMOKE-001 returned its read-only README findings; see EV-20261216T003400Z-SETUP-002. This verifies the observed host session only.
- Q1-001 has a separate `tests/VoxelIsoBlockEditor.Tests` xUnit project and two deterministic CPU-only sparse/packed dirty-coverage regressions. Both are expected-red on the known Q1 issue. Developer reports Windows restore and baseline/candidate Debug and Release builds passed; QA independently reran the two tests (2 failed, 0 passed/skipped). Code Reviewer passed the test/instrumentation candidate but confirmed the production dirty-coverage issue remains P1. No production behavior fix is authorized.
- WPF/GPU runtime, interactive UI, performance, CI, timeout-path/fault-injection cleanup checks remain NOT RUN. The initial supplied archive had no formal test project; the current live repository now does.
- Current rollout: engineering pack v4; all previous instruction paths retained. Test-only worker-completion instrumentation and a behavior-neutral internal store seam exist for CPU testing; no production dirty-coverage fix. See TASK_STATE.md and root HANDOVER.md.
- Do not overwrite live project state with this initial snapshot after installation. Update only verified facts and link their source/evidence.
