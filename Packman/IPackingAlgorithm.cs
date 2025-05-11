namespace Packman;

public interface IPackingAlgorithm
{
    PackingResult<TId> Pack<TId>(IEnumerable<PackablePosition<TId>> positions, IEnumerable<Container<TId>> containers);
}

public sealed record PackablePosition<TId>(Item<TId> Item, short Quantity);

public sealed record PackingResult<TId>
{
    public PackingResult(IEnumerable<PackingResultPosition<TId>> Positions)
    {
        this.Positions = Positions.ToArray();
    }

    public IReadOnlyList<PackingResultPosition<TId>> Positions { get; }

    public bool Equals(PackingResult<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Positions.SequenceEqual(other.Positions);
    }

    public override int GetHashCode()
    {
        return Positions.GetHashCode();
    }
}

public sealed record PackingResultPosition<TId>(Item<TId> Item, short PackedQuantity, short UnpackedQuantity);

public sealed record Item<TId>(TId Id, Dimensions Dimensions);

public sealed record Container<TId>(TId Id, Dimensions Dimensions);

public readonly record struct Dimensions(Length Width, Length Height, Length Depth);

public readonly record struct Length(short Millimeters)
{
    public static Length FromMillimeters(short millimeters) => new(millimeters);

    public static Length FromCentimeters(double centimeters) => new((short)(centimeters * 10));
    
    public static Length FromMeters(double meters) => new((short)(meters * 1000));
}