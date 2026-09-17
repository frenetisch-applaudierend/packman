namespace Packman.Algorithm;

/// <summary>
/// Where an item narrower than its gap sits in a gap that has no neighbour on its left and so
/// lies against the layer's wall. In every other gap both values align items alike.
/// </summary>
internal enum WallGapAlignment
{
    /// <summary>
    /// The item is moved against the column to the right of the gap, whether or not the two then
    /// merge, leaving the space it does not fill against the wall. This is what SITUATION-2 of
    /// <c>PackLayer</c> does.
    /// </summary>
    PreferNeighbour,

    /// <summary>
    /// The item stays at the wall unless moving it against the column to the right of the gap
    /// merges the two, which is how items are aligned in gaps that have neighbours on both sides.
    /// </summary>
    PreferWall,
}
