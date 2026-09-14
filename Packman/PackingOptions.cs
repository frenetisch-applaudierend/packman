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
/// layer height, and keeps the best result. The goals differ in how an item narrower than its gap
/// is aligned within it, which decides where the leftover space ends up. The merge rule moves the
/// item against the neighbouring column only when their depths then match, so that the two merge
/// into one. The EB-AFIT rule, used by the reference implementation, also moves it against its
/// neighbour whenever the gap lies against the container's side wall. Neither rule is better for
/// every packing, so the slower goals try both and keep the better result.
/// </remarks>
public enum PackingGoal
{
    /// <summary>
    /// Packs every combination with the merge rule only.
    /// </summary>
    Speed,

    /// <summary>
    /// Packs like <see cref="Speed"/>, then repacks with the EB-AFIT rule the combinations whose
    /// result came within 2% of the best one. Never packs fewer items than <see cref="Speed"/>,
    /// for a few percent more work.
    /// </summary>
    Balanced,

    /// <summary>
    /// Packs every combination with both rules, for about twice the work of <see cref="Speed"/>.
    /// Never packs fewer items than <see cref="Balanced"/>.
    /// </summary>
    Quality,
}
