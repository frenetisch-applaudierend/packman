namespace Packman;

/// <summary>
/// Options that control how <see cref="Packer"/> searches for a packing.
/// </summary>
public sealed record PackingOptions
{
    /// <summary>
    /// The options used when none are given.
    /// </summary>
    public static PackingOptions Default { get; } = new();

    /// <summary>
    /// What the search should favour: a faster search, or a denser packing. Defaults to
    /// <see cref="PackingGoal.Balanced"/>.
    /// </summary>
    public PackingGoal Goal { get; init; } = PackingGoal.Balanced;
}

/// <summary>
/// What the search for a packing should favour.
/// </summary>
/// <remarks>
/// Every goal packs the container once per combination of container orientation and initial
/// layer height, and keeps the best result. The goals differ in where an item narrower than its
/// gap sits when the gap lies against the container's side wall, which decides where the leftover
/// space ends up: one alignment always moves the item against the neighbouring column, the other
/// leaves it at the wall unless moving it makes the two columns merge. Neither is better for
/// every packing, so the slower goals try both and keep the better result.
/// </remarks>
public enum PackingGoal
{
    /// <summary>
    /// Packs every combination with a single alignment.
    /// </summary>
    Speed,

    /// <summary>
    /// Packs like <see cref="Speed"/>, then repacks with the other alignment the combinations
    /// whose result came within 2% of the best one. Never packs fewer items than
    /// <see cref="Speed"/>, for a few percent more work.
    /// </summary>
    Balanced,

    /// <summary>
    /// Packs every combination with both alignments, for about twice the work of
    /// <see cref="Speed"/>.
    /// Never packs fewer items than <see cref="Balanced"/>.
    /// </summary>
    Quality,
}
