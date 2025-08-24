namespace Packman;

public interface IContainer
{
    Dimensions Dimensions { get; }

    int Cost { get; }
}

public class Container(Dimensions dimensions, int cost = 0) : IContainer
{
    public Dimensions Dimensions { get; } = dimensions;

    public int Cost { get; } = cost;
}
