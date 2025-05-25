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
        var dimensions = containerDimensions.With(height: height);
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

    public Dimensions Dimensions { get; }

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

    public PackedItem<TItem> PackItemIntoGap(Gap gap, TItem item, Dimensions orientation)
    {
        var linkedGap = LinkedGap.CheckAndConvert(gap, gapOffsets);

        var newGapOffset = new GapOffset(
            linkedGap.OffsetNode.Value.X,
            linkedGap.OffsetNode.Value.Z + orientation.Depth
        );

        LinkedListNode<GapOffset> newNode;

        if (orientation.Width < gap.Dimensions.Width)
        {
            newNode = gapOffsets.AddBefore(linkedGap.OffsetNode, newGapOffset);
            linkedGap.OffsetNode.Value = new GapOffset(
                X: linkedGap.OffsetNode.Value.X + orientation.Width,
                Z: linkedGap.OffsetNode.Value.Z
            );
        }
        else
        {
            Debug.Assert(orientation.Width == gap.Dimensions.Width);

            linkedGap.OffsetNode.Value = newGapOffset;
            newNode = linkedGap.OffsetNode;
        }

        MergeWithNeighboursIfPossible(newNode);

        return default!;
    }

    public void IgnoreGap(Gap gap)
    {
        var linkedGap = LinkedGap.CheckAndConvert(gap, gapOffsets);

        throw new NotImplementedException();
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
