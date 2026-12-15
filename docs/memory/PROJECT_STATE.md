# Project state — rolling summary

Initial snapshot (pack v4, 2026-12-16); actual current local HEAD and branch not observed. All fields below are from supplied VoxelIsoBlockEditor-main.zip and static review unless noted otherwise.

- Owner: Lennart Svensson (LeoDiAngelo).
- Archive baseline: dc10b57626244bd69dfea99f80fb5e57afb30a46; v140.11 is latest identifiable historical note. Local candidate: UNKNOWN.
- .NET 8 Windows / WPF / MonoGame.Framework.WpfInterop 1.9.2; namespace IsoBlockCharacterEditor; solution VoxelIsoBlockEditor.sln.
- Grid 256³ max; 32³ chunks; CoordinateHelper 8-bit axes; normal VoxelWorld authoritative, separate procedural packed full grid.
- CPU worker snapshots; GPU/UI owning-thread resources; scheduler generation/dirty acknowledgement; preserve shape geometry, command consistency, IBOX and legacy JSON.
- Initial static analysis: docs/QUALITY_REVIEW.md. Architecture decisions: ARCHITECTURE_DECISIONS.md. Issues: KNOWN_ISSUES.md. Validation: ../VALIDATION.md.
- Build, actual tests, GUI/GPU baseline and owner-side agent delegation NOT RUN by package author. No formal test project in supplied solution.
- Current rollout: engineering pack v4; all previous instruction paths retained. No production source changes. See TASK_STATE.md and root HANDOVER.md.
- Do not overwrite live project state with this initial snapshot after installation. Update only verified facts and link their source/evidence.
