using System.Buffers;
using System.Collections.ObjectModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static IsoBlockCharacterEditor.RenderSurfaceFlags;

namespace IsoBlockCharacterEditor;

/// <summary>
/// High performance chunk-backed renderer.
/// 
/// Design rules:
/// - Draw() never builds voxel meshes.
/// - A scene change snapshots the BlockPiece collection once and starts a background CPU build.
/// - The UI/MonoGame thread only uploads completed chunk vertex buffers.
/// - Full cubes are greedy meshed per exposed face and per color.
/// - Special block shapes are kept as authored triangle geometry.
/// - Runtime draw path is one DrawPrimitives call per visible chunk.
/// </summary>
public sealed class ChunkedVoxelRenderer : IDisposable
{
    public const int ChunkSize = CoordinateHelper.ChunkSize;
    private const int ChunkShift = CoordinateHelper.ChunkShift;
    private const int ChunkMask = CoordinateHelper.ChunkMask;
    private readonly IRenderChunkStore _chunkStore;

    private volatile bool _dirty = true;
    private readonly ChunkBuildScheduler _buildScheduler;
    private int _gridSize;
    private int _requestedGeneration;
    private int _uploadedGeneration;
    private readonly object _dirtyLock = new();
    private readonly Dictionary<int, int> _dirtyChunks = new();
    private int? _fullRebuildGeneration = 0;
    private int _lastDirtyChunkCount;
    private int _lastRebuiltChunkCount;
    private bool _lastBuildWasFullRebuild = true;
    private double _lastBuildMilliseconds;


    private MeshStats _stats;
    public MeshStats Stats => _stats;

    public ChunkedVoxelRenderer()
        : this(new ChunkBuildScheduler(), new RenderChunkStore())
    {
    }

    internal ChunkedVoxelRenderer(ChunkBuildScheduler buildScheduler, IRenderChunkStore chunkStore)
    {
        _buildScheduler = buildScheduler;
        _chunkStore = chunkStore;
    }

    public readonly record struct MeshStats(
        int Chunks,
        int VisibleChunks,
        int Blocks,
        int Vertices,
        int DrawVertices,
        int Triangles,
        int Quads,
        int DrawCalls,
        int DirtyChunks,
        int RebuiltChunks,
        bool FullRebuild,
        double LastBuildMilliseconds);

    public void MarkDirty() => MarkAllDirty();

    /// <summary>
    /// Hard scene boundary used when switching between normal editor scenes and
    /// packed/procedural stress scenes. It invalidates any in-flight background
    /// build by advancing the generation, drops pending build results, and clears
    /// live GPU chunk buffers so stale geometry can never be uploaded into the
    /// next scene.
    /// </summary>
    public void ResetForNewScene(bool markDirty)
    {
        BuildResult? droppedPendingResult = _buildScheduler.ResetForNewScene();
        droppedPendingResult?.ClearTransientMeshData();

        lock (_dirtyLock)
        {
            _dirtyChunks.Clear();
            unchecked { _requestedGeneration++; }
            _fullRebuildGeneration = markDirty ? _requestedGeneration : null;
            _dirty = markDirty;
            _uploadedGeneration = _requestedGeneration;
            _lastDirtyChunkCount = 0;
            _lastRebuiltChunkCount = 0;
            _lastBuildWasFullRebuild = markDirty;
            _lastBuildMilliseconds = 0;
        }

        _chunkStore.Clear();
        _stats = default;
    }

    public void MarkProceduralFullGridDirty(int gridSize)
    {
        lock (_dirtyLock)
        {
            _dirtyChunks.Clear();
            _fullRebuildGeneration = AdvanceGenerationLocked();
            _dirty = true;
            _gridSize = Math.Clamp(gridSize, 1, 256);
        }
    }

    /// <summary>
    /// Marks only the procedural full-grid chunks affected by a cell edit.
    /// This is used for delete/undelete/sparse overlay edits in 256³ mode so a
    /// single voxel no longer forces a rebuild of the whole procedural shell.
    /// Boundary neighbours are included because a deleted cell can expose a face
    /// in an adjacent chunk.
    /// </summary>
    public void MarkProceduralFullGridCellDirty(int x, int y, int z, int gridSize)
    {
        int safeGridSize = Math.Clamp(gridSize, 1, 256);
        if ((uint)x >= (uint)safeGridSize || (uint)y >= (uint)safeGridSize || (uint)z >= (uint)safeGridSize)
            return;

        int cx = x >> ChunkShift;
        int cy = y >> ChunkShift;
        int cz = z >> ChunkShift;

        lock (_dirtyLock)
        {
            _gridSize = safeGridSize;
            int generation = unchecked(_requestedGeneration + 1);
            if (!_fullRebuildGeneration.HasValue && !_chunkStore.HasLiveChunks)
                _fullRebuildGeneration = generation;

            AddDirtyProceduralChunk(cx, cy, cz, safeGridSize, generation);
            if ((x & ChunkMask) == 0) AddDirtyProceduralChunk(cx - 1, cy, cz, safeGridSize, generation);
            if ((x & ChunkMask) == ChunkMask) AddDirtyProceduralChunk(cx + 1, cy, cz, safeGridSize, generation);
            if ((y & ChunkMask) == 0) AddDirtyProceduralChunk(cx, cy - 1, cz, safeGridSize, generation);
            if ((y & ChunkMask) == ChunkMask) AddDirtyProceduralChunk(cx, cy + 1, cz, safeGridSize, generation);
            if ((z & ChunkMask) == 0) AddDirtyProceduralChunk(cx, cy, cz - 1, safeGridSize, generation);
            if ((z & ChunkMask) == ChunkMask) AddDirtyProceduralChunk(cx, cy, cz + 1, safeGridSize, generation);

            _requestedGeneration = generation;
            _dirty = true;
        }
    }

    public void MarkAllDirty()
    {
        lock (_dirtyLock)
        {
            _dirtyChunks.Clear();
            _fullRebuildGeneration = AdvanceGenerationLocked();
            _dirty = true;
        }
    }

    public void MarkChunkDirty(int cx, int cy, int cz)
    {
        if (cx < 0 || cy < 0 || cz < 0) return;
        lock (_dirtyLock)
        {
            int generation = AdvanceGenerationLocked();
            AddDirtyChunk(cx, cy, cz, generation);
            _dirty = true;
        }
    }

    public void MarkChunkAndNeighborsDirtyForCell(int x, int y, int z)
    {
        int cx = x >> ChunkShift;
        int cy = y >> ChunkShift;
        int cz = z >> ChunkShift;
        lock (_dirtyLock)
        {
            int generation = AdvanceGenerationLocked();
            AddDirtyChunk(cx, cy, cz, generation);
            if ((x & ChunkMask) == 0) AddDirtyChunk(cx - 1, cy, cz, generation);
            if ((x & ChunkMask) == ChunkMask) AddDirtyChunk(cx + 1, cy, cz, generation);
            if ((y & ChunkMask) == 0) AddDirtyChunk(cx, cy - 1, cz, generation);
            if ((y & ChunkMask) == ChunkMask) AddDirtyChunk(cx, cy + 1, cz, generation);
            if ((z & ChunkMask) == 0) AddDirtyChunk(cx, cy, cz - 1, generation);
            if ((z & ChunkMask) == ChunkMask) AddDirtyChunk(cx, cy, cz + 1, generation);
            _dirty = true;
        }
    }

    public void MarkChunksDirtyForPieces(IEnumerable<BlockPiece> pieces, bool includeNeighbors)
    {
        bool any = false;
        lock (_dirtyLock)
        {
            int generation = unchecked(_requestedGeneration + 1);
            foreach (BlockPiece p in pieces)
            {
                int cx = p.X >> ChunkShift;
                int cy = p.Y >> ChunkShift;
                int cz = p.Z >> ChunkShift;
                AddDirtyChunk(cx, cy, cz, generation);
                any = true;

                if (!includeNeighbors)
                    continue;

                if ((p.X & ChunkMask) == 0) AddDirtyChunk(cx - 1, cy, cz, generation);
                if ((p.X & ChunkMask) == ChunkMask) AddDirtyChunk(cx + 1, cy, cz, generation);
                if ((p.Y & ChunkMask) == 0) AddDirtyChunk(cx, cy - 1, cz, generation);
                if ((p.Y & ChunkMask) == ChunkMask) AddDirtyChunk(cx, cy + 1, cz, generation);
                if ((p.Z & ChunkMask) == 0) AddDirtyChunk(cx, cy, cz - 1, generation);
                if ((p.Z & ChunkMask) == ChunkMask) AddDirtyChunk(cx, cy, cz + 1, generation);
            }

            if (any)
            {
                _requestedGeneration = generation;
                _dirty = true;
            }
        }
    }

    private int AdvanceGenerationLocked()
    {
        unchecked { _requestedGeneration++; }
        return _requestedGeneration;
    }

    private void AddDirtyChunk(int cx, int cy, int cz, int generation)
    {
        if (cx < 0 || cy < 0 || cz < 0) return;
        _dirtyChunks[CoordinateHelper.ChunkKey(cx, cy, cz)] = generation;
    }

    private void AddDirtyProceduralChunk(int cx, int cy, int cz, int gridSize, int generation)
    {
        if (cx < 0 || cy < 0 || cz < 0) return;
        int chunksPerAxis = CoordinateHelper.ChunksPerAxis(gridSize);
        if (cx >= chunksPerAxis || cy >= chunksPerAxis || cz >= chunksPerAxis) return;
        _dirtyChunks[CoordinateHelper.ChunkKey(cx, cy, cz)] = generation;
    }

    public void Dispose()
    {
        _buildScheduler.Dispose();

        _chunkStore.Clear();
        lock (_dirtyLock)
        {
            _dirtyChunks.Clear();
            _fullRebuildGeneration = null;
            _dirty = false;
        }
    }


    public void EnsureProceduralFullGridBuilt(GraphicsDevice graphicsDevice, int gridSize)
        => EnsureProceduralFullGridBuilt(graphicsDevice, gridSize, deletedCells: null, buildFocus: new Vector3(gridSize * 0.5f));

    public void EnsureProceduralFullGridBuilt(GraphicsDevice graphicsDevice, int gridSize, IReadOnlyCollection<int>? deletedCells)
        => EnsureProceduralFullGridBuilt(graphicsDevice, gridSize, deletedCells, buildFocus: new Vector3(gridSize * 0.5f));

    public void EnsureProceduralFullGridBuilt(GraphicsDevice graphicsDevice, int gridSize, IReadOnlyCollection<int>? deletedCells, Vector3 buildFocus)
    {
        ApplyPendingBuild(graphicsDevice);

        if (!_dirty || _buildScheduler.IsBusy)
            return;

        int generation;
        int localGridSize;
        int chunksPerAxis;
        bool fullRebuild;
        int[] dirtyKeys;
        int dirtyCount;
        int dirtyChunkCountForStats;

        lock (_dirtyLock)
        {
            if (!_dirty)
                return;

            fullRebuild = _fullRebuildGeneration.HasValue;
            localGridSize = Math.Clamp(gridSize, 1, 256);
            _gridSize = localGridSize;
            chunksPerAxis = CoordinateHelper.ChunksPerAxis(localGridSize);
            dirtyCount = fullRebuild ? 0 : _dirtyChunks.Count;
            dirtyKeys = dirtyCount == 0 ? Array.Empty<int>() : ArrayPool<int>.Shared.Rent(dirtyCount);
            if (dirtyCount > 0)
            {
                int dirtyIndex = 0;
                foreach (int key in _dirtyChunks.Keys)
                    dirtyKeys[dirtyIndex++] = key;
                dirtyCount = dirtyIndex;
            }

            dirtyChunkCountForStats = fullRebuild ? chunksPerAxis * chunksPerAxis * chunksPerAxis : dirtyCount;
            generation = _requestedGeneration;
        }

        if (!fullRebuild && dirtyCount == 0)
        {
            if (dirtyKeys.Length > 0)
                ArrayPool<int>.Shared.Return(dirtyKeys, clearArray: false);
            lock (_dirtyLock)
                _dirty = _fullRebuildGeneration.HasValue || _dirtyChunks.Count > 0;
            return;
        }

        int[] deletedSnapshot;
        int deletedCount = deletedCells?.Count ?? 0;
        bool ownsDeletedSnapshot = deletedCount > 0;
        if (deletedCount > 0)
        {
            deletedSnapshot = ArrayPool<int>.Shared.Rent(deletedCount);
            int deletedIndex = 0;
            foreach (int key in deletedCells!)
                deletedSnapshot[deletedIndex++] = key;
            deletedCount = deletedIndex;
        }
        else
        {
            deletedSnapshot = Array.Empty<int>();
        }

        var source = new PackedFullGridSceneSource(
            localGridSize,
            generation,
            _buildScheduler.SceneId,
            fullRebuild,
            dirtyKeys,
            dirtyCount,
            dirtyChunkCountForStats,
            deletedSnapshot,
            deletedCount,
            ownsDeletedSnapshot,
            buildFocus);

        _buildScheduler.TryStart(source);
    }

    public void EnsureBuilt(GraphicsDevice graphicsDevice, VoxelWorld? world, int gridSize)
        => EnsureBuilt(graphicsDevice, world, gridSize, buildFocus: new Vector3(gridSize * 0.5f));

    public void EnsureBuilt(GraphicsDevice graphicsDevice, VoxelWorld? world, int gridSize, Vector3 buildFocus)
    {
        ApplyPendingBuild(graphicsDevice);

        if (world is null || !_dirty || _buildScheduler.IsBusy)
            return;

        bool fullRebuild;
        int[] dirtyKeys;
        int dirtyCount;
        int dirtyChunkCountForStats;
        int generation;
        int localGridSize = Math.Clamp(gridSize, 1, 256);
        lock (_dirtyLock)
        {
            if (!_dirty)
                return;

            fullRebuild = _fullRebuildGeneration.HasValue;
            dirtyCount = fullRebuild ? 0 : _dirtyChunks.Count;
            dirtyKeys = dirtyCount == 0 ? Array.Empty<int>() : ArrayPool<int>.Shared.Rent(dirtyCount);
            if (dirtyCount > 0)
            {
                int dirtyIndex = 0;
                foreach (int key in _dirtyChunks.Keys)
                    dirtyKeys[dirtyIndex++] = key;
                dirtyCount = dirtyIndex;
            }

            dirtyChunkCountForStats = fullRebuild ? -1 : dirtyCount;
            generation = _requestedGeneration;
        }

        if (!fullRebuild && dirtyCount == 0)
        {
            if (dirtyKeys.Length > 0)
                ArrayPool<int>.Shared.Return(dirtyKeys, clearArray: false);
            lock (_dirtyLock)
                _dirty = _fullRebuildGeneration.HasValue || _dirtyChunks.Count > 0;
            return;
        }

        _gridSize = localGridSize;
        SparseVoxelSceneSource source = SparseVoxelSceneSource.FromWorld(
            world,
            localGridSize,
            generation,
            _buildScheduler.SceneId,
            fullRebuild,
            dirtyKeys,
            dirtyCount,
            dirtyChunkCountForStats,
            buildFocus);

        _buildScheduler.TryStart(source);
    }

    public void EnsureBuilt(GraphicsDevice graphicsDevice, ObservableCollection<BlockPiece>? pieces, int gridSize)
    {
        EnsureBuilt(graphicsDevice, pieces, gridSize, buildFocus: new Vector3(gridSize * 0.5f));
    }

    public void EnsureBuilt(GraphicsDevice graphicsDevice, ObservableCollection<BlockPiece>? pieces, int gridSize, Vector3 buildFocus)
    {
        ApplyPendingBuild(graphicsDevice);

        if (pieces is null || !_dirty || _buildScheduler.IsBusy)
            return;

        bool fullRebuild;
        int[] dirtyKeys;
        int dirtyCount;
        int dirtyChunkCountForStats;
        int generation;
        int localGridSize = Math.Clamp(gridSize, 1, 256);
        lock (_dirtyLock)
        {
            if (!_dirty)
                return;

            fullRebuild = _fullRebuildGeneration.HasValue;
            dirtyCount = fullRebuild ? 0 : _dirtyChunks.Count;
            dirtyKeys = dirtyCount == 0 ? Array.Empty<int>() : ArrayPool<int>.Shared.Rent(dirtyCount);
            if (dirtyCount > 0)
            {
                int dirtyIndex = 0;
                foreach (int key in _dirtyChunks.Keys)
                    dirtyKeys[dirtyIndex++] = key;
                dirtyCount = dirtyIndex;
            }

            dirtyChunkCountForStats = fullRebuild ? -1 : dirtyCount;
            generation = _requestedGeneration;
        }

        if (!fullRebuild && dirtyCount == 0)
        {
            if (dirtyKeys.Length > 0)
                ArrayPool<int>.Shared.Return(dirtyKeys, clearArray: false);
            lock (_dirtyLock)
                _dirty = _fullRebuildGeneration.HasValue || _dirtyChunks.Count > 0;
            return;
        }

        _gridSize = localGridSize;
        SparseVoxelSceneSource source = SparseVoxelSceneSource.FromPieces(
            pieces,
            localGridSize,
            generation,
            _buildScheduler.SceneId,
            fullRebuild,
            dirtyKeys,
            dirtyCount,
            dirtyChunkCountForStats,
            buildFocus);

        _buildScheduler.TryStart(source);
    }

    public void Draw(GraphicsDevice graphicsDevice, BasicEffect effect, BoundingFrustum frustum, Matrix world, Vector3 workspaceOffset, bool enableFrustumCulling, out int visibleChunks, out int drawCalls)
        => DrawInternal(graphicsDevice, effect, frustum, world, enableFrustumCulling, surfaceFilterMask: 0, useSurfaceFilter: false, out visibleChunks, out drawCalls);

    /// <summary>
    /// Draws any chunk set with conservative camera-facing surface filtering.
    /// Chunks that only contain faces pointing away from the camera are skipped before
    /// DrawPrimitives. Chunks with special/authored geometry are marked SurfaceAll at
    /// build time and therefore remain unfiltered. This is draw-time only: it never
    /// changes VoxelWorld, picking, save/load, undo/redo, or editor commands.
    /// </summary>
    public void DrawCameraFiltered(GraphicsDevice graphicsDevice, BasicEffect effect, BoundingFrustum frustum, Matrix world, Vector3 directionFromGridToCamera, bool enableFrustumCulling, out int visibleChunks, out int drawCalls)
    {
        byte visibleSurfaceMask = CalculateVisibleSurfaceMask(directionFromGridToCamera);
        DrawInternal(graphicsDevice, effect, frustum, world, enableFrustumCulling, visibleSurfaceMask, useSurfaceFilter: true, out visibleChunks, out drawCalls);
    }

    /// <summary>
    /// Backwards-named wrapper for packed 256³ full-grid drawing. It now uses the
    /// same filtering path as normal chunk rendering.
    /// </summary>
    public void DrawProceduralFullGridCameraFiltered(GraphicsDevice graphicsDevice, BasicEffect effect, BoundingFrustum frustum, Matrix world, Vector3 directionFromGridToCamera, bool enableFrustumCulling, out int visibleChunks, out int drawCalls)
        => DrawCameraFiltered(graphicsDevice, effect, frustum, world, directionFromGridToCamera, enableFrustumCulling, out visibleChunks, out drawCalls);

    private void DrawInternal(GraphicsDevice graphicsDevice, BasicEffect effect, BoundingFrustum frustum, Matrix world, bool enableFrustumCulling, byte surfaceFilterMask, bool useSurfaceFilter, out int visibleChunks, out int drawCalls)
    {
        ApplyPendingBuild(graphicsDevice);

        visibleChunks = 0;
        drawCalls = 0;

        graphicsDevice.BlendState = BlendState.Opaque;
        graphicsDevice.DepthStencilState = DepthStencilState.Default;
        graphicsDevice.RasterizerState = RasterizerState.CullNone;
        graphicsDevice.SamplerStates[0] = SamplerState.LinearClamp;
        graphicsDevice.Textures[0] = null;
        graphicsDevice.Indices = null;

        effect.World = world;
        effect.VertexColorEnabled = true;
        effect.TextureEnabled = false;
        effect.LightingEnabled = false;
        effect.Alpha = 1f;
        effect.DiffuseColor = Vector3.One;

        _chunkStore.Draw(
            graphicsDevice,
            effect,
            frustum,
            enableFrustumCulling,
            surfaceFilterMask,
            useSurfaceFilter,
            out visibleChunks,
            out drawCalls);

        _stats = _stats with { VisibleChunks = visibleChunks, DrawCalls = drawCalls };
    }

    private static byte CalculateVisibleSurfaceMask(Vector3 directionFromGridToCamera)
    {
        if (directionFromGridToCamera.LengthSquared() > 0.000001f)
            directionFromGridToCamera.Normalize();
        else
            return SurfaceAll;

        const float axisEpsilon = 0.035f;
        byte mask = 0;

        if (directionFromGridToCamera.X > axisEpsilon) mask |= SurfacePosX;
        else if (directionFromGridToCamera.X < -axisEpsilon) mask |= SurfaceNegX;
        else mask |= SurfacePosX | SurfaceNegX;

        if (directionFromGridToCamera.Y > axisEpsilon) mask |= SurfacePosY;
        else if (directionFromGridToCamera.Y < -axisEpsilon) mask |= SurfaceNegY;
        else mask |= SurfacePosY | SurfaceNegY;

        if (directionFromGridToCamera.Z > axisEpsilon) mask |= SurfacePosZ;
        else if (directionFromGridToCamera.Z < -axisEpsilon) mask |= SurfaceNegZ;
        else mask |= SurfacePosZ | SurfaceNegZ;

        return mask == 0 ? SurfaceAll : mask;
    }

    private void ApplyPendingBuild(GraphicsDevice graphicsDevice)
    {
        int requestedGeneration;
        lock (_dirtyLock)
        {
            requestedGeneration = _requestedGeneration;
        }

        BuildResult? result = _buildScheduler.TakePendingResult(requestedGeneration, _uploadedGeneration);
        if (result is null)
            return;

        try
        {
            RenderChunkStoreStats storeStats = _chunkStore.ApplyBuildResult(graphicsDevice, result);
            lock (_dirtyLock)
            {
                if (result.SceneId != _buildScheduler.SceneId)
                    return;

                if (result.FullRebuild &&
                    _fullRebuildGeneration is int fullRebuildGeneration &&
                    IsGenerationAtOrBefore(fullRebuildGeneration, result.Generation))
                {
                    _fullRebuildGeneration = null;
                }

                List<int>? acknowledgedKeys = null;
                foreach ((int key, int dirtyGeneration) in _dirtyChunks)
                {
                    if (IsGenerationAtOrBefore(dirtyGeneration, result.Generation))
                        (acknowledgedKeys ??= new List<int>()).Add(key);
                }

                if (acknowledgedKeys is not null)
                {
                    foreach (int key in acknowledgedKeys)
                        _dirtyChunks.Remove(key);
                }

                _dirty = _fullRebuildGeneration.HasValue || _dirtyChunks.Count > 0;
                _uploadedGeneration = result.Generation;
                _lastDirtyChunkCount = result.DirtyChunkCountForStats;
                _lastBuildMilliseconds = result.BuildMilliseconds;
                _lastRebuiltChunkCount = result.RebuiltChunkKeys.Count;
                _lastBuildWasFullRebuild = result.FullRebuild;
                RecalculateStats(result.BlockCount, storeStats);
            }
        }
        finally
        {
            // The store consumes result data synchronously. Release the transient
            // CPU mesh lists even if a GPU upload fails; dirty intent remains queued.
            result.ClearTransientMeshData();
        }
    }

    private static bool IsGenerationAtOrBefore(int candidate, int acknowledged)
        => unchecked(acknowledged - candidate) >= 0;

    private void RecalculateStats(int blockCount, RenderChunkStoreStats storeStats)
    {
        _stats = new MeshStats(
            storeStats.LiveChunks,
            storeStats.LiveChunks,
            blockCount,
            storeStats.Vertices,
            storeStats.Vertices,
            storeStats.Triangles,
            storeStats.Quads,
            storeStats.LiveChunks,
            _lastDirtyChunkCount < 0 ? storeStats.LiveChunks : _lastDirtyChunkCount,
            _lastRebuiltChunkCount,
            _lastBuildWasFullRebuild,
            _lastBuildMilliseconds);
    }

}
