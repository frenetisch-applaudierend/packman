using System.Diagnostics;

namespace Packman;

internal sealed class Layer<TItem>
    where TItem : IItem
{
    private readonly Length yOffset;
    private readonly Length remainingContainerHeight;
    private readonly LinkedList<GapOffset> gapOffsets = [];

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

        gapOffsets.AddFirst(new GapOffset(X: Length.Zero, Z: Length.Zero));
    }

    public Dimensions Dimensions { get; private set; }

    public Gap? FindBestGap()
    {
        Debug.Assert(gapOffsets.Count > 0);

        var bestOffsetNode = gapOffsets.First!;
        var candidateOffsetNode = bestOffsetNode.Next;

        while (candidateOffsetNode is not null)
        {
            if (candidateOffsetNode.Value.Z < bestOffsetNode.Value.Z)
            {
                bestOffsetNode = candidateOffsetNode;
            }

            candidateOffsetNode = candidateOffsetNode.Next;
        }

        if (bestOffsetNode.Value.Z == Dimensions.Depth)
        {
            return null;
        }

        var nextOffsetX = bestOffsetNode.Next?.Value.X ?? Dimensions.Width;
        var prevOffsetZ = bestOffsetNode.Previous?.Value.Z ?? Dimensions.Depth;
        var nextOffsetZ = bestOffsetNode.Next?.Value.Z ?? Dimensions.Depth;

        var gapOffsetX = bestOffsetNode.Value.X;
        var gapOffsetZ = bestOffsetNode.Value.Z;
        var gapWidth = nextOffsetX - gapOffsetX;
        var gapDepth = Length.Min(prevOffsetZ, nextOffsetZ) - gapOffsetZ;

        return new LinkedGap(
            offsetNode: bestOffsetNode,
            dimensions: new Dimensions(Width: gapWidth, Height: Dimensions.Height, Depth: gapDepth),
            maxDepth: Dimensions.Depth - gapOffsetZ,
            maxHeight: remainingContainerHeight
        );
    }

    public PackedItem<TItem> PackItemIntoGap(Gap gap, RotatedItem<TItem> item)
    {
        var linkedGap = (LinkedGap)gap;

        Debug.Assert(linkedGap.OffsetNode.List == gapOffsets);

        var newGapOffset = new GapOffset(
            linkedGap.OffsetNode.Value.X,
            linkedGap.OffsetNode.Value.Z + item.Orientation.Depth
        );
        var packedGapOffset = linkedGap.OffsetNode.Value;

        LinkedListNode<GapOffset> newNode;

        if (item.Orientation.Width < gap.Dimensions.Width)
        {
            newNode = gapOffsets.AddBefore(linkedGap.OffsetNode, newGapOffset);
            linkedGap.OffsetNode.Value = new GapOffset(
                X: linkedGap.OffsetNode.Value.X + item.Orientation.Width,
                Z: linkedGap.OffsetNode.Value.Z
            );
        }
        else
        {
            Debug.Assert(item.Orientation.Width == gap.Dimensions.Width);

            linkedGap.OffsetNode.Value = newGapOffset;
            newNode = linkedGap.OffsetNode;
        }

        MergeWithNeighboursIfPossible(newNode);

        return new PackedItem<TItem>(
            Item: item.Item,
            Location: new Location(X: packedGapOffset.X, Y: yOffset, Z: packedGapOffset.Z),
            Orientation: item.Orientation
        );
    }

    public void IgnoreGap(Gap gap)
    {
        var linkedGap = (LinkedGap)gap;

        Debug.Assert(linkedGap.OffsetNode.List == gapOffsets);

        var newGapOffset = new GapOffset(
            linkedGap.OffsetNode.Value.X,
            linkedGap.OffsetNode.Value.Z + linkedGap.Dimensions.Depth
        );

        linkedGap.OffsetNode.Value = newGapOffset;
        MergeWithNeighboursIfPossible(linkedGap.OffsetNode);
    }

    public void IncreaseHeightTo(Length newHeight)
    {
        Debug.Assert(newHeight > Dimensions.Height);
        Debug.Assert(newHeight <= remainingContainerHeight);

        Dimensions = Dimensions with { Height = newHeight };
    }

    private void MergeWithNeighboursIfPossible(LinkedListNode<GapOffset> node)
    {
        if (node.Next is { Value.Z: { } nextZ } && nextZ == node.Value.Z)
        {
            gapOffsets.Remove(node.Next);
        }

        if (node.Previous is { Value.Z: { } prevZ } && prevZ == node.Value.Z)
        {
            gapOffsets.Remove(node);
        }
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
    }

    private sealed record GapOffset(Length X, Length Z);
}
