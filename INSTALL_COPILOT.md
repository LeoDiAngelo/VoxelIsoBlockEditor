# Installera Engineering Pack v4 — Visual Studio 2026

Komplett ersättningspaket för v3, v2 och v1, med sju agentprofiler, ordnad delegering, återkoppling vid fel och GitHub Actions för Windows. Detta är inte en ny programversion. Inga .cs, XAML, .csproj, .sln, README eller .git-data ersätts.

## Installera
1. Kontrollera i Git Changes att dev är aktiv branch. Säkerhetskopiera tidigare regler, HANDOVER.md och eventuell docs/memory/ om du skrivit egna anteckningar. Spara senare handover-poster och slå ihop dem med v4; paketets baseline kommer från den tidigare tillhandahållna projekt-ZIP:en.
2. Packa upp direkt i repositoryts rot, där .sln och .git ligger. Ersätt äldre paketfiler efter jämförelse. Behåll .github, docs och root-filer. Ingen extra underkatalog. Ändra inte main.
3. I Visual Studio: Tools → Options → GitHub → Copilot → Copilot Chat. Kontrollera att repositoryinstruktioner är aktiverade om alternativet visas. Skapa ny chatt. Välj Orchestrator när den finns i agentväljaren; använd Interactive och en modell som ditt konto tillåter.
4. Den nya Chat-upplevelsen i aktuella Visual Studio 2026-versioner kan delegera till berättigade specialiserade agenter. Aktivera den om den fungerar för dig och starta om vid behov. Om du tidigare behövt stänga av nya Chat på grund av inloggningsproblem, behåll den fungerande miljön tills du kan verifiera nya Chat. Legacy Chat kan kräva manuell växling; paketet innehåller reservrutin och kan användas även där.
5. Kontrollera att alla sju profiler syns: Orchestrator, Architect, Developer, QA Engineer, Performance Engineer, Code Reviewer, Release Engineer. Om de inte syns, öppna nytt chatfönster/omstart; använd Agent och bifoga aktuell profil via + som reserv. Lägg till HANDOVER och instruktioner manuellt om de inte hittas. AGENTS.md är ett portabelt ingångsdokument, inte ersättning för Copilots repositoryinstruktioner.

## Första prompten (Orchestrator, endast läsning)
```
Read HANDOVER.md in full first. Verify docs/SESSION_RECOVERY.md and the published
checkpoint in docs/memory/TASK_STATE.md. Follow .github/copilot-instructions.md,
docs/AGENT_WORKFLOW.md and docs/CI_QUALITY_GATE.md.
Check the Git branch and status. Verify whether you can actually delegate
to the six custom specialist profiles in this chat.
Inspect the installed engineering pack and propose the first scoped task
with acceptance criteria. No file edits, commits, pushes or merges.
If delegation is unavailable, state that and provide the next manual handoff.
Respond in Swedish.
```

Därefter: godkänn ett konkret förslag och ge Orchestrator uppdraget. Den ska invänta varje specialist, leda fel tillbaka till Developer och stoppa efter högst två reparationsrundor som standard. Performance/Release körs bara när relevanta. Inga automatiska Git-åtgärder. Kontrollera faktisk delegeringsaktivitet i chatten, inte bara agentens påstående.

## Minnesfunktion och ny session
- V4 har gemensamt projektminne i docs/memory/ och ett checkpointprotokoll. HANDOVER är första ingången och pekar på senaste publicerade checkpoint.
- Vid godkända arbetsuppgifter sparar Orchestrator verifierade delresultat efter överlämning, före längre operationer/modellbyte när möjligt och vid avslut. Läs docs/SESSION_RECOVERY.md. Read-only uppgifter skriver ingenting; ge separat godkännande för att spara ett föreslaget checkpoint.
- Om kontexten nästan är full: be först om checkpoint (checkpoint.prompt.md), sedan använd /compact eller Summarize conversation om tillgängligt. Du kan också öppna en ny chatt själv och använda resume.prompt.md. Ingen automatisk ny chatt eller säker avläsning av kontextprocent garanteras; detta är instruktioner, inte en bakgrundsprocess.
- En checkpoint på disk är inte en Git-backup förrän ägaren committat. Ny session återställer dokumenterad status, inte hela gamla samtalet eller kontextfönstret. AI-kvoten återställs inte av ny chatt.
- Kontrollera återupptagning enligt docs/RECOVERY_CHECKLIST.md innan större uppgifter. Byt inte branch för att återskapa en checkpoint. Spara alltid nyare lokala minnesposter vid framtida paketinstallation.

## Git och CI
- Kontrollera att Git Changes bara innehåller paketets avsedda filer. Granska särskilt .github/workflows/quality-gate.yml innan du committar. Föreslagen commit: "docs: orchestrate agent workflow and add Windows quality gate".
- Ägaren committar och pushar till dev efter granskning. Skapa inte PR till main enbart för att testa paketet.
- CI kör vid PR till dev/main eller manuell dispatch när tillgänglig. Läs docs/CI_QUALITY_GATE.md: ingen testsvit finns i den ursprungliga solutionen. Main-grinden avsiktligt blockerar noll körda/godkända tester. Dev-build kan lyckas med varning. CI är inte körd av paketets författare. Testprojekt och Windows/GPU-verifiering behöver tillkomma i en separat godkänd uppgift. GitHub Actions användningsvillkor kontrolleras av ägaren; ingen AI används av CI.
- GitHub branch protection/rulesets kräver separat ägaråtgärd. Instruktionsfiler styr AI men garanterar inte efterlevnad.

## Fortsättning
Använd orchestrate, continue, checkpoint, resume, implement, qa, performance, review, verify eller release via #prompt: / + om din klient erbjuder detta, eller kopiera text manuellt. För manuell överlämning använd docs/HANDOFF_TEMPLATE.md. Behåll lokala körningar och fokuserad kontext för att begränsa AI-krediter. Aktivera inte betald extraanvändning utan eget beslut.

Referenser:
- https://learn.microsoft.com/visualstudio/ide/copilot-specialized-agents
- https://learn.microsoft.com/en-us/visualstudio/releases/2026/release-notes
- https://docs.github.com/en/actions/tutorials/build-and-test-code/net
