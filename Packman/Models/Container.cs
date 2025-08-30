namespace Packman;

/// <summary>
/// Represents a container that can hold items for packing.
/// </summary>
public interface IContainer
{
    /// <summary>
    /// Gets the internal dimensions of the container.
    /// </summary>
    Dimensions Dimensions { get; }

    /// <summary>
    /// Gets the cost associated with using this container.
    /// </summary>
    int Cost { get; }
}

/// <summary>
/// Default implementation of a container with dimensions and optional cost.
/// </summary>
/// <param name="dimensions">The internal dimensions of the container.</param>
/// <param name="cost">The cost associated with using this container. Defaults to 0.</param>
public class Container(Dimensions dimensions, int cost = 0) : IContainer
{
    /// <summary>
    /// Gets the internal dimensions of the container.
    /// </summary>
    public Dimensions Dimensions { get; } = dimensions;

    /// <summary>
    /// Gets the cost associated with using this container.
    /// </summary>
    public int Cost { get; } = cost;
}
