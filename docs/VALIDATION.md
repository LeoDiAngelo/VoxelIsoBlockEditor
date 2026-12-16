# Validation and acceptance matrix

Follow [AGENT_RULES_V5.md](AGENT_RULES_V5.md). Orchestrator verifies HANDOVER/checkpoint and candidate; specialists use their scoped handoff. For each task record Pass / Fail / Not run, exact command and outcome, test counts, environment, and artifacts. A successful build, 0 current errors in IDE, inspected code, or a zero-test invocation is not a runtime test.

## Agent-memory format checks
From the repository root, run `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 SelfTest` and `pwsh -NoLogo -NoProfile -File scripts/AgentMemory.ps1 Validate`. The former is offline and isolated in a uniquely marked temp directory; the latter checks compact numbered history files and `docs/memory/ROADMAP.md`. Missing Orchestrator-owned shared-memory initialization is BLOCKED, not a pass. `ReadRecent` reads at most ten total compact records. Do not edit legacy history files.

## Windows baseline
From repo root in Developer PowerShell, check `git status --short --branch`, `dotnet --info`, then:
```powershell
dotnet restore VoxelIsoBlockEditor.sln
dotnet build VoxelIsoBlockEditor.sln -c Debug --no-restore
dotnet build VoxelIsoBlockEditor.sln -c Release --no-restore
```
Only run tests after discovering a real test project; record actual test count. New tests require owner's approval and appropriate project structure so SDK default compile globs do not include test files in the desktop app. Prefer pure deterministic CPU tests; WPF/GPU tests require Windows and appropriate graphics context.

## Regression matrix
| Area | Acceptance tests |
|---|---|
| Keys and coordinates | Round-trip grid corners and 31/32 boundary; reject -1 and 256 without collision; local index bijection for 32³; active partial grid size. |
| World consistency | Add/delete/paint/transform/move, failed duplicate/invalid operations, palette overflow, count/index/selection equality. |
| Commands | Multi-block shift into old selected cells, cross-chunk movement, collision rejection, undo and redo repeatedly; save state equality. |
| Mesh | Single cube, same/different-color adjacent cubes, adjacent across chunk boundaries, empty rebuilt chunk, full cube with rotation/flip, all authored shapes in rotations/flips; compare coverage rather than demanding identical triangle layout. |
| Async | Gated test source for edit A then B in disjoint chunks before N completes; full → partial replacement; cancellation and old scene publication; exceptions, disposal, one-owner pooled storage; all dirty coverage eventually reaches GPU. |
| Packed mode | 256³ base, delete interior and boundary cells, cavity faces, sparse overlays, paint/move/delete undo, switch repeatedly to normal mode, packed save/load. |
| Persistence | Binary round-trip v2, actual legacy v1 fixture and JSON fixture, truncated/oversize/duplicate/invalid payloads, failed write and failed load preserve previous data; report if fixtures unavailable. |
| Input/camera | Arrow pan, W/A/S/D/Q/E selection move, mouse rotation/wheel, center, DDA hits at edges, authored face orientation, focus. |
| Lifecycle | Main + preview window open/close, resize/minimize/restore/DPI, repeated load/unload, graphics reset; verify no crashes/stale handles. |
| UI interaction | Selection, copy/paste, delete, paint, transform, sample/load/stress, normal vs packed visual equivalence where applicable. |

## Performance methodology
Measure Release build, same machine (owner RTX 3080 if available), resolution/DPI, window, VSync/sampling, graphics driver, seed, camera and overlay flags. Warm up before multiple repeated steady-state trials; separately measure cold startup, scene switch and rapid edit bursts. Match workloads: small sparse, existing 10k/50k/100k/250k stress options where present, and logical 256³ packed scene. Record actual buttons/scenarios discovered in current code. Use profiler/frame timings; median and p95/p99 frame times, FPS, build/upload duration, edit-to-visible latency, dirty/rebuilt/live chunks, draw calls, vertices/triangles, allocations, GC and memory. 60 FPS target is 16.67 ms/frame; do not infer render cost from reported FPS alone. Compare before/after, reject correctness regressions even if faster, state uncertainty. No fabricated numbers. Do not enforce an unmeasured hard speedup; agree thresholds with owner.

## Completion
Inspect git diff for unintended changes; verify each changed path and relevant invariants. Orchestrator records authorized checkpoint evidence and one next step; other roles return proposed concise memory records. Do not automatically commit/push.

## Candidate identity and role gates
Record base revision, HEAD, branch, status and exact candidate diff (hash when available) before each role review. Any changes affecting prior evidence require rerunning the affected gates. Use docs/HANDOFF_TEMPLATE.md. Mandatory unknown or unexecuted tests block release; justify any N/A. Follow docs/AGENT_WORKFLOW.md.

## Independent CI
See docs/CI_QUALITY_GATE.md. Windows build/test workflow is a separate check, not a QA agent. Inspect its actual run and TRX counts before using evidence. No test project was supplied; zero tests cannot grant test PASS. Interactive WPF/GPU and performance remain separate gates.

## Session continuity smoke checks (separate from production gates)
Use docs/SESSION_RECOVERY.md and docs/RECOVERY_CHECKLIST.md to validate real host behavior. Do not confuse a static package check with successful Copilot delegation, restart or checkpoint recovery.
