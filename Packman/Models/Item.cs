namespace Packman;

/// <summary>
/// Represents an item that can be packed into a container.
/// </summary>
public interface IItem
{
    /// <summary>
    /// Gets the dimensions of the item.
    /// </summary>
    Dimensions Dimensions { get; }
}

/// <summary>
/// Default implementation of an item with dimensions.
/// </summary>
/// <param name="dimensions">The dimensions of the item.</param>
/// <remarks>
/// Each instance stands for a distinct physical item, so equality is by reference: two items
/// with the same dimensions are not equal. Packing results return the instance that was passed
/// in, which lets callers map packed items back to their own data. To compare items by value,
/// implement <see cref="IItem"/> with your own type.
/// </remarks>
public class Item(Dimensions dimensions) : IItem
{
    /// <summary>
    /// Gets the dimensions of the item.
    /// </summary>
    public Dimensions Dimensions { get; } = dimensions;
}
