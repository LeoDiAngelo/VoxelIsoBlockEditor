# Projektläge — auktoritativ kärna

- Ägare: Lennart Svensson (LeoDiAngelo). Senast verifierad 2026-12-16: branch `dev`, HEAD `872091e2795b4352dad9ae2808b4252a371e125f`, tracking `origin/dev`; fyra ostagade Q1-kod/testfiler, utan commit/push/merge.
- Stack: C#/.NET 8 Windows, WPF, MonoGame.Framework.WpfInterop 1.9.2; namespace `IsoBlockCharacterEditor`; solution `VoxelIsoBlockEditor.sln`. Ändra inte stack, paket eller renderer obehörigt.
- Grid: max 256 celler/axel, chunk 32³; CoordinateHelper äger 8-bitars koordinat/key-layout. Normal sparsam scen och packed procedural full-grid är separata; 256³ är logiska celler, inte inlämnade kubmeshar.
- Arkitektur: VoxelWorld är auktoritativ occupancy; world, pieces, index, selection och pick-cache måste vara konsistenta. CPU-workers använder immutable snapshots och rör inte GraphicsDevice. GPU-resource ownership ligger på render/UI-tråden. Dirty coverage överlever fel, avbrott och supersedence tills giltig upload kvitterar den.
- Bevara kommandotransaktioner, undo/redo, greediest full-cube meshing, authored shape-geometri, face culling, picking/cameratransforms, pooled-array-ägarskap och IBOX v2/legacy JSON. Se `docs/AGENT_RULES_V5.md` och `docs/memory/ARCHITECTURE_DECISIONS.md`.
- Q1: produktionsfix implementerad och CPU-only verifierad i sparse/packed, same-chunk acknowledgement, partial apply-fel/retry och scene-reset isolation. Oberoende QA 5/5 PASS och Code Reviewer PASS. WPF/GPU-runtime ej verifierad; se `docs/memory/Q1-FIX-EVIDENCE.md`.
- Övriga prioriterade risker Q2–Q7: worker/upload-fel; parser/atomic save; world/index failure consistency; WPF/GPU lifecycle; mätbaserad prestanda; bredare riktade regressionsfall. `docs/memory/KNOWN_ISSUES.md` och den inkrementella `docs/memory/ROADMAP.md` är aktuell status.
- Historikens normala fönster är de tio senaste posterna totalt. Aktuellt tillstånd, kritiska beslut och blockerare finns alltid i detta dokument och andra kärnfiler, oberoende av historikfönstret.
