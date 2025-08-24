using System.Diagnostics;
using Packman.Algorithm;

namespace Packman;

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
