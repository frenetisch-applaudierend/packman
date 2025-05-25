using System.Diagnostics;

namespace Packman;

public static class Packer
{
    public static PackingResult<TItem, TContainer> Pack<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        IComparer<PackingResult<TItem, TContainer>>? resultComparer = null,
        CancellationToken cancellationToken = default
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        resultComparer ??= new NoComparer<TItem, TContainer>();

        PackingResult<TItem, TContainer>? bestResult = null;

        foreach (var iteration in Iteration.GenerateAll(positions, container))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var iterationResult = Pack(iteration, positions, container, cancellationToken);

            if (bestResult is null || resultComparer.Compare(iterationResult, bestResult) < 0)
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
        TContainer container,
        CancellationToken cancellationToken
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var layerYOffset = Length.Zero;
        var unpackedItems = new UnpackedItems<TItem>(positions);
        var packedItems = new List<PackedItem<TItem>>();

        var proposedLayerHeight = iteration.InitialLayerHeight;

        while (
            layerYOffset < iteration.ContainerOrientation.Height
            && proposedLayerHeight > Length.Zero
            && unpackedItems.Count > 0
        )
        {
            cancellationToken.ThrowIfCancellationRequested();

            var (packedItemsInLayer, actualLayerHeight) = PackLayer(
                containerDimensions: iteration.ContainerOrientation,
                layerYOffset: layerYOffset,
                layerHeight: proposedLayerHeight,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(packedItemsInLayer);

            layerYOffset += actualLayerHeight;
            proposedLayerHeight = LayerCandidate
                .FindBest(
                    items: [.. unpackedItems.Items],
                    availableDimensions: iteration.ContainerOrientation.With(
                        height: iteration.ContainerOrientation.Height - layerYOffset
                    )
                )
                .Height;
        }

        return new PackingResult<TItem, TContainer>(
            Container: container,
            ContainerOrientation: iteration.ContainerOrientation,
            PackedItems: packedItems,
            UnpackedPositions: unpackedItems.CollectPackablePositions()
        );
    }

    private static (IReadOnlyList<PackedItem<TItem>>, Length) PackLayer<TItem>(
        Dimensions containerDimensions,
        Length layerYOffset,
        Length layerHeight,
        UnpackedItems<TItem> unpackedItems
    )
        where TItem : IItem
    {
        var layer = Layer<TItem>.Create(
            containerDimensions: containerDimensions,
            yOffset: layerYOffset,
            height: layerHeight
        );

        var packedItems = new List<PackedItem<TItem>>();
        var actualLayerHeight = layerHeight;

        while (layer.FindBestGap() is { } gap)
        {
            if (unpackedItems.TryPickBestItemFittingGap(gap, out var item))
            {
                packedItems.Add(layer.PackItemIntoGap(gap, item));
                actualLayerHeight = Length.Max(actualLayerHeight, item.Orientation.Height);
            }
            else
            {
                layer.IgnoreGap(gap);
            }
        }

        return (packedItems, actualLayerHeight);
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
