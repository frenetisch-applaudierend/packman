using System;

namespace Packman;

public interface IItem
{
    Dimensions Dimensions { get; }
}

public class Item(Dimensions dimensions) : IItem
{
    public Dimensions Dimensions { get; } = dimensions;
}
