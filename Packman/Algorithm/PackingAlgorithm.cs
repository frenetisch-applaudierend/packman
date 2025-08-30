using System.Diagnostics;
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

    private static (IReadOnlyList<PackedItem<TItem>>, Length) PackLayer(
        Dimensions containerDimensions,
        Length layerOffset,
        Length initialLayerHeight,
        UnpackedItems<TItem> unpackedItems
    )
    {
        var layer = Layer<TItem>.Create(
            containerDimensions: containerDimensions,
            yOffset: layerOffset,
            height: initialLayerHeight
        );

        var packedItems = new List<PackedItem<TItem>>();
        var nestedLayerInfo = NestedLayerInfo.None;

        while (layer.TryPackNextItem(unpackedItems) is { } packedItem)
        {
            packedItems.Add(packedItem);

            if (packedItem.Orientation.Height > layer.Dimensions.Height)
            {
                nestedLayerInfo = nestedLayerInfo.UpdateForPackedItem(packedItem);
                layer.IncreaseHeightTo(packedItem.Orientation.Height);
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
