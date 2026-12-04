namespace Packman;

/// <summary>
/// Represents an item with a specified quantity to be packed.
/// </summary>
/// <typeparam name="TItem">The type of item to pack.</typeparam>
/// <param name="Item">The item to pack.</param>
/// <param name="Quantity">The number of instances of this item to pack.</param>
/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="Quantity"/> is negative.</exception>
public sealed record PackablePosition<TItem>(TItem Item, int Quantity)
{
    /// <summary>
    /// Gets the number of instances of <see cref="Item"/> to pack.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is negative.</exception>
    public int Quantity { get; init; } =
        Quantity >= 0
            ? Quantity
            : throw new ArgumentOutOfRangeException(
                nameof(Quantity),
                Quantity,
                "Quantity must not be negative."
            );
}
