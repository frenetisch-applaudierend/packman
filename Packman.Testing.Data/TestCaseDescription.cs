namespace Packman.Testing.Data;

public sealed record TestCaseDescription(
    string Id,
    Container<int> Container,
    IReadOnlyList<PackablePosition<int>> Positions,
    TestCaseResult ExpectedResults)
{
    public override string ToString() => Id;
}

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor);