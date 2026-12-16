# Kända problem och öppna blockerare

Uppdaterad mot live HEAD `872091e` och Q1-evidens 2026-12-16. Q2–Q7 är kvarstående tidigare källrisker; ändra status först när aktuell evidens stöder det.

| ID | Prioritet | Status | Sammanfattning och evidens |
|---|---|---|---|
| Q1 | P1 | ÅTGÄRDAD / CPU-verifierad | Generationsmärkt coverage och sticky full rebuild; ack efter lyckad apply. QA: fem CPU-regressionstester PASS; Code Reviewer PASS. WPF/GPU-runtime ej verifierad. Se `Q1-FIX-EVIDENCE.md`. |
| Q2 | P1 | ÖPPEN / källrisk | Worker/upload-fel, acknowledgement och återhämtning; se `docs/QUALITY_REVIEW.md` och `docs/VALIDATION.md`. |
| Q3 | P1 | ÖPPEN / källrisk | Begränsad scene parser, atomic save/load och IBOX/JSON compatibility. |
| Q4 | P1 | ÖPPEN / källrisk | Mutationsfel, palettegräns, occupancy/index/selection och transaktioner. |
| Q5 | P2 | ÖPPEN / ej runtime-verifierad | WPF/GPU lifecycle, unload/reload, resize och graphics reset. |
| Q6 | P2 | ÖPPEN / ej mätt | Snapshot/upload latency, frame-time percentiles, allocations och memory. |
| Q7 | P2 | DELVIS ÅTGÄRDAD | XUnit-projekt och fem Q1-regressionstester finns; bredare regression, runtime och CI-verifiering återstår. |

Nästa steg enligt roadmap är `Q2-FAULT`; Q1-kandidaten ligger ostagad och väntar på ägarens diffgranskning. Se arkitekturinvarianter i `PROJECT_STATE.md` och `ARCHITECTURE_DECISIONS.md`.
