using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Packman;

/// <summary>
/// Guards the packing algorithm's internal invariants in every build configuration.
/// </summary>
/// <remarks>
/// Unlike <see cref="Debug.Assert(bool)"/>, these checks stay active in Release builds, so a
/// broken invariant fails loudly instead of silently producing an invalid packing. A violation
/// is always a bug in Packman, never the caller's fault, hence <see cref="UnreachableException"/>.
/// </remarks>
internal static class Check
{
    public static void That(
        [DoesNotReturnIf(false)] bool condition,
        [CallerArgumentExpression(nameof(condition))] string? expression = null
    )
    {
        if (!condition)
        {
            throw new UnreachableException($"Packman invariant violated: {expression}");
        }
    }
}
