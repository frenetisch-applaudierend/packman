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
                layerYOffset: layerYOffset,
                layerHeight: proposedLayerHeight,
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

        while (layer.FindBestGap() is { } gap)
        {
            if (unpackedItems.TryPickBestItemFittingGap(gap, out var item))
            {
                var packedItem = layer.PackItemIntoGap(gap, item);
                packedItems.Add(packedItem);

                if (packedItem.Orientation.Height > layer.Dimensions.Height)
                {
                    var nestedLayerYOffset = layerYOffset + layer.Dimensions.Height;
                    var nestedLayerHeight = packedItem.Orientation.Height - layer.Dimensions.Height;

                    var (nestedPackedItems, _) = PackLayer(
                        containerDimensions: new Dimensions(
                            Width: layer.Dimensions.Width,
                            Height: layerYOffset + packedItem.Orientation.Height,
                            Depth: packedItem.Location.Z
                        ),
                        layerYOffset: nestedLayerYOffset,
                        layerHeight: nestedLayerHeight,
                        unpackedItems: unpackedItems
                    );

                    packedItems.AddRange(nestedPackedItems);

                    layer.IncreaseHeightTo(packedItem.Orientation.Height);
                }
            }
            else
            {
                layer.IgnoreGap(gap);
            }
        }

        return (packedItems, layer.Dimensions.Height);
    }
}
