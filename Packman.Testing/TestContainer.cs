namespace Packman.Testing;

public record TestContainer(int Id, Dimensions Dimensions, int Cost = 0) : IContainer;
