namespace Packman.Testing.Data;

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor
);
