# AEF5-001 — evidens för ramverksmigrering

## Omfattning
Ägarens godkända ändring migrerar agentprocess/minne till AEF 5.0. Inga produktionsfiler eller befintliga testfiler ändras. Q1-001:s expected-red-testkod och fullständiga historiska evidens bevaras i de oförändrade legacyfilerna.

## Kandidat och git
Repo: `C:\Users\svele\source\repos\VoxelIsoBlockEditor`; branch `dev`; bas-HEAD `98f61df74cdc015d52052345e34224fedad55cf8`; origin `origin/dev`. Kandidaten omfattar agentprofiler/instruktioner, processdokument, minnesskript, roadmap, minnesrapporter och befintlig Windows quality-gate-workflow. Inga branch- eller Git-publiceringsåtgärder. Exakt ändringsinventering verifieras i slutdiffen.

## Verifiering
- `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 SelfTest`: PASS. Testar exakt 100 poster i en fil, post 101 rollover till nästa sekvensfil, senaste 10 över fil- och historiktypsgräns, exakt 300 tecken, avvisning av 301 tecken, felaktig post, globalt duplicerat ID och sekvenslucka. Tillfällig testdata skapas och rensas i isolerad system-temp-katalog.
- `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 Validate`: PASS; båda sekvenserna sammanhängande, två v5-poster, ID unika och roadmap med 11 poster/exakt `NÄSTA: Q1-DECISION`.
- `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 ReadRecent`: PASS; visar högst 10 kronologiska poster totalt från sessions- och testhistorik över gränser.
- `git diff --check`: PASS före sista minnesposten; slutkontroll ska verifieras efter publiceringskvittot. Git visar LF→CRLF-varningar för ändrade textfiler på Windows.
- .NET-build, applikationstester och GitHub Actions: NOT RUN; ändringen berör enbart dokumentation/PowerShell/workflow. Inga Q1-testresultat ändras eller återtolkas.

## Bevarat Q1-underlag
- Checkpoint `CP-20261216T025428Z-Q1-001-CLOSE`; fullständig utvecklar-, QA- och reviewer-evidens i oförändrade legacyfiler `docs/memory/SESSION_HISTORY.md` och `docs/memory/TEST_HISTORY.md`.
- Q1 har två deterministiska CPU-only expected-red regressionstester: QA observerade 2 fail, 0 pass, 0 skipped; sparse dirty coverage missar chunk 0 och packed-resultatet saknar cavity-triangel. Reviewer-pass gäller test/instrumenteringskandidat, inte produktionskorrekthet. P1-produktionsdefekt kvarstår och ingen fix godkänns i AEF5-001.
- Live Git visar Q1-kandidaten incheckad i `98f61df`, till skillnad från checkpointens ursprungliga oincheckade beskrivning. Q1-filhashar i gamla TASK_STATE matchar det bevarade evidensunderlaget. Den avvikelsen reconcileras i ny checkpoint, utan att legacytext skrivs om.

## Begränsningar och nästa steg
Faktisk tokenförbrukning per omgång/delegerade roller exponeras inte av denna host; redovisas därför ej som mätvärde. Tempbaserade tester verifierar scriptets historikfönster, inte hostens faktiska sessionsstart eller Actions-exekvering. Nästa rekommenderade steg är ägarbeslut om Q1-produktionsfixen (`Q1-DECISION`).

## Reparationsrunda 2/2 och slutgranskning
- Granskningens P2 är åtgärdad enbart i `scripts/AgentMemory.ps1`: SelfTest provar nu att `Deferred` med platshållaren `—` avvisas och med konkret villkor accepteras; samma kontroll finns för `Uppskjuten` och `Blockerad`. Script-SHA256: `BBF7E85D38958C8C6AF3599BD23D0F99D38FF105DA22F53285943F9CB096A847`.
- `SelfTest`: PASS; `Validate`: PASS, live-repot har 5 kompakta poster och 11 roadmapuppgifter; `ReadRecent`: PASS, 5 poster; `git diff --check`: PASS. Självtestets 104 poster/10 roadmapuppgifter är scratch-data, inte live-repot.
- Fokuserad Code Reviewer-granskning av skriptändringen: PASS; rapporten klassade granskningen som SELF-REVIEW och den omfattade inte en ny full granskning av övriga filer. Q1:s två expected-red tester är historisk evidens, inte omkörda tester. Build, applikationstester och CI: NOT RUN.
- Ingen produktionskod eller befintlig testkod ändrades. Kandidat: `dev`, HEAD `98f61df74cdc015d52052345e34224fedad55cf8`; 22 ändrade spårade och 6 ospårade AEF5-filer, inga staged ändringar. Ändringarna är lokala; ingen commit/push/merge.
- Nästa steg: ägaren beslutar uttryckligen om Q1-produktionsfix (`Q1-DECISION` i `ROADMAP.md`).
