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
    /// Gets the cost associated with using this container. Expected to be non-negative.
    /// </summary>
    int Cost { get; }
}

/// <summary>
/// Default implementation of a container with dimensions and optional cost.
/// </summary>
/// <remarks>
/// Each instance stands for a distinct container, so equality is by reference: two containers
/// with the same dimensions and cost are not equal. Packing results return the instance that
/// was passed in. To compare containers by value, implement <see cref="IContainer"/> with your
/// own type.
/// </remarks>
public class Container : IContainer
{
    /// <summary>
    /// Initializes a new container.
    /// </summary>
    /// <param name="dimensions">The internal dimensions of the container.</param>
    /// <param name="cost">
    /// The cost associated with using this container. Must be non-negative. Defaults to 0.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when cost is negative.</exception>
    public Container(Dimensions dimensions, int cost = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cost);
        Dimensions = dimensions;
        Cost = cost;
    }

    /// <summary>
    /// Gets the internal dimensions of the container.
    /// </summary>
    public Dimensions Dimensions { get; }

    /// <summary>
    /// Gets the cost associated with using this container.
    /// </summary>
    public int Cost { get; }
}
