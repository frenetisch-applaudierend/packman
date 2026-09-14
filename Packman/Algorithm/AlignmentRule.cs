namespace Packman.Algorithm;

/// <summary>
/// How an item narrower than its gap is aligned within it. See
/// <see cref="LayerGaps.PlaceItemInGap"/> for where each rule applies.
/// </summary>
internal enum AlignmentRule
{
    /// <summary>
    /// The item is moved against the column to the right of the gap only when it then merges
    /// with that column; otherwise it stays at the gap's left edge.
    /// </summary>
    MergeOnly,

    /// <summary>
    /// As <see cref="MergeOnly"/>, except that in a gap against the layer's left wall the item is
    /// always moved against the column to its right, as the EB-AFIT reference implementation does
    /// in SITUATION-2 of <c>PackLayer</c>.
    /// </summary>
    EbAfit,
}
