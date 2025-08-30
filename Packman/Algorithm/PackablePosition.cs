namespace Packman;

/// <summary>
/// Represents an item with a specified quantity to be packed.
/// </summary>
/// <typeparam name="TItem">The type of item to pack.</typeparam>
/// <param name="Item">The item to pack.</param>
/// <param name="Quantity">The number of instances of this item to pack.</param>
public sealed record PackablePosition<TItem>(TItem Item, int Quantity);
