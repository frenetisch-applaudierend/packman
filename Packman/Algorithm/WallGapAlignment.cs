namespace Packman.Algorithm;

/// <summary>
/// Where an item narrower than its gap sits in a gap that has no neighbour on its left and so
/// lies against the layer's wall. In every other gap both values align items alike.
/// </summary>
internal enum WallGapAlignment
{
    /// <summary>
    /// The item is moved against the column to the right of the gap, whether or not the two then
    /// merge, leaving the space it does not fill against the wall.
    /// </summary>
    PreferNeighbour,

    /// <summary>
    /// The item stays at the wall unless moving it against the column to the right of the gap
    /// merges the two, which is how items are aligned in gaps that have neighbours on both sides.
    /// </summary>
    PreferWall,

    /// <summary>
    /// Fills gaps as the reference C# implementation's <c>PackLayer</c> does, for
    /// <see cref="PackingGoal.Compatibility"/>. Aligns like <see cref="PreferNeighbour"/>, except
    /// that in a gap between two columns of equal depth the item goes to the side chosen by the
    /// free space to either wall (SUBSITUATION-4A). It also departs from the other alignments
    /// where the reference differs from them beyond alignment: a column filled to its full width
    /// between two columns of different depth merges with the left one only (SUBSITUATION-4B),
    /// and an item's depth is scored against the gap's left neighbour whenever it has one.
    /// </summary>
    Compatibility,
}
