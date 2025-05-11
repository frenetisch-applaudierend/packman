namespace Packman.Tests.Integration;

public static class Comparer
{
    private static readonly EbAfitPacking EbAfit = new();
    private static readonly LegacyContainerPacking Legacy = new();
    
    public static void AssertSameResult(IReadOnlyCollection<PackablePosition<int>> positions, IReadOnlyCollection<Container<int>> containers)
    {
        var ebAbfitResult = EbAfit.Pack(positions, containers);
        var legacyResult = Legacy.Pack(positions, containers);
        
        Assert.Equal(ebAbfitResult, legacyResult);
    }
}
