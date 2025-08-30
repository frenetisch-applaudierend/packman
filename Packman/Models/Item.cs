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
public class Item(Dimensions dimensions) : IItem
{
    /// <summary>
    /// Gets the dimensions of the item.
    /// </summary>
    public Dimensions Dimensions { get; } = dimensions;
}
