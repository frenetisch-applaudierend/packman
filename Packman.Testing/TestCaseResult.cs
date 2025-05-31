namespace Packman.Testing;

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor
);
