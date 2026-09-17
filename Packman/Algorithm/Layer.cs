using System.Diagnostics;
using Packman.Algorithm;

namespace Packman;

/// <summary>
/// Represents a horizontal layer within a container where items can be packed.
/// Manages available space through a gap system and handles item placement within the layer.
/// </summary>
/// <typeparam name="TItem">The type of items to pack into this layer.</typeparam>
internal sealed class Layer<TItem>
    where TItem : IItem
{
    private readonly Length yOffset;
    private readonly Length originalHeight;
    private readonly Length remainingContainerHeight;
    private readonly LayerGaps gaps;

    /// <summary>
    /// Creates a new layer at the specified vertical offset with the given height.
    /// </summary>
    /// <param name="containerDimensions">The dimensions of the container.</param>
    /// <param name="yOffset">The vertical offset where this layer starts.</param>
    /// <param name="height">The height of the layer.</param>
    /// <param name="wallGapAlignment">Where items narrower than their gap sit in a gap against the layer's wall.</param>
    /// <returns>A new layer instance.</returns>
    public static Layer<TItem> Create(
        Dimensions containerDimensions,
        Length yOffset,
        Length height,
        WallGapAlignment wallGapAlignment
    )
    {
        var dimensions = containerDimensions with { Height = height };
        var remainingContainerHeight = containerDimensions.Height - yOffset;

        return new Layer<TItem>(dimensions, yOffset, remainingContainerHeight, wallGapAlignment);
    }

    private Layer(
        Dimensions dimensions,
        Length yOffset,
        Length remainingContainerHeight,
        WallGapAlignment wallGapAlignment
    )
    {
        Dimensions = dimensions;
        this.yOffset = yOffset;
        originalHeight = dimensions.Height;
        this.remainingContainerHeight = remainingContainerHeight;

        gaps = new LayerGaps(wallGapAlignment);
    }

    /// <summary>
    /// Gets the current dimensions of the layer.
    /// </summary>
    public Dimensions Dimensions { get; private set; }

    /// <summary>
    /// Whether the layer has already been grown past its original height by an oversized item,
    /// which means a nested layer-in-layer pack is pending for this layer.
    /// </summary>
    private bool HasGrown => Dimensions.Height > originalHeight;

    private LayerGaps.Gap? FindBestGap()
    {
        return gaps.FindBestGap(Dimensions, remainingContainerHeight);
    }

    private PackedItem<TItem> PackItemIntoGap(LayerGaps.Gap gap, RotatedItem<TItem> item)
    {
        var placedOffset = gaps.PlaceItemInGap(gap, item.Orientation);

        return new PackedItem<TItem>(
            Item: item.Item,
            Location: new Location(X: placedOffset.X, Y: yOffset, Z: placedOffset.Z),
            Orientation: item.Orientation
        );
    }

    private void IgnoreGap(LayerGaps.Gap gap)
    {
        gaps.IgnoreGap(gap);
    }

    public void IncreaseHeightTo(Length newHeight)
    {
        Debug.Assert(newHeight > Dimensions.Height);
        Debug.Assert(newHeight <= remainingContainerHeight);

        Dimensions = Dimensions with { Height = newHeight };
    }

    /// <summary>
    /// Attempts to pack an item from the unpacked items collection into the next available gap.
    /// Returns the packed item if successful, or null if no suitable item can be packed.
    /// </summary>
    public PackedItem<TItem>? TryPackNextItem(UnpackedItems<TItem> unpackedItems)
    {
        while (FindBestGap() is { } gap)
        {
            if (unpackedItems.TryPickBestItemFittingGap(gap, out var item))
            {
                if (
                    item.Orientation.Height > originalHeight
                    && !(gap.AllowsLayerGrowth || HasGrown)
                )
                {
                    // The item doesn't fit within the layer's original height, the layer hasn't
                    // grown yet, and this gap doesn't span the whole (untouched) layer footprint.
                    // Placing it here would grow the layer and trigger a nested layer-in-layer
                    // pack that reuses the footprint above the *original* height boundary --
                    // which would overlap with this item, or with any other item placed elsewhere
                    // in the layer above that boundary. Treat the gap as unusable instead.
                    // Comparing against originalHeight (not the possibly-already-grown
                    // Dimensions.Height) ensures this also rejects items that would fit under a
                    // previous growth but not the original layer, since those would land in the
                    // same excluded space.
                    //
                    // Once the layer has grown, the nested pack is already bounded to the depth
                    // of the item that triggered the first growth, and every later placement in
                    // the layer sits beyond that boundary, so further growth from any gap stays
                    // clear of the nested footprint.
                    //
                    // TryPickBestItemFittingGap already removed this item from the unpacked
                    // pool as a side effect, so it must be returned or it would be lost from
                    // both the packed and unpacked counts.
                    unpackedItems.PutBackItem(item.Item);
                    IgnoreGap(gap);
                    continue;
                }

                return PackItemIntoGap(gap, item);
            }

            IgnoreGap(gap);
        }

        return null;
    }
}
