using System.Diagnostics;

namespace Packman;

public static class Packer
{
    public static PackingResult<TItem, TContainer> Pack<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        IComparer<PackingResult<TItem, TContainer>>? resultComparer = null
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        resultComparer ??= new NoComparer<TItem, TContainer>();

        PackingResult<TItem, TContainer>? bestResult = null;

        foreach (var iteration in Context.Initialize(positions, container).Iterations())
        {
            var iterationResult = Pack(iteration);
            if (resultComparer.Compare(iterationResult, bestResult) < 0)
            {
                bestResult = iterationResult;
            }
        }

        Debug.Assert(bestResult is not null);
        return bestResult;
    }

    private static PackingResult<TItem, TContainer> Pack<TItem, TContainer>(
        Iteration<TItem, TContainer> iteration
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        List<PackedItem<TItem>> packedItems = [];

        while (iteration.RemainingPackableHeight > Length.Zero && iteration.UnpackedItems.Count > 0)
        {
            var layer = PackLayer(iteration);

            packedItems.AddRange(layer.PackedItems);

            iteration.RemainingPackableHeight -= layer.Dimensions.Height;
            iteration.InitialLayerHeight = LayerCandidate
                .FindBest(iteration.UnpackedItems, iteration.RemainingContainerDimensions)
                .Height;
        }

        return new PackingResult<TItem, TContainer>(
            Container: iteration.Container,
            ContainerOrientation: iteration.ContainerOrientation,
            PackedItems: packedItems,
            UnpackedPositions: iteration.UnpackedItems.CollectPackablePositions()
        );
    }

    private static Layer<TItem> PackLayer<TItem, TContainer>(Iteration<TItem, TContainer> iteration)
        where TItem : IItem
        where TContainer : IContainer
    {
        var layer = new Layer<TItem>(dimensions: iteration.ContainerOrientation.With(height: iteration.), iteration.RemainingPackableHeight);

        while (layer.FindNextGap(iteration.RemainingContainerDimensions) is { } gap)
        {
            // Find and add best item to fill the gap
            // If no item fits, the gap is ignored
        }

        throw new NotImplementedException();
    }
}

file sealed class NoComparer<TItem, TContainer> : IComparer<PackingResult<TItem, TContainer>>
    where TContainer : IContainer
    where TItem : IItem
{
    public int Compare(PackingResult<TItem, TContainer>? x, PackingResult<TItem, TContainer>? y)
    {
        return 0;
    }
}
