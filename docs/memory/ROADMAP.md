# Levande roadmap — ramverk 5.0

Uppdateras inkrementellt efter varje avslutad iteration. Behåll färdiga beslut i historik; ersätt inte planen i sin helhet.

**NÄSTA: Q1-DECISION**

| ID | Prioritet | Tier | Beroenden | Acceptanskriterier | Status | Upplåsningsvillkor |
| --- | --- | --- | --- | --- | --- | --- |
| Q1-DECISION | P1 | A | — | Ägaren dokumenterar godkänn eller avstå för Q1-produktionsfix; förväntat röda evidensen bevaras. | Nästa | — |
| Q1-FIX | P1 | A | Q1-DECISION | Sparse- och packed-regressioner passerar; dirty coverage kvitteras först efter giltig upload; cancellation och felvägar verifieras. | Blockerad | Ägaren godkänner uttryckligen produktionsfixen. |
| Q2-FAULT | P1 | A | Q1-FIX | Worker-, snapshot- och uploadfel blir observerbara; oacknowledgerat arbete återhämtas; gammal scen publiceras inte. | Uppskjuten | Q1-FIX är implementerad och verifierad. |
| Q3-PERSIST | P1 | A | — | Begränsad parser och atomic save; misslyckad load bevarar scen; IBOX v1/v2 och JSON testas med fixtures. | Planerad | — |
| Q4-WORLD | P1 | A | — | Ogiltiga operationer lämnar world, index, piece och selection konsekventa; palettegräns och transaktioner testas. | Planerad | — |
| Q5-LIFECYCLE | P2 | B | Q2-FAULT | WPF/MonoGame unload-reload, resize, minimize/restore och graphics-reset verifieras på Windows. | Planerad | — |
| Q6-TESTS | P2 | B | Q1-FIX, Q2-FAULT, Q3-PERSIST, Q4-WORLD | Relevanta regressionsfall upptäcks och körs; testantal och misslyckade/förbigångna fall rapporteras korrekt. | Planerad | — |
| Q7-MESH | P2 | B | Q1-FIX | Shape-orientering, boundary culling, chunkgränser och winding verifieras utan krav på godtycklig vertexordning. | Planerad | — |
| Q8-PICK | P2 | B | Q4-WORLD | DDA-picking, grid/camera transforms och gränsträffar testas mot normal och packed-kontrakt. | Planerad | — |
| Q9-PERF | P2 | A | Q1-FIX, Q2-FAULT, Q5-LIFECYCLE | Jämförbar Release-baslinje mäter p95/p99, edit latency, upload, allokeringar och minne; inga påhittade värden. | Uppskjuten | Korrekthetsgrindar Q1/Q2/Q5 passerar och ägaren godkänner mätningen. |
| Q10-CI | P2 | C | Q6-TESTS | Windows Actions körs för fryst kandidat; Debug/Release och faktiska TRX-antal inspekteras. | Planerad | — |
