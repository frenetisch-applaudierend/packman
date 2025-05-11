namespace Packman.Tests.Integration;

public static class Comparer
{
    private static readonly EbAfitPacking Packman = new();
    private static readonly LegacyContainerPacking Legacy = new();

    public static void AssertSameResult(IReadOnlyCollection<PackablePosition<int>> positions, IReadOnlyCollection<Container<int>> containers)
    {
        var packmanResult = Packman.Pack(positions, containers);
        var legacyResult = Legacy.Pack(positions, containers);

        Assert.Equal(legacyResult, packmanResult);
    }
}