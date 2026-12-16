# Kända problem och öppna blockerare

Uppdaterad mot live HEAD `98f61df` och Q1-evidens 2026-12-16. Prioriteterna Q2–Q7 är tidigare statiska risker, inte ny runtime-verifiering. Ändra status först när kandidatens aktuella evidens stöder det.

| ID | Prioritet | Status | Sammanfattning och evidens |
|---|---|---|---|
| Q1 | P1 | REPRODUCERAD / blockerad av ägarbeslut | Superseded dirty/full builds tappar coverage i sparse och packed. QA: 2 expected-red, 0 pass, 0 skipped. Full rapport i legacy `TEST_HISTORY.md` under `EV-20261216T025428Z-Q1-001-QA-R2`; produktionfix inte godkänd. |
| Q2 | P1 | ÖPPEN / källrisk | Worker/upload-fel, acknowledgement och återhämtning; se `docs/QUALITY_REVIEW.md` och `docs/VALIDATION.md`. |
| Q3 | P1 | ÖPPEN / källrisk | Begränsad scene parser, atomic save/load och IBOX/JSON compatibility. |
| Q4 | P1 | ÖPPEN / källrisk | Mutationsfel, palettegräns, occupancy/index/selection och transaktioner. |
| Q5 | P2 | ÖPPEN / ej runtime-verifierad | WPF/GPU lifecycle, unload/reload, resize och graphics reset. |
| Q6 | P2 | ÖPPEN / ej mätt | Snapshot/upload latency, frame-time percentiles, allocations och memory. |
| Q7 | P2 | DELVIS ÅTGÄRDAD | XUnit-projekt och två Q1-testfall finns; breddad regression, runtime och CI-verifiering återstår. |

Nästa steg är `Q1-DECISION` i `ROADMAP.md`: ägaren godkänner eller avstår från separat produktionsfix. Se arkitekturinvarianter i `PROJECT_STATE.md` och `ARCHITECTURE_DECISIONS.md`
