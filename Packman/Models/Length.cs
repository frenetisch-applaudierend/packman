using System.Diagnostics;

namespace Packman;

[DebuggerDisplay("{Millimeters}mm")]
public readonly record struct Length : IComparable<Length>
{
    private Length(int millimeters)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(millimeters);
        Millimeters = millimeters;
    }

    public int Millimeters { get; }

    public static Length Zero => new(0);

    public static Length FromMillimeters(int millimeters) => new(millimeters);

    public static Length FromCentimeters(double centimeters) => new((int)(centimeters * 10));

    public static Length FromMeters(double meters) => new((int)(meters * 1000));

    public Length DifferenceTo(Length other) => new(Math.Abs(Millimeters - other.Millimeters));

    public int CompareTo(Length other)
    {
        return Millimeters.CompareTo(other.Millimeters);
    }

    public override string ToString() => $"{Millimeters}mm";

    public static Length Min(Length left, Length right) =>
        new(Math.Min(left.Millimeters, right.Millimeters));

    public static Length Max(Length left, Length right) =>
        new(Math.Max(left.Millimeters, right.Millimeters));

    public static bool operator <(Length left, Length right)
    {
        return left.Millimeters < right.Millimeters;
    }

    public static bool operator >(Length left, Length right)
    {
        return left.Millimeters > right.Millimeters;
    }

    public static bool operator <=(Length left, Length right)
    {
        return left.Millimeters <= right.Millimeters;
    }

    public static bool operator >=(Length left, Length right)
    {
        return left.Millimeters >= right.Millimeters;
    }

    public static Length operator +(Length left, Length right)
    {
        return new(left.Millimeters + right.Millimeters);
    }

    public static Length operator -(Length left, Length right)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(right, left);

        return new(left.Millimeters - right.Millimeters);
    }
}
