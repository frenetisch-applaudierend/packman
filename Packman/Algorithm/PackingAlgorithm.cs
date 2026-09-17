using Packman.Algorithm;

namespace Packman;

/// <summary>
/// Core packing algorithm implementation that processes a single iteration to pack items into a container using a layer-based approach.
/// </summary>
/// <typeparam name="TItem">The type of items to pack.</typeparam>
/// <typeparam name="TContainer">The type of container.</typeparam>
internal sealed class PackingAlgorithm<TItem, TContainer>
    where TItem : IItem
    where TContainer : IContainer
{
    /// <summary>
    /// Executes the packing algorithm for a specific iteration configuration.
    /// </summary>
    /// <param name="iteration">The iteration configuration specifying container orientation and initial layer height.</param>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The packing result showing packed and unpacked items.</returns>
    public static PackingResult<TItem, TContainer> Pack(
        Iteration iteration,
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        CancellationToken cancellationToken
    )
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
                wallGapAlignment: iteration.WallGapAlignment,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(packedItemsInLayer);

            layerYOffset += actualLayerHeight;
            proposedLayerHeight = LayerCandidate
                .FindBest(
                    positions: unpackedItems.CollectPackablePositions(),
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

    private static (IReadOnlyList<PackedItem<TItem>>, Length) PackLayer(
        Dimensions containerDimensions,
        Length layerOffset,
        Length initialLayerHeight,
        WallGapAlignment wallGapAlignment,
        UnpackedItems<TItem> unpackedItems
    )
    {
        var layer = Layer<TItem>.Create(
            containerDimensions: containerDimensions,
            yOffset: layerOffset,
            height: initialLayerHeight,
            wallGapAlignment: wallGapAlignment
        );

        var packedItems = new List<PackedItem<TItem>>();
        NestedLayerInfo? nestedLayerInfo = null;

        while (layer.TryPackNextItem(unpackedItems) is { } packedItem)
        {
            packedItems.Add(packedItem);

            if (packedItem.Orientation.Height > layer.Dimensions.Height)
            {
                nestedLayerInfo = NestedLayerInfo.UpdateForPackedItem(nestedLayerInfo, packedItem);
                layer.IncreaseHeightTo(packedItem.Orientation.Height);
            }
        }

        if (nestedLayerInfo is { } info)
        {
            var nestedLayerOffset = layerOffset + initialLayerHeight;
            var nestedLayerHeight = info.Height - initialLayerHeight;

            var (nestedPackedItems, _) = PackLayer(
                containerDimensions: new Dimensions(
                    Width: layer.Dimensions.Width,
                    Height: nestedLayerOffset + nestedLayerHeight,
                    Depth: info.Depth
                ),
                layerOffset: nestedLayerOffset,
                initialLayerHeight: nestedLayerHeight,
                wallGapAlignment: wallGapAlignment,
                unpackedItems: unpackedItems
            );

            packedItems.AddRange(nestedPackedItems);
        }

        return (packedItems, layer.Dimensions.Height);
    }
}

/// <summary>
/// Tracks the vertical extent (<see cref="Height"/>) and the depth boundary (<see cref="Depth"/>)
/// of a pending layer-in-layer nested pack, triggered by an item that didn't fit within the
/// current layer's height. <see cref="Depth"/> is fixed to the Z coordinate of the first such
/// item so that the nested layer only reuses the footprint already occupied by shorter items
/// (never the oversized item's own footprint), regardless of whether that Z coordinate happens
/// to be zero.
/// </summary>
file sealed record NestedLayerInfo(Length Height, Length Depth)
{
    public static NestedLayerInfo UpdateForPackedItem<TItem>(
        NestedLayerInfo? current,
        PackedItem<TItem> packedItem
    )
        where TItem : IItem
    {
        return new NestedLayerInfo(
            Height: Length.Max(current?.Height ?? Length.Zero, packedItem.Orientation.Height),
            Depth: current?.Depth ?? packedItem.Location.Z
        );
    }
}
