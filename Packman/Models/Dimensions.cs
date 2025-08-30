namespace Packman;

/// <summary>
/// Represents the 3D dimensions of an item or container.
/// </summary>
/// <param name="Width">The width dimension.</param>
/// <param name="Height">The height dimension.</param>
/// <param name="Depth">The depth dimension.</param>
public readonly record struct Dimensions(Length Width, Length Height, Length Depth);
