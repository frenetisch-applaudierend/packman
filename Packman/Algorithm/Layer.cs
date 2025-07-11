using System.Diagnostics;

namespace Packman;

internal sealed class Layer<TItem>
    where TItem : IItem
{
    private readonly Length yOffset;
    private readonly Length remainingContainerHeight;
    private readonly LayerGaps gaps;

    public static Layer<TItem> Create(Dimensions containerDimensions, Length yOffset, Length height)
    {
        var dimensions = containerDimensions with { Height = height };
        var remainingContainerHeight = containerDimensions.Height - yOffset;

        return new Layer<TItem>(dimensions, yOffset, remainingContainerHeight);
    }

    private Layer(Dimensions dimensions, Length yOffset, Length remainingContainerHeight)
    {
        Dimensions = dimensions;
        this.yOffset = yOffset;
        this.remainingContainerHeight = remainingContainerHeight;

        gaps = new LayerGaps();
    }

    public Dimensions Dimensions { get; private set; }

    public LayerGaps.Gap? FindBestGap()
    {
        return gaps.FindBestGap(Dimensions, remainingContainerHeight);
    }

    public PackedItem<TItem> PackItemIntoGap(LayerGaps.Gap gap, RotatedItem<TItem> item)
    {
        var placedOffset = gaps.PlaceItemInGap(gap, item.Orientation);

        return new PackedItem<TItem>(
            Item: item.Item,
            Location: new Location(X: placedOffset.X, Y: yOffset, Z: placedOffset.Z),
            Orientation: item.Orientation
        );
    }

    public void IgnoreGap(LayerGaps.Gap gap)
    {
        gaps.IgnoreGap(gap);
    }

    public void IncreaseHeightTo(Length newHeight)
    {
        Debug.Assert(newHeight > Dimensions.Height);
        Debug.Assert(newHeight <= remainingContainerHeight);

        Dimensions = Dimensions with { Height = newHeight };
    }
}
