namespace Packman;

internal sealed class Layer<TItem>
    where TItem : IItem
{
    private readonly List<PackedItem<TItem>> packedItems = [];
    private readonly LinkedList<GapOffset> gapOffsets = [];

    public Layer(Dimensions dimensions, Length remainingContainerHeight)
    {
        Dimensions = dimensions;
        RemainingContainerHeight = remainingContainerHeight;
        gapOffsets.AddFirst(new GapOffset(X: Length.Zero, Z: Length.Zero));
    }

    public IReadOnlyList<PackedItem<TItem>> PackedItems => packedItems;
    public Dimensions Dimensions { get; }
    public Length RemainingContainerHeight { get; }

    public Gap? FindBestGap()
    {
        // var potentialGap = gapOffsets.First();
        // return new Gap(
        //     Dimensions: new Dimensions(
        //         Width: potentialGap.Width,
        //         Height: Dimensions.Height,
        //         Depth: potentialGap.Depth
        //     ),
        //     MaxDepth: Dimensions.Depth,
        //     MaxHeight: remainingContainerHeight
        // );

        throw new NotImplementedException();
    }

    public void PackItemIntoGap(Gap gap, TItem item, Dimensions orientation)
    {
        var linkedGap = LinkedGap.CheckAndConvert(gap, gapOffsets);

        throw new NotImplementedException();
    }

    public void IgnoreGap(Gap gap)
    {
        var linkedGap = LinkedGap.CheckAndConvert(gap, gapOffsets);

        throw new NotImplementedException();
    }

    public abstract class Gap(Dimensions dimensions, Length maxDepth, Length maxHeight)
    {
        public Dimensions Dimensions { get; } = dimensions;
        public Length MaxDepth { get; } = maxDepth;
        public Length MaxHeight { get; } = maxHeight;
    }

    private sealed class LinkedGap(
        LinkedListNode<GapOffset> offsetNode,
        Dimensions dimensions,
        Length maxDepth,
        Length maxHeight
    ) : Gap(dimensions, maxDepth, maxHeight)
    {
        public LinkedListNode<GapOffset> OffsetNode { get; } = offsetNode;

        public bool Handled { get; set; } = false;

        public static LinkedGap CheckAndConvert(Gap gap, LinkedList<GapOffset> expectedSourceList)
        {
            if (gap is not LinkedGap linkedGap)
            {
                throw new ArgumentException("Expected a LinkedGap", nameof(gap));
            }

            if (!ReferenceEquals(linkedGap.OffsetNode.List, expectedSourceList))
            {
                throw new ArgumentException("The gap was not created by this layer", nameof(gap));
            }

            if (linkedGap.Handled)
            {
                throw new InvalidOperationException("The gap has already been handled.");
            }

            linkedGap.Handled = true;
            return linkedGap;
        }
    }

    private sealed record GapOffset(Length X, Length Z);
}
