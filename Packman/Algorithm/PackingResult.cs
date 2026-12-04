namespace Packman;

/// <summary>
/// Represents the result of a packing operation, including successfully packed items and any remaining unpacked items.
/// </summary>
/// <typeparam name="TItem">The type of items that were packed.</typeparam>
/// <typeparam name="TContainer">The type of container used for packing.</typeparam>
/// <param name="Container">The container that was used for packing.</param>
/// <param name="ContainerOrientation">The orientation of the container during packing.</param>
/// <param name="PackedItems">The items that were successfully packed into the container.</param>
/// <param name="UnpackedPositions">The items that could not be packed into the container.</param>
public sealed record PackingResult<TItem, TContainer>(
    TContainer Container,
    Dimensions ContainerOrientation,
    IReadOnlyList<PackedItem<TItem>> PackedItems,
    IReadOnlyList<PackablePosition<TItem>> UnpackedPositions
)
    where TContainer : IContainer
    where TItem : IItem
{
    /// <summary>
    /// Gets a value indicating whether all items were successfully packed (no unpacked items remain).
    /// </summary>
    public bool IsCompletelyPacked => UnpackedPositions.Count == 0;

    /// <summary>
    /// Determines whether this result equals <paramref name="other"/>: the same container and
    /// orientation, and the same packed items and unpacked positions in the same order.
    /// </summary>
    /// <param name="other">The result to compare with.</param>
    /// <returns><see langword="true"/> if both results are equal; otherwise <see langword="false"/>.</returns>
    public bool Equals(PackingResult<TItem, TContainer>? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;

        return Container.Equals(other.Container)
            && ContainerOrientation.Equals(other.ContainerOrientation)
            && PackedItems.SequenceEqual(other.PackedItems)
            && UnpackedPositions.SequenceEqual(other.UnpackedPositions);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        // Equals compares PackedItems/UnpackedPositions by content (SequenceEqual), so the hash
        // must be content-based too -- combining the list references directly (as HashCode.Combine
        // would) breaks the Equals/GetHashCode contract, since IReadOnlyList/List don't override
        // GetHashCode.
        var hash = new HashCode();
        hash.Add(Container);
        hash.Add(ContainerOrientation);

        hash.Add(PackedItems.Count);
        foreach (var packedItem in PackedItems)
        {
            hash.Add(packedItem);
        }

        hash.Add(UnpackedPositions.Count);
        foreach (var unpackedPosition in UnpackedPositions)
        {
            hash.Add(unpackedPosition);
        }

        return hash.ToHashCode();
    }
}

/// <summary>
/// Represents a single item that has been successfully packed into a container.
/// </summary>
/// <typeparam name="TItem">The type of the packed item.</typeparam>
/// <param name="Item">The item that was packed.</param>
/// <param name="Location">The 3D location where the item was placed in the container.</param>
/// <param name="Orientation">The orientation (dimensions) of the item when packed.</param>
public sealed record PackedItem<TItem>(TItem Item, Location Location, Dimensions Orientation);

/// <summary>
/// Provides utility methods for creating and working with packing result comparers.
/// </summary>
public static class PackingResults
{
    /// <summary>
    /// Creates a comparer that ranks packing results by the number of successfully packed items,
    /// and results that pack the same number of items by the total volume of the packed items.
    /// Higher counts, and then higher volumes, are considered better results.
    /// </summary>
    /// <typeparam name="TItem">The type of items being packed.</typeparam>
    /// <typeparam name="TContainer">The type of container being used.</typeparam>
    /// <returns>A comparer that can be used to find the best packing result.</returns>
    public static IComparer<PackingResult<TItem, TContainer>> RankByPackedItemsCount<
        TItem,
        TContainer
    >()
        where TItem : IItem
        where TContainer : IContainer
    {
        return Comparer<PackingResult<TItem, TContainer>>.Create(
            (x, y) =>
            {
                var countComparison = x.PackedItems.Count.CompareTo(y.PackedItems.Count);
                return countComparison != 0
                    ? countComparison
                    : PackedVolume(x).CompareTo(PackedVolume(y));
            }
        );
    }

    /// <summary>
    /// Creates a comparer that ranks packing results by the total volume of the packed items
    /// alone. Higher volumes are considered better results. This is how the reference C#
    /// implementation picks its result, and the default for
    /// <see cref="PackingGoal.Compatibility"/>.
    /// </summary>
    /// <typeparam name="TItem">The type of items being packed.</typeparam>
    /// <typeparam name="TContainer">The type of container being used.</typeparam>
    /// <returns>A comparer that can be used to find the best packing result.</returns>
    public static IComparer<PackingResult<TItem, TContainer>> RankByPackedVolume<
        TItem,
        TContainer
    >()
        where TItem : IItem
        where TContainer : IContainer
    {
        return Comparer<PackingResult<TItem, TContainer>>.Create(
            (x, y) => PackedVolume(x).CompareTo(PackedVolume(y))
        );
    }

    /// <summary>
    /// The total volume of the packed items in cubic millimetres, widened so that it cannot
    /// overflow however large the items are.
    /// </summary>
    private static Int128 PackedVolume<TItem, TContainer>(PackingResult<TItem, TContainer> result)
        where TItem : IItem
        where TContainer : IContainer =>
        result.PackedItems.Aggregate(
            Int128.Zero,
            (volume, packedItem) =>
                volume
                + (Int128)packedItem.Orientation.Width.Millimeters
                    * packedItem.Orientation.Height.Millimeters
                    * packedItem.Orientation.Depth.Millimeters
        );
}
