namespace Packman.Testing;

public sealed record TestCaseInput(
    TestContainer Container,
    IReadOnlyList<PackablePosition<TestItem>> Positions
);
