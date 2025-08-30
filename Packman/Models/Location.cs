namespace Packman;

/// <summary>
/// Represents a 3D coordinate position.
/// </summary>
/// <param name="X">The X coordinate.</param>
/// <param name="Y">The Y coordinate.</param>
/// <param name="Z">The Z coordinate.</param>
public readonly record struct Location(Length X, Length Y, Length Z)
{
    /// <summary>
    /// Gets a location at the origin (0, 0, 0).
    /// </summary>
    public static readonly Location Zero = default;
}
