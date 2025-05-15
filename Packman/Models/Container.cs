using System;

namespace Packman;

public interface IContainer
{
    Dimensions Dimensions { get; }
}

public class Container(Dimensions dimensions) : IContainer
{
    public Dimensions Dimensions { get; } = dimensions;
}
