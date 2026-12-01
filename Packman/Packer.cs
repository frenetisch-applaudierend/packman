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
                    .Select(searched => searched.Result)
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
    /// <see cref="PackingResults.RankByPackedItemsCount{TItem,TContainer}"/>. Among results the
    /// comparer ranks equal, the one from the earliest iteration is returned, so the result does
    /// not depend on the order in which the parallel search finishes its iterations.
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
        resultComparer ??= PackingResults.RankByPackedItemsCount<TItem, TContainer>();
        options ??= PackingOptions.Default;

        // The parallel search yields its results in whatever order the iterations finish, so ties
        // under the comparer are broken by search order to keep the returned layout stable.
        (int Order, PackingResult<TItem, TContainer> Result)? best = null;

        foreach (var searched in Search(positions, container, options.Goal, cancellationToken))
        {
            if (best is not { } current)
            {
                best = searched;
                continue;
            }

            var comparison = resultComparer.Compare(searched.Result, current.Result);
            if (comparison > 0 || (comparison == 0 && searched.Order < current.Order))
            {
                best = searched;
            }
        }

        // The search always yields at least one result.
        return best!.Value.Result;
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
    /// All packing results from different iterations. When no iteration can be packed, because
    /// there is nothing to pack or no item fits the container in any orientation, the single
    /// result with nothing packed.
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

        return
        [
            .. Search(positions, container, options.Goal, cancellationToken)
                .Select(searched => searched.Result),
        ];
    }

    /// <summary>
    /// Packs every iteration the goal calls for, yielding each result as soon as it is ready so
    /// that a caller looking for the first complete packing can stop the search early.
    /// </summary>
    /// <remarks>
    /// Each result carries its iteration's position in the search, which stays the same from run
    /// to run while the order the results arrive in does not.
    /// When no iteration can be packed -- there is nothing to pack, or no item fits the container
    /// in any orientation -- the search yields the single result with nothing packed, so every
    /// entry point gives the same answer for it: completely packed exactly when there was nothing
    /// to pack.
    /// </remarks>
    private static IEnumerable<(int Order, PackingResult<TItem, TContainer> Result)> Search<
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
        var yieldedAny = false;

        foreach (var searched in SearchIterations(positions, container, goal, cancellationToken))
        {
            yieldedAny = true;
            yield return searched;
        }

        if (!yieldedAny)
        {
            yield return (0, NothingPacked(positions, container));
        }
    }

    private static IEnumerable<(
        int Order,
        PackingResult<TItem, TContainer> Result
    )> SearchIterations<TItem, TContainer>(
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
            PackingGoal.Speed => Pack(
                    mergeOnlyIterations,
                    firstOrder: 0,
                    positions,
                    container,
                    cancellationToken
                )
                .Select(packed => (packed.Order, packed.Result)),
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
                    firstOrder: 0,
                    positions,
                    container,
                    cancellationToken
                )
                .Select(packed => (packed.Order, packed.Result)),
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
    private static IEnumerable<(int Order, PackingResult<TItem, TContainer> Result)> SearchBalanced<
        TItem,
        TContainer
    >(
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
            var (order, iteration, result) in Pack(
                iterations,
                firstOrder: 0,
                positions,
                container,
                cancellationToken
            )
        )
        {
            firstPass.Add((iteration, result.PackedItems.Count));
            yield return (order, result);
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

        foreach (
            var (order, _, result) in Pack(
                secondPass,
                firstOrder: firstPass.Count,
                positions,
                container,
                cancellationToken
            )
        )
        {
            yield return (order, result);
        }
    }

    /// <summary>
    /// Packs the iterations in parallel. Each result is numbered by its iteration's position in
    /// <paramref name="iterations"/>, counting from <paramref name="firstOrder"/>; the results
    /// themselves arrive in whatever order the iterations finish.
    /// </summary>
    private static ParallelQuery<(
        int Order,
        Iteration Iteration,
        PackingResult<TItem, TContainer> Result
    )> Pack<TItem, TContainer>(
        IEnumerable<Iteration> iterations,
        int firstOrder,
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        // Numbered before going parallel, so the number is the position in the source sequence.
        return iterations
            .Select((iteration, index) => (Order: firstOrder + index, Iteration: iteration))
            .AsParallel()
            .WithCancellation(cancellationToken)
            .Select(numbered =>
                (
                    numbered.Order,
                    numbered.Iteration,
                    PackingAlgorithm<TItem, TContainer>.Pack(
                        iteration: numbered.Iteration,
                        positions: positions,
                        container: container,
                        cancellationToken: cancellationToken
                    )
                )
            );
    }
}
