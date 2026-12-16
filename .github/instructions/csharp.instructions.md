---
description: "C# and WPF engineering rules for VoxelIsoBlockEditor"
applyTo: "**/*.cs"
---
Read HANDOVER.md and repository instructions before editing.

- Preserve current public APIs, XAML bindings/event handlers, root namespace and nullable contracts. Match existing naming and patterns; keep code focused, readable and testable.
- Use explicit input validation and checked arithmetic where external data controls indices, counts or allocations. Do not use unsafe packed-key creation on unvalidated input; handle bounds at 0, 31/32 and 255.
- Maintain command atomicity: validate all destinations and IDs before mutation; update VoxelWorld, spatial index, ID map, collection and selection consistently; failures must not leave partial changes. Debug assertions are diagnostic, not release-mode validation.
- Keep WPF Dispatcher/UI state and GPU resources on the owning thread. Build workers only receive immutable snapshots; ensure cancellation and exceptions leave scheduler and dirty coverage recoverable.
- Pooled arrays: track logical count, do not access after Return, release exactly once on every exit. Keep large temporary arrays from retaining unbounded memory. Avoid new allocations in hot loops unless justified with measurements.
- Preserve existing camera, picking, packed overlays, authored meshes, greedy cubes and rendering contracts. Do not change winding, shape rotation, transforms or packed data semantics without targeted tests.
- Do not use LINQ or introduce tuple/delegate/iterator allocations in sensitive renderer/mesh loops. This is not a blanket prohibition on readable non-hot-path code.
- Prefer deterministic tests with explicit seeds, boundary cases and failure injection. Review resource lifetime for load/unload, resize and graphics reset. No broad catch-and-ignore or fire-and-forget faults.
- Report actual build/test outcomes in Swedish. In every workflow, return evidence to Orchestrator; specialists never write HANDOVER or shared memory.
