using System.Diagnostics;

namespace Packman;

/// <summary>
/// Manages the gap tracking system for a single layer during packing.
/// Maintains a linked list of available gaps and handles gap updates when items are placed.
/// </summary>
internal sealed class LayerGaps
{
    private readonly LinkedList<GapOffset> gapOffsets = [];

    /// <summary>
    /// Initializes a new LayerGaps instance with a single gap covering the entire layer.
    /// </summary>
    public LayerGaps()
    {
        gapOffsets.AddFirst(new GapOffset(X: Length.Zero, Z: Length.Zero));
    }

    /// <summary>
    /// Finds the best gap according to leftmost-deepest-first strategy.
    /// Returns null if no valid gaps remain.
    /// </summary>
    public Gap? FindBestGap(Dimensions layerDimensions, Length maxHeight)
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

        if (bestOffsetNode.Value.Z == layerDimensions.Depth)
        {
            return null;
        }

        var nextOffsetX = bestOffsetNode.Next?.Value.X ?? layerDimensions.Width;
        var prevOffsetZ = bestOffsetNode.Previous?.Value.Z ?? layerDimensions.Depth;
        var nextOffsetZ = bestOffsetNode.Next?.Value.Z ?? layerDimensions.Depth;

        var gapOffsetX = bestOffsetNode.Value.X;
        var gapOffsetZ = bestOffsetNode.Value.Z;
        var gapWidth = nextOffsetX - gapOffsetX;
        var gapDepth = Length.Min(prevOffsetZ, nextOffsetZ) - gapOffsetZ;

        // This gap is the sole remaining gap when it has no neighbours, i.e. it spans the
        // entire untouched footprint of the layer. Only then is it safe to grow the layer to
        // accommodate an item taller than the current layer height (triggering a nested
        // layer-in-layer pack): the nested layer can then reuse this exact footprint without
        // overlapping items already packed elsewhere in the layer. See the EB-AFIT reference
        // algorithm's "smallestZ.Pre == null && smallestZ.Post == null" condition, which this
        // mirrors.
        var isSoleGap = bestOffsetNode.Previous is null && bestOffsetNode.Next is null;

        return new LinkedGap(
            offsetNode: bestOffsetNode,
            dimensions: new Dimensions(
                Width: gapWidth,
                Height: layerDimensions.Height,
                Depth: gapDepth
            ),
            maxDepth: layerDimensions.Depth - gapOffsetZ,
            maxHeight: maxHeight,
            allowsLayerGrowth: isSoleGap
        );
    }

    /// <summary>
    /// Updates the gap structure after placing an item into the specified gap.
    /// Returns the offset where the item was placed.
    /// </summary>
    public GapOffset PlaceItemInGap(Gap gap, Dimensions itemDimensions)
    {
        var linkedGap = (LinkedGap)gap;

        Debug.Assert(linkedGap.OffsetNode.List == gapOffsets);

        var newGapOffset = new GapOffset(
            linkedGap.OffsetNode.Value.X,
            linkedGap.OffsetNode.Value.Z + itemDimensions.Depth
        );
        var placedItemOffset = linkedGap.OffsetNode.Value;

        LinkedListNode<GapOffset> newNode;

        if (itemDimensions.Width < gap.Dimensions.Width)
        {
            newNode = gapOffsets.AddBefore(linkedGap.OffsetNode, newGapOffset);
            linkedGap.OffsetNode.Value = new GapOffset(
                X: linkedGap.OffsetNode.Value.X + itemDimensions.Width,
                Z: linkedGap.OffsetNode.Value.Z
            );
        }
        else
        {
            Debug.Assert(itemDimensions.Width == gap.Dimensions.Width);

            linkedGap.OffsetNode.Value = newGapOffset;
            newNode = linkedGap.OffsetNode;
        }

        MergeWithNeighboursIfPossible(newNode);

        return placedItemOffset;
    }

    /// <summary>
    /// Marks a gap as unusable by moving its Z coordinate forward.
    /// </summary>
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

    public abstract class Gap(
        Dimensions dimensions,
        Length maxDepth,
        Length maxHeight,
        bool allowsLayerGrowth
    )
    {
        public Dimensions Dimensions { get; } = dimensions;
        public Length MaxDepth { get; } = maxDepth;
        public Length MaxHeight { get; } = maxHeight;

        /// <summary>
        /// Whether an item taller than the current layer height may be placed in this gap,
        /// growing the layer height and triggering a nested layer-in-layer pack. Only true
        /// when this gap spans the entire untouched footprint of the layer.
        /// </summary>
        public bool AllowsLayerGrowth { get; } = allowsLayerGrowth;
    }

    private sealed class LinkedGap(
        LinkedListNode<GapOffset> offsetNode,
        Dimensions dimensions,
        Length maxDepth,
        Length maxHeight,
        bool allowsLayerGrowth
    ) : Gap(dimensions, maxDepth, maxHeight, allowsLayerGrowth)
    {
        public LinkedListNode<GapOffset> OffsetNode { get; } = offsetNode;
    }

    public sealed record GapOffset(Length X, Length Z);
}
