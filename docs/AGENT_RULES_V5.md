# Gemensamma agentregler — ramverk 5.0

Gäller Orchestrator och samtliga sex specialister. Detta är den enda auktoritativa gemensamma regelkällan; rollprofilerna innehåller bara rollens ansvar och särskilda gränser.

## Start, tillstånd och handoff
- Orchestrator läser HANDOVER.md i sin helhet, `.github/copilot-instructions.md`, denna fil, `docs/AGENT_WORKFLOW.md`, `docs/SESSION_RECOVERY.md`, `docs/VALIDATION.md`, TASK_STATE och PROJECT_STATE samt relevanta beslut, risker och bevis. Verifiera checkpointmarkörer, repo, branch, HEAD, status och kandidat före åtgärd. Läs normalt endast de senaste tio posterna totalt ur de nya sessions- och testhistorikerna.
- Specialist som får en komplett, avgränsad handoff läser bara denna regelkälla, relevant rollprofil, handoffens evidenslänkar och de källfiler som behövs. Ladda inte om alla rotfiler. Om rollen startas fristående: följ återhämtningsprotokollet och verifiera tillstånd innan arbete.
- Handoff ska ange task-ID, bas/HEAD/branch, scope, ägarbeslut, acceptanskriterier, kandidat, reparationsräkning, utförda kontroller, risker och exakt en rekommenderad nästa åtgärd. Saknas scope eller tillstånd: BLOCKED. Checkpointtext är aldrig i sig ett tillstånd.
- Endast Orchestrator skriver delat minne och checkpoints, även i manuella flöden. Specialister lämnar korta förslag; de skriver aldrig HANDOVER eller `docs/memory/*`. Historiska filer är append-only och oföränderliga.

## Beslut, roller och arbetsnivå
- Ägarens uttryckliga godkännande av ett konkret förslag gäller bara angiven omfattning. Ingen implicit utökning, branchväxling, reset/stash, package-/frameworkbyte, installation, commit, push, merge, PR, tagg eller release. `main`, detached HEAD och ej godkänd branch är skrivskyddade. Kontrollera branch/status med den absoluta Git-sökvägen i HANDOVER om `git` inte kan användas, omedelbart före varje skrivning. En skrivare åt gången.
- Välj Tier efter risk; Orchestrator anger nivån och exakt en nästa åtgärd:
  - **A — arkitekturkritiskt:** Arkitekt → Developer → QA → Reviewer; Performance vid mätbar påverkan, Release endast vid releasebegäran. Sekventiella, verkliga handoffs.
  - **B — avgränsat etablerat mönster:** Developer med fokuserad arkitekturbedömning vid kontrakts-/invariantpåverkan, riktad QA och Reviewer. Återanvänd oförändrade bevis; hoppa inte över tillämpliga grindar.
  - **C — moget, mycket låg risk:** minsta ändring, diffkontroll och relevant automatisk verifiering; läsbar oberoende granskning när beteende eller säkerhetsgräns påverkas. Dokumentationsändring kräver inte GPU-test. Tier sänker inte obligatoriska acceptansgrindar.
- Arkitekt äger avgränsning/förslag, Developer implementerar, QA verifierar självständigt, Reviewer granskar exakt fryst kandidat, Performance mäter när relevant och Release sammanställer releasebevis. Ingen roll godkänner sitt eget arbete som oberoende QA/review eller release.
- Högst två reparationsrundor per uppgift som standard. Efter två, ny scope, återkommande fel eller osäker ägarskap: stoppa och be om beslut. Rerun bara påverkade grindar efter verifierad ändring; inga admin-only iterationer eller upprepade fullskanningar utan orsak.

## Kandidat, bevis och projektgränser
- Bevis gäller exakt kandidat: branch/HEAD, staged och unstaged diff, nya filers innehåll/hash, testdata och acceptansinställningar. Ändras kandidat, beroenden eller villkor ska berörda bevis köras om. Återanvänd bevis endast när samtliga är oförändrade; efter reparation gör fokuserade reruns.
- Ange PASS, FAIL, BLOCKED, NOT RUN eller N/A och exakt kommando/resultat. Bygg är inte runtime-test; noll tester är inte test-PASS. Förväxla inte historiska rapporter med aktuell evidens. Rapportera faktisk testmängd, risker och begränsningar; fabricera aldrig modellaktivitet, mätvärden, oberoende granskning eller kontextprocent.
- Projektets fasta gränser: .NET 8 Windows/WPF/MonoGame WpfInterop 1.9.2; ingen oombedd retarget/package/backendändring eller v141–v144. Bevara normal/packed-separation, world/index/selection-konsistens, kommandotransaktioner, dirty coverage, snapshot- och poolägarskap, worker/UI/GPU-affinitet, editorsemantik och filkompatibilitet.
- Tillämpliga Windows build-, test-, UI/GPU-, persistence- och performance-grindar finns i `docs/VALIDATION.md`. Ingen grind försvagas för grönt resultat. Ingen egenutvärdering kallas oberoende.

## Delat minne och kompakta historiker
- Aktuellt projekttillstånd, arkitekturbeslut och öppna blockerare ska alltid finnas i kärndokumenten utanför historikfönstret: `TASK_STATE.md`, `PROJECT_STATE.md`, relevanta ADR/KNOWN_ISSUES och `ROADMAP.md`. Orchestrator underhåller dem när godkänt; historiken ersätter dem inte.
- Nya historikfiler heter `SESSION_HISTORY_0001.md`, `TEST_HISTORY_0001.md` osv. Numrering börjar på 0001, är sammanhängande per typ och filer raderas/skrivs aldrig om. Varje post är högst två fysiska textrader och 300 tecken totalt, med datum/tid och globalt unikt post-ID. Använd evidenslänk och konkret nästa åtgärd; detaljer ligger i länkad bevisfil. Högst 100 poster per fil, därefter nästa sekvensnummer.
- Normal historikläsning: de tio senaste posterna totalt från båda historiktyperna, kronologiskt via `ReadRecent`. Läs äldre poster endast när en länk eller konflikt kräver det. Äldre `SESSION_HISTORY.md` och `TEST_HISTORY.md` är låsta legacybevis, inte mål för migrering eller redigering.
- `docs/memory/ROADMAP.md` ska ha 10–15 framtida/aktiva uppgifter med unikt ID, prioritet, Tier, beroenden, acceptans, status och konkret upplåsningsvillkor för uppskjutna uppgifter; exakt en `NÄSTA`. Uppdatera inkrementellt efter avslutad iteration, utan regeneration/full rescan eller påhittad färdigstatus.

## Budget och språk
- Planera högst 35 000 tokens per omgång som gemensam arbetsbudget. Rapportera faktisk användning endast om den observerats; annars skriv uttryckligen att den inte är tillgänglig. Budget är ingen anledning att hoppa över en grind.
- Rapporter och rubriker till ägaren skrivs på svenska. Håll handoffs korta och evidenslänkade; detaljloggar stannar lokalt.

## Lokal validerare
Från repo-roten, med PowerShell 7:
```powershell
pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 Validate
pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 ReadRecent
pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 Append -Kind Session -Id 'TASK-SESSION-01' -Summary 'Kort utfall' -Evidence 'docs/memory/TEST_HISTORY_0001.md#EV-ID' -Next 'namngivet-nästa-steg'
pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 SelfTest
```
`Append` är enbart append; använd inte för att ändra äldre poster. `Validate` kontrollerar numrering, postformat/längd, max 100 poster per fil, globala ID-kollisioner och roadmapens format/beroenden/NEXT. `ReadRecent` visar högst tio totala poster. `SelfTest` arbetar enbart i en ny, markerad katalog under systemets temp och tar bort endast den katalog den själv skapade.
