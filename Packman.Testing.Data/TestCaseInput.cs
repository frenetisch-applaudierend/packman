namespace Packman.Testing.Data;

public sealed record TestCaseInput(
    TestContainer Container,
    IReadOnlyList<PackablePosition<TestItem>> Positions
);
