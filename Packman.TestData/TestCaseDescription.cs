namespace Packman.TestData;

public sealed record TestCaseDescription(
    Container<int> Container,
    IReadOnlyList<PackablePosition<int>> Positions,
    TestCaseResult ExpectedResult);

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor);