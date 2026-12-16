# Q1-FIX — completion evidence

## Scope and baseline
- Owner-approved Q1 dirty-coverage correction only: sparse and packed scene builds; retain dirty intent until successful apply; keep newer same-chunk marks; preserve full rebuild intent; do not acknowledge failed/partial apply; retain scene isolation, cancellation, pooled snapshot ownership and incremental rebuilds.
- Repository: `C:\Users\svele\source\repos\VoxelIsoBlockEditor`; branch `dev`; base/HEAD `872091e2795b4352dad9ae2808b4252a371e125f`, tracking `origin/dev`. Owner explicitly confirmed this baseline, resolving the older checkpoint's stale HEAD. No staged or untracked files; no commit/push/merge.
- Final code/test candidate (before this evidence/checkpoint update): `ChunkedVoxelRenderer.cs` SHA-256 `AE847F8D39B7BD00E58E0863A1F0EE8002AB4D5D67146CCAFA97CD13C6B229C4`; `RenderBuildTypes.cs` `B9751F3C55B9C405049CD069FA91577ADE0F2DCF510012424942FB2089CA3F35`; `RenderSceneSources.cs` `C15B40529A6B71E467EF2B5C17C33272662AFC58E7FF7DF0B38072BDA4748B45`; `tests/VoxelIsoBlockEditor.Tests/UnitTest1.cs` `EAEBB530E913C465E6534792F086E2254DFD3984F31B085FCA4EF84F5B4DCAE5`.
- Exactly four code/test paths changed, 336 insertions and 91 deletions. The existing sparse and packed regression assertions remain intact; final test file diff has 210 additions and zero deletions.

## Implementation and regression coverage
- Dirty chunk entries carry their mark generation; acknowledgement removes only entries no newer than the successfully applied result. A mark made during apply, including for the same chunk, remains dirty.
- Full-rebuild intent has its own generation and remains sticky across later partial marks until a qualifying full result is fully applied.
- Store apply completes before uploaded generation, dirty acknowledgement and success statistics advance. An injected partial store-apply failure retains dirty intent; retry converges.
- New-scene reset invalidates the old worker/result. A deterministic test leaves old generation 0 blocked, applies the new scene's full generation 1, then releases/joins the old worker and verifies it cannot alter the new scene.
- Five CPU-only tests: the original sparse superseded full-to-partial test and packed superseded partial-to-partial test, plus same-chunk dirty-during-apply, partial apply failure/retry, and old-worker scene-reset isolation. Existing mesh key and triangle-multiset assertions were not weakened.

## Verification
- Baseline before implementation: `dotnet restore VoxelIsoBlockEditor.sln` PASS; Debug and Release solution builds PASS (0 warnings/errors). Existing Q1 tests: 2 executed, 2 expected failures (sparse expected keys `[0,65536]`, actual `[65536]`; packed missing cavity triangle in chunk 0).
- Final QA, exact final candidate: `dotnet restore VoxelIsoBlockEditor.sln` PASS (already restored); `dotnet build VoxelIsoBlockEditor.sln -c Debug --no-restore` PASS (0 warnings/errors); same Release PASS (0 warnings/errors).
- Test discovery: 5 tests. `dotnet test tests/VoxelIsoBlockEditor.Tests/VoxelIsoBlockEditor.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName~IsoBlockCharacterEditor.Tests.DirtyCoverageRegressionTests"`: PASS, 5/5, 0 failed, 0 skipped. Full project test run with `--no-build`: PASS, 5/5, 0 failed, 0 skipped.
- `git diff --check`: PASS. QA confirmed candidate hashes and exact assertion preservation.
- Role gates: Architect scoped the Q1 fix; Developer implemented and built; independent QA PASS on the exact candidate; independent Code Reviewer PASS with no P0–P1 code findings. Reviewer tests/builds NOT RUN; reviewer verified candidate and inspected source/diff. Repair round 1/2 added only the scene-reset test; no production changes in that round.

## Limits and next step
- WPF/GraphicsDevice runtime, real GPU upload exceptions, interactive scene switching, performance benchmarks and CI: NOT RUN. CPU fake store verifies apply failure/retry but does not establish GPU rollback/transactionality or runtime performance.
- Q2 worker-fault observability and broader recovery remain outside scope and are still open. No package/framework/format changes.
- Next: owner reviews the exact uncommitted diff and decides any separate runtime verification or Git publication. No commit, push or merge was performed.
