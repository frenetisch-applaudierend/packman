using Packman.Algorithm;

namespace Packman;

/// <summary>
/// Manages the gap tracking system for a single layer during packing.
/// Maintains a linked list of available gaps and handles gap updates when items are placed.
/// </summary>
internal sealed class LayerGaps
{
    private readonly LinkedList<GapOffset> gapOffsets = [];
    private readonly WallGapAlignment wallGapAlignment;

    /// <summary>
    /// Initializes a new LayerGaps instance with a single gap covering the entire layer.
    /// </summary>
    /// <param name="wallGapAlignment">Where items narrower than their gap sit in a gap against the layer's wall.</param>
    public LayerGaps(WallGapAlignment wallGapAlignment)
    {
        this.wallGapAlignment = wallGapAlignment;
        gapOffsets.AddFirst(new GapOffset(X: Length.Zero, Z: Length.Zero));
    }

    /// <summary>
    /// Finds the best gap according to leftmost-deepest-first strategy.
    /// Returns null if no valid gaps remain.
    /// </summary>
    public Gap? FindBestGap(Dimensions layerDimensions, Length maxHeight)
    {
        Check.That(gapOffsets.Count > 0);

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
        // overlapping items already packed elsewhere in the layer. This mirrors the reference
        // algorithm's "smallestZ.Pre == null && smallestZ.Post == null" condition.
        var isSoleGap = bestOffsetNode.Previous is null && bestOffsetNode.Next is null;

        // The reference scores the depth fit against the left neighbour whenever there is one,
        // rather than against the nearer of the two neighbours.
        var tieBreakDepth =
            wallGapAlignment == WallGapAlignment.Compatibility
            && bestOffsetNode.Previous is not null
                ? prevOffsetZ - gapOffsetZ
                : gapDepth;

        return new LinkedGap(
            offsetNode: bestOffsetNode,
            dimensions: new Dimensions(
                Width: gapWidth,
                Height: layerDimensions.Height,
                Depth: gapDepth
            ),
            maxDepth: layerDimensions.Depth - gapOffsetZ,
            maxHeight: maxHeight,
            allowsLayerGrowth: isSoleGap,
            endX: nextOffsetX,
            layerWidth: layerDimensions.Width,
            tieBreakDepth: tieBreakDepth
        );
    }

    /// <summary>
    /// Updates the gap structure after placing an item into the specified gap.
    /// Returns the offset where the item was placed.
    /// </summary>
    public GapOffset PlaceItemInGap(Gap gap, Dimensions itemDimensions)
    {
        var linkedGap = (LinkedGap)gap;
        var offsetNode = linkedGap.OffsetNode;

        Check.That(offsetNode.List == gapOffsets);
        Check.That(itemDimensions.Width <= gap.Dimensions.Width);

        var gapOffset = offsetNode.Value;
        var newDepth = gapOffset.Z + itemDimensions.Depth;

        if (itemDimensions.Width == gap.Dimensions.Width)
        {
            // The item spans the gap's full width, so the whole column moves back to the item's
            // far edge. No new column is needed.
            offsetNode.Value = gapOffset with
            {
                Z = newDepth,
            };

            // The reference's SUBSITUATION-4B merges a column filled to its full width with the
            // left neighbour only, even where it now reaches the right neighbour's depth too. The
            // two columns then stay apart, which keeps the next gap narrower.
            var mergesRight = !(
                wallGapAlignment == WallGapAlignment.Compatibility
                && offsetNode.Previous is { } left
                && offsetNode.Next is { } right
                && left.Value.Z != right.Value.Z
            );
            MergeWithNeighboursIfPossible(offsetNode, mergesRight);

            return gapOffset;
        }

        // The item is narrower than the gap, so the gap splits into the column the item now
        // occupies and a shallower remainder that keeps the gap's original depth.
        if (AlignsWithRightNeighbour(linkedGap, newDepth))
        {
            var placedItemOffset = new GapOffset(
                X: linkedGap.EndX - itemDimensions.Width,
                Z: gapOffset.Z
            );
            var newNode = gapOffsets.AddAfter(
                offsetNode,
                new GapOffset(X: placedItemOffset.X, Z: newDepth)
            );

            MergeWithNeighboursIfPossible(newNode);

            return placedItemOffset;
        }
        else
        {
            var newNode = gapOffsets.AddBefore(
                offsetNode,
                new GapOffset(X: gapOffset.X, Z: newDepth)
            );
            offsetNode.Value = gapOffset with { X = gapOffset.X + itemDimensions.Width };

            MergeWithNeighboursIfPossible(newNode);

            return gapOffset;
        }
    }

    /// <summary>
    /// Decides whether an item narrower than its gap is pushed against the column to the right of
    /// the gap instead of being left-aligned within it.
    /// </summary>
    /// <remarks>
    /// An item narrower than its gap splits the gap into the column the item occupies and a
    /// leftover column beside it, and the alignment decides which side that leftover lands on.
    /// Under either alignment it matters when it joins the item's column to a neighbour: a
    /// column filled to exactly the same depth as an adjacent one merges into it, and a wide
    /// merged gap can take items that neither part could take alone. Left-aligning already hugs
    /// the left neighbour, so the item is moved over when the right neighbour is the one it
    /// merges with.
    ///
    /// <see cref="WallGapAlignment.PreferNeighbour"/> also moves the item over, merge or not,
    /// when the gap has nothing to its left and so lies against the layer's left wall. That
    /// leaves the leftover against the wall, where a later dead column can merge with it into a
    /// single wide strip, rather than stranded next to the stack on the right. It is how
    /// SITUATION-1 through SUBSITUATION-4B of <c>PackLayer</c> align, less their choice by free
    /// space in SUBSITUATION-4A, which <see cref="WallGapAlignment.Compatibility"/> adds. Neither
    /// of the first two alignments packs better for every input, which is why
    /// <see cref="PackingGoal"/> can try both.
    /// </remarks>
    private bool AlignsWithRightNeighbour(LinkedGap gap, Length newDepth)
    {
        var offsetNode = gap.OffsetNode;

        // A missing neighbour is a layer wall, which nothing can merge with. The first column
        // always starts at x = 0, so a gap with no left neighbour sits against the left wall.
        if (offsetNode.Next is not { } rightNeighbour)
        {
            return false;
        }

        if (offsetNode.Previous is not { } leftNeighbour)
        {
            return wallGapAlignment != WallGapAlignment.PreferWall
                || newDepth == rightNeighbour.Value.Z;
        }

        var mergesWithLeftNeighbour = newDepth == leftNeighbour.Value.Z;
        var mergesWithRightNeighbour = newDepth == rightNeighbour.Value.Z;

        if (
            wallGapAlignment == WallGapAlignment.Compatibility
            && leftNeighbour.Value.Z == rightNeighbour.Value.Z
        )
        {
            // SUBSITUATION-4A of the reference: the item goes to the right when the free space to
            // the left wall is the smaller, unless it merges with both neighbours, which flips
            // the side. Either way the merged or leftover column is the same width.
            var leftWallNearer = offsetNode.Value.X < gap.LayerWidth - gap.EndX;
            return leftWallNearer == mergesWithLeftNeighbour;
        }

        return mergesWithRightNeighbour && !mergesWithLeftNeighbour;
    }

    /// <summary>
    /// Marks a gap as unusable by moving its Z coordinate forward.
    /// </summary>
    public void IgnoreGap(Gap gap)
    {
        var linkedGap = (LinkedGap)gap;

        Check.That(linkedGap.OffsetNode.List == gapOffsets);

        var newGapOffset = new GapOffset(
            linkedGap.OffsetNode.Value.X,
            linkedGap.OffsetNode.Value.Z + linkedGap.Dimensions.Depth
        );

        linkedGap.OffsetNode.Value = newGapOffset;
        MergeWithNeighboursIfPossible(linkedGap.OffsetNode);
    }

    private void MergeWithNeighboursIfPossible(
        LinkedListNode<GapOffset> node,
        bool mergesRight = true
    )
    {
        if (mergesRight && node.Next is { Value.Z: { } nextZ } && nextZ == node.Value.Z)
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
        bool allowsLayerGrowth,
        Length? tieBreakDepth = null
    )
    {
        public Dimensions Dimensions { get; } = dimensions;
        public Length MaxDepth { get; } = maxDepth;
        public Length MaxHeight { get; } = maxHeight;

        /// <summary>
        /// The depth an item's depth is scored against when everything else ties. The gap's own
        /// depth, except under <see cref="WallGapAlignment.Compatibility"/>.
        /// </summary>
        public Length TieBreakDepth { get; } = tieBreakDepth ?? dimensions.Depth;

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
        bool allowsLayerGrowth,
        Length endX,
        Length layerWidth,
        Length tieBreakDepth
    ) : Gap(dimensions, maxDepth, maxHeight, allowsLayerGrowth, tieBreakDepth)
    {
        public LinkedListNode<GapOffset> OffsetNode { get; } = offsetNode;

        /// <summary>The width of the layer, i.e. where its right wall is.</summary>
        public Length LayerWidth { get; } = layerWidth;

        /// <summary>The gap's right edge, i.e. where the neighbouring column starts.</summary>
        public Length EndX { get; } = endX;
    }

    public sealed record GapOffset(Length X, Length Z);
}
