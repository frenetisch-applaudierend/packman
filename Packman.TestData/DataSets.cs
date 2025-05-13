namespace Packman.TestData;

public static class DataSets
{
    public static IEnumerable<TestCaseDescription> GetTestCases()
    {
        using var stream = typeof(DataSets).Assembly.GetManifestResourceStream("Packman.TestData.Complete.json")!;
        return Deserializer.DeserializeTestCases(stream);
    }
}
