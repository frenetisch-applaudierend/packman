using Packman.Algorithm;

namespace Packman;

/// <summary>
/// Main entry point for 3D bin packing operations using the Packman algorithm.
/// </summary>
/// <remarks>
/// Every method is deterministic: the same input gives the same result, down to each item's
/// position and orientation, however the parallel search happens to be scheduled.
/// </remarks>
public static class Packer
{
    /// <summary>
    /// Find the first container in the given list that can fit all the given positions.
    /// </summary>
    /// <typeparam name="TItem">The item type to fit in the container.</typeparam>
    /// <typeparam name="TContainer">The container type.</typeparam>
    /// <param name="positions">The positions to fit in the container.</param>
    /// <param name="containers">The containers to check in the order of preference.</param>
    /// <param name="options">Options for the search, or null for <see cref="PackingOptions.Default"/>.</param>
    /// <param name="cancellationToken">Token to cancel the search.</param>
    /// <returns>
    /// The complete packing of the first iteration that packs everything into the first container
    /// in the given list that can fit all the given positions, or null if none found.
    /// </returns>
    public static PackingResult<TItem, TContainer>? FindFirstFittingContainer<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        IReadOnlyList<TContainer> containers,
        PackingOptions? options = null,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        options ??= PackingOptions.Default;

        foreach (var container in containers)
        {
            if (
                Search(positions, container, options.Goal, cancellationToken)
                    .FirstOrDefault(result => result.IsCompletelyPacked) is
                { } result
            )
            {
                return result;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the optimal packing configuration for the given items in the specified container.
    /// </summary>
    /// <typeparam name="TItem">The item type to fit in the container.</typeparam>
    /// <typeparam name="TContainer">The container type.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <param name="resultComparer">
    /// Optional custom comparer to determine what constitutes the "best" result. Defaults to
    /// <see cref="PackingResults.RankByPackedVolume{TItem,TContainer}"/> for
    /// <see cref="PackingGoal.Compatibility"/> and to
    /// <see cref="PackingResults.RankByPackedItemsCount{TItem,TContainer}"/> for every other goal.
    /// Among results the comparer ranks equal, the one from the earliest iteration is returned.
    /// </param>
    /// <param name="options">Options for the search, or null for <see cref="PackingOptions.Default"/>.</param>
    /// <param name="cancellationToken">Token to cancel the packing operation.</param>
    /// <returns>
    /// The optimal packing result according to the specified comparer. When no item fits the
    /// container in any orientation, a result with nothing packed and every position unpacked;
    /// when there is nothing to pack, a completely packed result with nothing in it.
    /// </returns>
    public static PackingResult<TItem, TContainer> PackOptimal<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        IComparer<PackingResult<TItem, TContainer>>? resultComparer = null,
        PackingOptions? options = null,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        options ??= PackingOptions.Default;
        resultComparer ??=
            options.Goal == PackingGoal.Compatibility
                ? PackingResults.RankByPackedVolume<TItem, TContainer>()
                : PackingResults.RankByPackedItemsCount<TItem, TContainer>();

        PackingResult<TItem, TContainer>? best = null;

        // The search yields its results in iteration order, so replacing the best only when a
        // result is strictly better keeps the earliest of those the comparer ranks equal.
        foreach (var result in Search(positions, container, options.Goal, cancellationToken))
        {
            if (best is null || resultComparer.Compare(result, best) > 0)
            {
                best = result;
            }
        }

        // The search always yields at least one result.
        return best!;
    }

    private static PackingResult<TItem, TContainer> NothingPacked<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return new PackingResult<TItem, TContainer>(
            Container: container,
            ContainerOrientation: container.Dimensions,
            PackedItems: [],
            UnpackedPositions: new UnpackedItems<TItem>(positions).CollectPackablePositions()
        );
    }

    /// <summary>
    /// Generates all possible packing results for the given items in the specified container.
    /// </summary>
    /// <typeparam name="TItem">The item type to fit in the container.</typeparam>
    /// <typeparam name="TContainer">The container type.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <param name="options">Options for the search, or null for <see cref="PackingOptions.Default"/>.</param>
    /// <param name="cancellationToken">Token to cancel the packing operation.</param>
    /// <returns>
    /// All packing results from different iterations, in iteration order. When no iteration can
    /// be packed, because there is nothing to pack or no item fits the container in any
    /// orientation, the single result with nothing packed.
    /// </returns>
    public static IReadOnlyCollection<PackingResult<TItem, TContainer>> PackAll<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        PackingOptions? options = null,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        options ??= PackingOptions.Default;

        return Search(positions, container, options.Goal, cancellationToken).ToList();
    }

    /// <summary>
    /// Packs every iteration the goal calls for, yielding each result as soon as it and the
    /// results of all earlier iterations are ready, so that a caller looking for the first
    /// complete packing can stop the search early.
    /// </summary>
    /// <remarks>
    /// The results come in iteration order, which is the same from run to run, rather than in
    /// the order the parallel search finishes them, which is not.
    /// When no iteration can be packed -- there is nothing to pack, or no item fits the container
    /// in any orientation -- the search yields the single result with nothing packed, so every
    /// entry point gives the same answer for it: completely packed exactly when there was nothing
    /// to pack.
    /// </remarks>
    private static IEnumerable<PackingResult<TItem, TContainer>> Search<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        PackingGoal goal,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var yieldedAny = false;

        foreach (var result in SearchIterations(positions, container, goal, cancellationToken))
        {
            yieldedAny = true;
            yield return result;
        }

        if (!yieldedAny)
        {
            yield return NothingPacked(positions, container);
        }
    }

    private static IEnumerable<PackingResult<TItem, TContainer>> SearchIterations<
        TItem,
        TContainer
    >(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        PackingGoal goal,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var mergeOnlyIterations = Iteration.GenerateAll(
            positions,
            container,
            WallGapAlignment.PreferWall
        );

        return goal switch
        {
            PackingGoal.Speed => Pack(mergeOnlyIterations, positions, container, cancellationToken)
                .Select(packed => packed.Result),
            PackingGoal.Balanced => SearchBalanced(
                mergeOnlyIterations,
                positions,
                container,
                cancellationToken
            ),
            PackingGoal.Quality => Pack(
                    mergeOnlyIterations.Concat(
                        Iteration.GenerateAll(
                            positions,
                            container,
                            WallGapAlignment.PreferNeighbour
                        )
                    ),
                    positions,
                    container,
                    cancellationToken
                )
                .Select(packed => packed.Result),
            PackingGoal.Compatibility => Pack(
                    Iteration.GenerateAll(
                        positions,
                        container.Dimensions.UniqueReferenceOrientations(),
                        WallGapAlignment.Compatibility
                    ),
                    positions,
                    container,
                    cancellationToken
                )
                .Select(packed => packed.Result),
            _ => throw new ArgumentOutOfRangeException(nameof(goal), goal, "Unknown packing goal."),
        };
    }

    /// <summary>
    /// Packs every iteration with <see cref="WallGapAlignment.PreferWall"/>, then repacks with
    /// <see cref="WallGapAlignment.PreferNeighbour"/> the iterations that came within 2% of the
    /// best result.
    /// </summary>
    /// <remarks>
    /// Which alignment packs better depends on the iteration, but an iteration that does well
    /// under one tends to do well under the other. Over the reference corpus, repacking the
    /// iterations within 2% recovers most of what repacking all of them would, for about 7% more
    /// work.
    /// </remarks>
    private static IEnumerable<PackingResult<TItem, TContainer>> SearchBalanced<TItem, TContainer>(
        IEnumerable<Iteration> iterations,
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var firstPass = new List<(Iteration Iteration, int PackedItemsCount)>();

        foreach (
            var (iteration, result) in Pack(iterations, positions, container, cancellationToken)
        )
        {
            firstPass.Add((iteration, result.PackedItems.Count));
            yield return result;
        }

        if (firstPass.Count == 0)
        {
            yield break;
        }

        var bestCount = firstPass.Max(packed => packed.PackedItemsCount);
        var secondPass = firstPass
            .Where(packed => packed.PackedItemsCount * 100 >= bestCount * 98)
            .Select(packed =>
                packed.Iteration with
                {
                    WallGapAlignment = WallGapAlignment.PreferNeighbour,
                }
            );

        foreach (var (_, result) in Pack(secondPass, positions, container, cancellationToken))
        {
            yield return result;
        }
    }

    /// <summary>
    /// Packs the iterations in parallel, yielding the results in the order of
    /// <paramref name="iterations"/>.
    /// </summary>
    /// <remarks>
    /// Keeping the order holds back a finished result until every earlier iteration has finished
    /// too. Over the reference corpus that costs FindFirstFittingContainer and PackOptimal 1-4% of
    /// wall time, about the size of the run-to-run noise, and it is what makes the results
    /// reproducible.
    /// </remarks>
    private static ParallelQuery<(
        Iteration Iteration,
        PackingResult<TItem, TContainer> Result
    )> Pack<TItem, TContainer>(
        IEnumerable<Iteration> iterations,
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return iterations
            .AsParallel()
            .AsOrdered()
            .WithCancellation(cancellationToken)
            .Select(iteration =>
                (
                    iteration,
                    PackingAlgorithm<TItem, TContainer>.Pack(
                        iteration: iteration,
                        positions: positions,
                        container: container,
                        cancellationToken: cancellationToken
                    )
                )
            );
    }
}
