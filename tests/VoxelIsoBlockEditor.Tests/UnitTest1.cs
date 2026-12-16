using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IsoBlockCharacterEditor.Tests;

public sealed class DirtyCoverageRegressionTests
{
    private const int GridSize = 64;
    private static readonly TimeSpan BuildTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task SparseFullBuildSupersededByPartialBuild_PreservesAllChangedChunkCoverage()
    {
        var releaseFirstBuild = new ManualResetEventSlim(initialState: false);
        var probe = new BuildProbe(blockedGeneration: 0, releaseFirstBuild);
        var scheduler = new ChunkBuildScheduler(probe.BeforeBuild, afterBuild: null);
        var store = new RecordingRenderChunkStore();
        var renderer = new ChunkedVoxelRenderer(scheduler, store);
        var pieces = new ObservableCollection<BlockPiece> { Piece(1, 1, 1) };
        Exception? testFailure = null;

        try
        {
            renderer.EnsureBuilt(graphicsDevice: null!, pieces, GridSize);
            await probe.WaitForStartedAsync(0);

            pieces.Add(Piece(40, 1, 1));
            renderer.MarkChunkDirty(1, 0, 0);
            releaseFirstBuild.Set();
            await WaitForWorkerExitAsync(scheduler, 0);

            renderer.EnsureBuilt(graphicsDevice: null!, pieces, GridSize);
            await probe.WaitForStartedAsync(1);
            await WaitForWorkerExitAsync(scheduler, 1);
            renderer.EnsureBuilt(graphicsDevice: null!, pieces, GridSize);

            using SparseVoxelSceneSource cleanSource = SparseVoxelSceneSource.FromPieces(
                pieces,
                GridSize,
                generation: 100,
                scheduler.SceneId,
                fullRebuild: true,
                dirtyChunkKeys: Array.Empty<int>(),
                dirtyChunkCount: 0,
                dirtyChunkCountForStats: 0,
                buildFocus: Vector3.Zero);
            BuildResult cleanFullBuild = cleanSource.Build(CancellationToken.None);

            AssertEquivalentMeshes(cleanFullBuild, store.Meshes);
            Assert.False(scheduler.IsBusy, "The sparse build worker must have exited before test cleanup.");
        }
        catch (Exception exception)
        {
            testFailure = exception;
            throw;
        }
        finally
        {
            await CleanupAfterTestAsync(releaseFirstBuild, scheduler, renderer, testFailure, 0, 1);
        }
    }

    [Fact]
    public async Task PackedPartialBuildSupersededByNewerPartialBuild_PreservesAllChangedChunkCoverage()
    {
        var releaseFirstPartial = new ManualResetEventSlim(initialState: false);
        var probe = new BuildProbe(blockedGeneration: 1, releaseFirstPartial);
        var scheduler = new ChunkBuildScheduler(probe.BeforeBuild, afterBuild: null);
        var store = new RecordingRenderChunkStore();
        var renderer = new ChunkedVoxelRenderer(scheduler, store);
        var deletedCells = new HashSet<int>();
        Exception? testFailure = null;

        try
        {
            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);
            await WaitForWorkerExitAsync(scheduler, 0);
            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);
            Assert.True(store.HasLiveChunks, "The packed baseline build must be accepted before partial invalidation.");

            int firstDeletedCell = CoordinateHelper.CellKey(1, 1, 1);
            int secondDeletedCell = CoordinateHelper.CellKey(40, 1, 1);
            deletedCells.Add(firstDeletedCell);
            renderer.MarkProceduralFullGridCellDirty(1, 1, 1, GridSize);
            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);
            await probe.WaitForStartedAsync(1);

            deletedCells.Add(secondDeletedCell);
            renderer.MarkProceduralFullGridCellDirty(40, 1, 1, GridSize);
            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);
            releaseFirstPartial.Set();
            await WaitForWorkerExitAsync(scheduler, 1);

            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);
            await probe.WaitForStartedAsync(2);
            await WaitForWorkerExitAsync(scheduler, 2);
            renderer.EnsureProceduralFullGridBuilt(graphicsDevice: null!, GridSize, deletedCells);

            int[] currentDeletedCells = deletedCells.ToArray();
            BuildResult cleanFullBuild = ProceduralFullGridBuilder.Build(
                GridSize,
                generation: 100,
                scheduler.SceneId,
                fullRebuild: true,
                dirtyChunkKeys: Array.Empty<int>(),
                dirtyChunkCount: 0,
                deletedCellKeys: currentDeletedCells,
                deletedCellCount: currentDeletedCells.Length,
                buildFocus: Vector3.Zero,
                cancellationToken: CancellationToken.None);

            AssertEquivalentMeshes(cleanFullBuild, store.Meshes);
            Assert.False(scheduler.IsBusy, "The packed build worker must have exited before test cleanup.");
        }
        catch (Exception exception)
        {
            testFailure = exception;
            throw;
        }
        finally
        {
            await CleanupAfterTestAsync(releaseFirstPartial, scheduler, renderer, testFailure, 0, 1, 2);
        }
    }

    private static Task WaitForWorkerExitAsync(ChunkBuildScheduler scheduler, int generation)
    {
        Task workerTask = scheduler.GetWorkerCompletionForTest(generation)
            ?? throw new InvalidOperationException($"No worker task was recorded for generation {generation}.");
        return workerTask.WaitAsync(BuildTimeout);
    }

    private static async Task CleanupAfterTestAsync(
        ManualResetEventSlim releaseGate,
        ChunkBuildScheduler scheduler,
        ChunkedVoxelRenderer renderer,
        Exception? testFailure,
        params int[] generations)
    {
        List<Exception>? cleanupFailures = null;

        try
        {
            releaseGate.Set();
        }
        catch (Exception exception)
        {
            (cleanupFailures ??= new List<Exception>()).Add(exception);
        }

        Task[] workerTasks = generations
            .Select(scheduler.GetWorkerCompletionForTest)
            .Where(static task => task is not null)
            .Cast<Task>()
            .Distinct()
            .ToArray();
        Task allWorkers = Task.WhenAll(workerTasks);
        bool workersExited;
        try
        {
            await allWorkers.WaitAsync(BuildTimeout);
            workersExited = true;
        }
        catch (Exception exception)
        {
            (cleanupFailures ??= new List<Exception>()).Add(exception);
            workersExited = workerTasks.All(static task => task.IsCompleted);
        }

        if (workersExited)
        {
            try
            {
                renderer.Dispose();
            }
            catch (Exception exception)
            {
                (cleanupFailures ??= new List<Exception>()).Add(exception);
            }

            try
            {
                releaseGate.Dispose();
            }
            catch (Exception exception)
            {
                (cleanupFailures ??= new List<Exception>()).Add(exception);
            }
        }
        else
        {
            _ = allWorkers.ContinueWith(
                static (_, state) => GC.KeepAlive(state),
                (releaseGate, scheduler, renderer),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            (cleanupFailures ??= new List<Exception>()).Add(
                new TimeoutException("A build worker is still running; renderer and synchronization objects were left alive."));
        }

        if (cleanupFailures is not null)
        {
            if (testFailure is not null)
                cleanupFailures.Insert(0, testFailure);
            ExceptionDispatchInfo.Capture(new AggregateException(
                testFailure is null ? "Test cleanup failed." : "The test and its cleanup both failed.",
                cleanupFailures)).Throw();
        }
    }

    private static BlockPiece Piece(int x, int y, int z)
        => new() { X = x, Y = y, Z = z, Shape = BlockShape.FullCube };

    private static void AssertEquivalentMeshes(
        BuildResult expected,
        IReadOnlyDictionary<int, VertexPositionColor[]> actual)
    {
        int[] expectedKeys = expected.Chunks.Select(static chunk => chunk.Key).Order().ToArray();
        int[] actualKeys = actual.Keys.Order().ToArray();
        Assert.Equal(expectedKeys, actualKeys);

        foreach (ChunkMeshData expectedChunk in expected.Chunks)
        {
            Assert.True(actual.TryGetValue(expectedChunk.Key, out VertexPositionColor[]? actualVertices));
            AssertTriangleMultisetsEqual(expectedChunk.Vertices, actualVertices!, expectedChunk.Key);
        }
    }

    private static void AssertTriangleMultisetsEqual(
        VertexPositionColor[] expected,
        VertexPositionColor[] actual,
        int chunkKey)
    {
        Dictionary<TriangleSignature, int> expectedCounts = CountTriangles(expected, chunkKey);
        Dictionary<TriangleSignature, int> actualCounts = CountTriangles(actual, chunkKey);

        foreach ((TriangleSignature triangle, int expectedCount) in expectedCounts)
        {
            Assert.True(
                actualCounts.TryGetValue(triangle, out int actualCount),
                $"Chunk {chunkKey} is missing triangle {triangle}.");
            Assert.Equal(expectedCount, actualCount);
        }

        Assert.Equal(expectedCounts.Count, actualCounts.Count);
    }

    private static Dictionary<TriangleSignature, int> CountTriangles(VertexPositionColor[] vertices, int chunkKey)
    {
        Assert.True(vertices.Length % 3 == 0, $"Chunk {chunkKey} contains an incomplete triangle.");
        var counts = new Dictionary<TriangleSignature, int>();
        for (int i = 0; i < vertices.Length; i += 3)
        {
            TriangleSignature signature = CanonicalTriangle(
                ToVertexSignature(vertices[i]),
                ToVertexSignature(vertices[i + 1]),
                ToVertexSignature(vertices[i + 2]));
            counts.TryGetValue(signature, out int count);
            counts[signature] = count + 1;
        }

        return counts;
    }

    private static VertexSignature ToVertexSignature(VertexPositionColor vertex)
        => new(
            vertex.Position.X,
            vertex.Position.Y,
            vertex.Position.Z,
            vertex.Color.R,
            vertex.Color.G,
            vertex.Color.B,
            vertex.Color.A);

    private static TriangleSignature CanonicalTriangle(VertexSignature first, VertexSignature second, VertexSignature third)
    {
        TriangleSignature firstRotation = new(first, second, third);
        TriangleSignature secondRotation = new(second, third, first);
        TriangleSignature thirdRotation = new(third, first, second);

        TriangleSignature canonical = CompareTriangles(firstRotation, secondRotation) <= 0
            ? firstRotation
            : secondRotation;
        return CompareTriangles(canonical, thirdRotation) <= 0 ? canonical : thirdRotation;
    }

    private static int CompareTriangles(TriangleSignature left, TriangleSignature right)
    {
        int comparison = CompareVertices(left.First, right.First);
        if (comparison != 0) return comparison;
        comparison = CompareVertices(left.Second, right.Second);
        return comparison != 0 ? comparison : CompareVertices(left.Third, right.Third);
    }

    private static int CompareVertices(VertexSignature left, VertexSignature right)
    {
        int comparison = left.X.CompareTo(right.X);
        if (comparison != 0) return comparison;
        comparison = left.Y.CompareTo(right.Y);
        if (comparison != 0) return comparison;
        comparison = left.Z.CompareTo(right.Z);
        if (comparison != 0) return comparison;
        comparison = left.R.CompareTo(right.R);
        if (comparison != 0) return comparison;
        comparison = left.G.CompareTo(right.G);
        if (comparison != 0) return comparison;
        comparison = left.B.CompareTo(right.B);
        return comparison != 0 ? comparison : left.A.CompareTo(right.A);
    }

    private readonly record struct VertexSignature(
        float X,
        float Y,
        float Z,
        byte R,
        byte G,
        byte B,
        byte A);

    private readonly record struct TriangleSignature(
        VertexSignature First,
        VertexSignature Second,
        VertexSignature Third);

    private sealed class BuildProbe
    {
        private readonly int _blockedGeneration;
        private readonly ManualResetEventSlim _releaseGate;
        private readonly ConcurrentDictionary<int, TaskCompletionSource<bool>> _started = new();

        public BuildProbe(int blockedGeneration, ManualResetEventSlim releaseGate)
        {
            _blockedGeneration = blockedGeneration;
            _releaseGate = releaseGate;
        }

        public void BeforeBuild(int generation)
        {
            StartedSignal(generation).TrySetResult(true);
            if (generation == _blockedGeneration && !_releaseGate.Wait(BuildTimeout))
                throw new TimeoutException($"Build {generation} was not released within {BuildTimeout}.");
        }

        public Task WaitForStartedAsync(int generation)
            => StartedSignal(generation).Task.WaitAsync(BuildTimeout);

        private TaskCompletionSource<bool> StartedSignal(int generation)
            => _started.GetOrAdd(generation, static _ => NewSignal());

        private static TaskCompletionSource<bool> NewSignal()
            => new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private sealed class RecordingRenderChunkStore : IRenderChunkStore
    {
        private readonly Dictionary<int, VertexPositionColor[]> _meshes = new();

        public bool HasLiveChunks => _meshes.Count > 0;
        public IReadOnlyDictionary<int, VertexPositionColor[]> Meshes => _meshes;

        public RenderChunkStoreStats ApplyBuildResult(GraphicsDevice graphicsDevice, BuildResult result)
        {
            if (result.FullRebuild)
            {
                _meshes.Clear();
            }
            else
            {
                foreach (int key in result.RebuiltChunkKeys)
                    _meshes.Remove(key);
            }

            foreach (ChunkMeshData chunk in result.Chunks)
                _meshes[chunk.Key] = chunk.Vertices;

            return new RenderChunkStoreStats(_meshes.Count, 0, 0, 0);
        }

        public void Draw(
            GraphicsDevice graphicsDevice,
            BasicEffect effect,
            BoundingFrustum frustum,
            bool enableFrustumCulling,
            byte surfaceFilterMask,
            bool useSurfaceFilter,
            out int visibleChunks,
            out int drawCalls)
            => throw new NotSupportedException("The Q1 regression tests must remain CPU-only.");

        public void Clear() => _meshes.Clear();

        public void Dispose() => Clear();
    }
}
