using System.Diagnostics;
using Packman.Algorithm;

namespace Packman;

public static class Packer
{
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

        var bestResult = Iteration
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
            )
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
        return Iteration
            .GenerateAll(positions, container)
            .AsParallel()
            .WithCancellation(cancellationToken)
            .Select(iteration =>
                PackingAlgorithm<TItem, TContainer>.Pack(
                    iteration,
                    positions,
                    container,
                    cancellationToken
                )
            )
            .ToList();
    }
}
