using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Packman;

/// <summary>
/// Manages a collection of unpacked items during the packing process.
/// Tracks remaining quantities and provides efficient access to items that still need to be packed.
/// </summary>
/// <typeparam name="TItem">The type of items being managed.</typeparam>
internal sealed class UnpackedItems<TItem>
    where TItem : IItem
{
    // TODO: Check if a bag would be a better data structure,
    // might allow Items to be IReadOnlyCollection<TItem>
    private readonly List<UnpackedPosition> unpackedPositions;

    /// <summary>
    /// Initializes a new UnpackedItems collection with the specified packable positions.
    /// </summary>
    /// <param name="packablePositions">The initial collection of items with quantities to track.</param>
    public UnpackedItems(IEnumerable<PackablePosition<TItem>> packablePositions)
    {
        unpackedPositions = [.. packablePositions.Select(UnpackedPosition.From)];
    }

    /// <summary>
    /// Gets the total count of individual items remaining to be packed.
    /// </summary>
    public int Count => unpackedPositions.Where(p => p.Quantity > 0).Sum(p => p.Quantity);

    /// <summary>
    /// Gets all unique items that still have remaining quantities to be packed.
    /// </summary>
    public IEnumerable<TItem> Items =>
        unpackedPositions.Where(pos => pos.Quantity > 0).Select(pos => pos.Item);

    public bool TryPickBestItemFittingGap(
        LayerGaps.Gap gap,
        [MaybeNullWhen(false)] out RotatedItem<TItem> item
    )
    {
        var bestPosition = unpackedPositions
            .Where(pos => pos.Quantity > 0)
            .SelectMany(RotatedPosition.AllRotationsFor)
            .Where(pos =>
                pos.RotatedItem.Orientation.Height <= gap.MaxHeight
                && pos.RotatedItem.Orientation.Width <= gap.Dimensions.Width
                && pos.RotatedItem.Orientation.Depth <= gap.MaxDepth
            )
            .MinOrDefault(new DistanceFromGapComparer(gap));

        if (bestPosition is null)
        {
            item = null;
            return false;
        }

        item = bestPosition.RotatedItem;
        bestPosition.SourcePosition.Quantity -= 1;
        return true;
    }

    /// <summary>
    /// Reverts a previous <see cref="TryPickBestItemFittingGap"/> pick, returning the item to
    /// the pool of items still needing to be packed. Used when a caller decides not to place an
    /// item it picked after all, so it isn't silently lost from the count of packed and
    /// unpacked items.
    /// </summary>
    public void PutBackItem(TItem item)
    {
        var position = unpackedPositions.First(pos =>
            EqualityComparer<TItem>.Default.Equals(pos.Item, item)
        );

        position.Quantity += 1;
    }

    public IReadOnlyList<PackablePosition<TItem>> CollectPackablePositions()
    {
        return
        [
            .. unpackedPositions
                .Where(x => x.Quantity > 0)
                .Select(x => new PackablePosition<TItem>(x.Item, x.Quantity)),
        ];
    }

    private sealed class UnpackedPosition
    {
        public required TItem Item { get; init; }
        public required int Quantity { get; set; }

        public static UnpackedPosition From(PackablePosition<TItem> position)
        {
            return new UnpackedPosition { Item = position.Item, Quantity = position.Quantity };
        }
    }

    private sealed class RotatedPosition
    {
        public required RotatedItem<TItem> RotatedItem { get; init; }
        public required UnpackedPosition SourcePosition { get; init; }

        public static IEnumerable<RotatedPosition> AllRotationsFor(UnpackedPosition position)
        {
            return RotatedItem<TItem>
                .AllRotationsFor(position.Item)
                .Select(rotatedItem => new RotatedPosition
                {
                    RotatedItem = rotatedItem,
                    SourcePosition = position,
                });
        }
    }

    private sealed class DistanceFromGapComparer(LayerGaps.Gap gap) : IComparer<RotatedPosition>
    {
        public int Compare(RotatedPosition? first, RotatedPosition? second)
        {
            // From the paper:
            //
            //   Analyzebox seeks, in precedence order, a box with a y-dimension closest to Hy
            //   but not more than Hmy, with an x-dimension closest to, but not more than Hmx, and a z-
            //   dimension closest to Hz, but not more than Hmz. This means it considers the y-
            //   dimension, then among boxes having the same y-dimension, it looks at the x-dimension,
            //   and finally among the boxes having the same y- and x-dimension, it looks at the z-
            //   dimension. It calculates the differences between the gap's dimensions and the box
            //   dimensions for each box and picks the box with the least differences to be the best fitting
            //   one.
            //
            // * Hy is the current layer height (height of the gap)
            // * Hmy is the maximum height remaining
            // * Hmx is the maximum width remaining (width of the gap)
            // * Hz is the depth of the gap
            // * Hmz is the maximum depth remaining
            //
            // Maximum dimensions were already checked in TryPickBestItemFittingGap

            // Items cannot be null since we only use it in MaxOrDefault()
            Debug.Assert(first is not null);
            Debug.Assert(second is not null);

            var firstDim = first.RotatedItem.Orientation;
            var secondDim = second.RotatedItem.Orientation;

            // Items that are up to the gap height are preferred
            if (
                firstDim.Height <= gap.Dimensions.Height
                && secondDim.Height > gap.Dimensions.Height
            )
            {
                return -1;
            }
            if (
                firstDim.Height > gap.Dimensions.Height
                && secondDim.Height <= gap.Dimensions.Height
            )
            {
                return 1;
            }

            // Items that are closer to the gap height are preferred
            var firstHeightDiff = firstDim.Height.DifferenceTo(gap.Dimensions.Height);
            var secondHeightDiff = secondDim.Height.DifferenceTo(gap.Dimensions.Height);
            if (firstHeightDiff < secondHeightDiff)
            {
                return -1;
            }
            if (firstHeightDiff > secondHeightDiff)
            {
                return 1;
            }

            // Items that are closer to the gap width are preferred
            var firstWidthDiff = firstDim.Width.DifferenceTo(gap.Dimensions.Width);
            var secondWidthDiff = secondDim.Width.DifferenceTo(gap.Dimensions.Width);
            if (firstWidthDiff < secondWidthDiff)
            {
                return -1;
            }
            if (firstWidthDiff > secondWidthDiff)
            {
                return 1;
            }

            // Items that are closer to the gap depth are preferred
            var firstDepthDiff = firstDim.Depth.DifferenceTo(gap.Dimensions.Depth);
            var secondDepthDiff = secondDim.Depth.DifferenceTo(gap.Dimensions.Depth);
            if (firstDepthDiff < secondDepthDiff)
            {
                return -1;
            }
            if (firstDepthDiff > secondDepthDiff)
            {
                return 1;
            }

            return 0;
        }
    }
}

internal sealed record RotatedItem<TItem>(TItem Item, Dimensions Orientation)
    where TItem : IItem
{
    internal static IEnumerable<RotatedItem<TItem>> AllRotationsFor(TItem item)
    {
        return item
            .Dimensions.UniqueOrientations()
            .Select(dim => new RotatedItem<TItem>(item, dim));
    }
}
