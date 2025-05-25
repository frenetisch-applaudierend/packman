namespace Packman;

public readonly record struct Location(Length X, Length Y, Length Z)
{
    public static readonly Location Zero = default;
}
