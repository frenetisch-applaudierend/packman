using Packman.Algorithm;

namespace Packman;

/// <summary>
/// Main entry point for 3D bin packing operations using the Packman algorithm.
/// </summary>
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
    /// <returns>The first container in the given list that can fit all the given positions, or null if none found.</returns>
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
    /// <param name="resultComparer">Optional custom comparer to determine what constitutes the "best" result. Defaults to ranking by packed items count.</param>
    /// <param name="options">Options for the search, or null for <see cref="PackingOptions.Default"/>.</param>
    /// <param name="cancellationToken">Token to cancel the packing operation.</param>
    /// <returns>
    /// The optimal packing result according to the specified comparer. When no item fits the
    /// container in any orientation, a result with nothing packed and every position unpacked.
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
        resultComparer ??= PackingResults.RankByPackedItemsCount<TItem, TContainer>();
        options ??= PackingOptions.Default;

        // The search yields nothing when no item fits the container in any orientation, and Max
        // then returns null.
        return Search(positions, container, options.Goal, cancellationToken).Max(resultComparer)
            ?? NothingPacked(positions, container);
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
    /// <returns>All packing results from different iterations.</returns>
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
    /// Packs every iteration the goal calls for, yielding each result as soon as it is ready so
    /// that a caller looking for the first complete packing can stop the search early.
    /// </summary>
    private static IEnumerable<PackingResult<TItem, TContainer>> Search<TItem, TContainer>(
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
