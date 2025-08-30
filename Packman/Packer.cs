using System.Diagnostics;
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
    /// <returns>The first container in the given list that can fit all the given positions, or null if none found.</returns>
    public static PackingResult<TItem, TContainer>? FindFirstFittingContainer<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        IReadOnlyList<TContainer> containers
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        foreach (var container in containers)
        {
            if (
                PackAllIterations(positions, container, CancellationToken.None)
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
    /// <param name="cancellationToken">Token to cancel the packing operation.</param>
    /// <returns>The optimal packing result according to the specified comparer.</returns>
    public static PackingResult<TItem, TContainer> PackOptimal<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        IComparer<PackingResult<TItem, TContainer>>? resultComparer = null,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        resultComparer ??= PackingResults.RankByPackedItemsCount<TItem, TContainer>();

        var bestResult = PackAllIterations(positions, container, cancellationToken)
            .Max(resultComparer);

        Debug.Assert(bestResult is not null);
        return bestResult;
    }

    /// <summary>
    /// Generates all possible packing results for the given items in the specified container.
    /// </summary>
    /// <typeparam name="TItem">The item type to fit in the container.</typeparam>
    /// <typeparam name="TContainer">The container type.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <param name="cancellationToken">Token to cancel the packing operation.</param>
    /// <returns>All packing results from different iterations.</returns>
    public static IReadOnlyCollection<PackingResult<TItem, TContainer>> PackAll<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return PackAllIterations(positions, container, cancellationToken).ToList();
    }

    private static ParallelQuery<PackingResult<TItem, TContainer>> PackAllIterations<
        TItem,
        TContainer
    >(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return Iteration
            .GenerateAll(positions, container)
            .AsParallel()
            .WithCancellation(cancellationToken)
            .Select(iteration =>
                PackingAlgorithm<TItem, TContainer>.Pack(
                    iteration: iteration,
                    positions: positions,
                    container: container,
                    cancellationToken: cancellationToken
                )
            );
    }
}
