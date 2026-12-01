using System.Diagnostics;

namespace Packman;

/// <summary>
/// Represents a length measurement in millimeters with factory methods for common units.
/// </summary>
[DebuggerDisplay("{Millimeters}mm")]
public readonly record struct Length : IComparable<Length>
{
    /// <summary>
    /// Initializes a new Length with the specified millimeter value.
    /// </summary>
    /// <param name="millimeters">The length in millimeters. Must be non-negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when millimeters is negative.</exception>
    private Length(int millimeters)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(millimeters);
        Millimeters = millimeters;
    }

    /// <summary>
    /// Gets the length value in millimeters.
    /// </summary>
    public int Millimeters { get; }

    /// <summary>
    /// Gets a zero length value.
    /// </summary>
    public static Length Zero => new(0);

    /// <summary>
    /// Creates a Length from a millimeter value.
    /// </summary>
    /// <param name="millimeters">The length in millimeters. Must be non-negative.</param>
    /// <returns>A new Length instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when millimeters is negative.</exception>
    public static Length FromMillimeters(int millimeters) => new(millimeters);

    /// <summary>
    /// Creates a Length from a centimeter value, rounded to the nearest millimeter.
    /// </summary>
    /// <param name="centimeters">The length in centimeters. Must be a finite, non-negative number.</param>
    /// <returns>A new Length instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when centimeters is negative, NaN or infinite, or too large to represent in millimeters.
    /// </exception>
    public static Length FromCentimeters(double centimeters) =>
        FromScaled(centimeters, millimetersPerUnit: 10, nameof(centimeters));

    /// <summary>
    /// Creates a Length from a meter value, rounded to the nearest millimeter.
    /// </summary>
    /// <param name="meters">The length in meters. Must be a finite, non-negative number.</param>
    /// <returns>A new Length instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when meters is negative, NaN or infinite, or too large to represent in millimeters.
    /// </exception>
    public static Length FromMeters(double meters) =>
        FromScaled(meters, millimetersPerUnit: 1000, nameof(meters));

    /// <summary>
    /// Validates the raw value before rounding, because the cast to int would otherwise turn NaN
    /// into zero, saturate huge values at int.MaxValue, and round tiny negatives up to zero.
    /// </summary>
    private static Length FromScaled(double value, int millimetersPerUnit, string paramName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Must be a finite number.");
        }

        // A comparison rather than ThrowIfNegative, which also rejects -0.0.
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Must be non-negative.");
        }

        var millimeters = Math.Round(value * millimetersPerUnit, MidpointRounding.AwayFromZero);
        if (millimeters > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Must not exceed {int.MaxValue} millimeters."
            );
        }

        return new((int)millimeters);
    }

    /// <summary>
    /// Calculates the absolute difference between this length and another length.
    /// </summary>
    /// <param name="other">The other length to compare with.</param>
    /// <returns>The absolute difference between the two lengths.</returns>
    public Length DifferenceTo(Length other) => new(Math.Abs(Millimeters - other.Millimeters));

    /// <summary>
    /// Compares this length with another length.
    /// </summary>
    /// <param name="other">The other length to compare with.</param>
    /// <returns>A value indicating the relative order of the lengths.</returns>
    public int CompareTo(Length other)
    {
        return Millimeters.CompareTo(other.Millimeters);
    }

    /// <summary>
    /// Returns a string representation of this length.
    /// </summary>
    /// <returns>A string in the format "{millimeters}mm".</returns>
    public override string ToString() => $"{Millimeters}mm";

    /// <summary>
    /// Returns the smaller of two lengths.
    /// </summary>
    /// <param name="left">The first length.</param>
    /// <param name="right">The second length.</param>
    /// <returns>The smaller of the two lengths.</returns>
    public static Length Min(Length left, Length right) =>
        new(Math.Min(left.Millimeters, right.Millimeters));

    /// <summary>
    /// Returns the larger of two lengths.
    /// </summary>
    /// <param name="left">The first length.</param>
    /// <param name="right">The second length.</param>
    /// <returns>The larger of the two lengths.</returns>
    public static Length Max(Length left, Length right) =>
        new(Math.Max(left.Millimeters, right.Millimeters));

    /// <summary>
    /// Determines if the left length is less than the right length.
    /// </summary>
    /// <param name="left">The left length.</param>
    /// <param name="right">The right length.</param>
    /// <returns>True if left is less than right; otherwise, false.</returns>
    public static bool operator <(Length left, Length right)
    {
        return left.Millimeters < right.Millimeters;
    }

    /// <summary>
    /// Determines if the left length is greater than the right length.
    /// </summary>
    /// <param name="left">The left length.</param>
    /// <param name="right">The right length.</param>
    /// <returns>True if left is greater than right; otherwise, false.</returns>
    public static bool operator >(Length left, Length right)
    {
        return left.Millimeters > right.Millimeters;
    }

    /// <summary>
    /// Determines if the left length is less than or equal to the right length.
    /// </summary>
    /// <param name="left">The left length.</param>
    /// <param name="right">The right length.</param>
    /// <returns>True if left is less than or equal to right; otherwise, false.</returns>
    public static bool operator <=(Length left, Length right)
    {
        return left.Millimeters <= right.Millimeters;
    }

    /// <summary>
    /// Determines if the left length is greater than or equal to the right length.
    /// </summary>
    /// <param name="left">The left length.</param>
    /// <param name="right">The right length.</param>
    /// <returns>True if left is greater than or equal to right; otherwise, false.</returns>
    public static bool operator >=(Length left, Length right)
    {
        return left.Millimeters >= right.Millimeters;
    }

    /// <summary>
    /// Adds two lengths together.
    /// </summary>
    /// <param name="left">The first length.</param>
    /// <param name="right">The second length.</param>
    /// <returns>The sum of the two lengths.</returns>
    public static Length operator +(Length left, Length right)
    {
        return new(left.Millimeters + right.Millimeters);
    }

    /// <summary>
    /// Subtracts the right length from the left length.
    /// </summary>
    /// <param name="left">The length to subtract from.</param>
    /// <param name="right">The length to subtract.</param>
    /// <returns>The difference between the two lengths.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the right length is greater than the left length.</exception>
    public static Length operator -(Length left, Length right)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(right, left);

        return new(left.Millimeters - right.Millimeters);
    }
}
