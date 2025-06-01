using System.Diagnostics;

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
            .Select(iteration => Pack(iteration, positions, container, cancellationToken))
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
            .Select(iteration => Pack(iteration, positions, container, cancellationToken))
            .ToList();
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
                layerOffset: layerYOffset,
                initialLayerHeight: proposedLayerHeight,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(packedItemsInLayer);

            layerYOffset += actualLayerHeight;
            proposedLayerHeight = LayerCandidate
                .FindBest(
                    items: [.. unpackedItems.Items],
                    availableDimensions: iteration.ContainerOrientation with
                    {
                        Height = iteration.ContainerOrientation.Height - layerYOffset,
                    }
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
        Length layerOffset,
        Length initialLayerHeight,
        UnpackedItems<TItem> unpackedItems
    )
        where TItem : IItem
    {
        var layer = Layer<TItem>.Create(
            containerDimensions: containerDimensions,
            yOffset: layerOffset,
            height: initialLayerHeight
        );

        var packedItems = new List<PackedItem<TItem>>();
        var nestedLayerInfo = NestedLayerInfo.None;

        while (layer.FindBestGap() is { } gap)
        {
            if (unpackedItems.TryPickBestItemFittingGap(gap, out var item))
            {
                var packedItem = layer.PackItemIntoGap(gap, item);
                packedItems.Add(packedItem);

                if (packedItem.Orientation.Height > layer.Dimensions.Height)
                {
                    nestedLayerInfo = nestedLayerInfo.UpdateForPackedItem(packedItem);
                    layer.IncreaseHeightTo(packedItem.Orientation.Height);
                }
            }
            else
            {
                layer.IgnoreGap(gap);
            }
        }

        if (nestedLayerInfo != NestedLayerInfo.None)
        {
            var nestedLayerOffset = layerOffset + initialLayerHeight;
            var nestedLayerHeight = nestedLayerInfo.Height - initialLayerHeight;

            var (nestedPackedItems, _) = PackLayer(
                containerDimensions: new Dimensions(
                    Width: layer.Dimensions.Width,
                    Height: nestedLayerOffset + nestedLayerHeight,
                    Depth: nestedLayerInfo.Depth
                ),
                layerOffset: nestedLayerOffset,
                initialLayerHeight: nestedLayerHeight,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(nestedPackedItems);
        }

        return (packedItems, layer.Dimensions.Height);
    }
}

file sealed record NestedLayerInfo(Length Height, Length Depth)
{
    public static NestedLayerInfo None { get; } = new(Length.Zero, Length.Zero);

    public NestedLayerInfo UpdateForPackedItem<TItem>(PackedItem<TItem> packedItem)
    {
        return new NestedLayerInfo(
            Height: Length.Max(Height, packedItem.Orientation.Height),
            Depth: Depth == Length.Zero ? packedItem.Location.Z : Depth
        );
    }
}
