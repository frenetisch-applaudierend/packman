namespace Packman.Testing.Data;

public sealed record TestCaseDescription(
    string Id,
    TestContainer Container,
    IReadOnlyList<PackablePosition<TestItem>> Positions,
    TestCaseResult ExpectedResults
)
{
    public static IReadOnlyList<TestCaseDescription> LoadFromStream(Stream stream)
    {
        return Deserializer.DeserializeTestCases(stream);
    }
    
    public override string ToString() => Id;
}

public sealed record TestCaseResult(
    int TotalItems,
    int PackedItems,
    double ContainerVolumeUtilizationFactor,
    double PackedItemsVolumeFactor
);

public record TestContainer(int Id, Dimensions Dimensions) : IContainer;

public record TestItem(int Id, Dimensions Dimensions) : IItem;
