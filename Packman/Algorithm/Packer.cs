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

        foreach (var iteration in Iteration.GenerateAll(positions, container))
        {
            var iterationResult = Pack(iteration, positions, container);

            if (resultComparer.Compare(iterationResult, bestResult) < 0)
            {
                bestResult = iterationResult;
            }
        }

        Debug.Assert(bestResult is not null);
        return bestResult;
    }

    private static PackingResult<TItem, TContainer> Pack<TItem, TContainer>(
        Iteration iteration,
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var remainingPackableHeight = iteration.ContainerOrientation.Height;
        var unpackedItems = new UnpackedItems<TItem>(positions);
        var packedItems = new List<PackedItem<TItem>>();

        var currentLayerHeight = iteration.InitialLayerHeight;

        while (remainingPackableHeight > Length.Zero && unpackedItems.Count > 0)
        {
            var remainingContainerDimensions = iteration.ContainerOrientation.With(
                height: remainingPackableHeight
            );
            var packedItemsInLayer = PackLayer(
                remainingContainerDimensions: remainingContainerDimensions,
                layerHeight: currentLayerHeight,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(packedItemsInLayer);

            remainingPackableHeight -= currentLayerHeight;
            currentLayerHeight = LayerCandidate
                .FindBest([.. unpackedItems.Items], remainingContainerDimensions)
                .Height;
        }

        return new PackingResult<TItem, TContainer>(
            Container: container,
            ContainerOrientation: iteration.ContainerOrientation,
            PackedItems: packedItems,
            UnpackedPositions: unpackedItems.CollectPackablePositions()
        );
    }

    private static IEnumerable<PackedItem<TItem>> PackLayer<TItem>(
        Dimensions remainingContainerDimensions,
        Length layerHeight,
        UnpackedItems<TItem> unpackedItems
    )
        where TItem : IItem
    {
        // var layer = new Layer<TItem>(dimensions: iteration.ContainerOrientation.With(height: iteration.), iteration.RemainingPackableHeight);

        // while (layer.FindNextGap(iteration.RemainingContainerDimensions) is { } gap)
        // {
        //     // Find and add best item to fill the gap
        //     // If no item fits, the gap is ignored
        // }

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
