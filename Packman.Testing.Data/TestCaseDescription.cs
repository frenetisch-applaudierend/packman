namespace Packman.Testing.Data;

public sealed record TestCaseDescription(
    Container<int> Container,
    IReadOnlyList<PackablePosition<int>> Positions,
    TestCaseResult ExpectedResults);

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor);