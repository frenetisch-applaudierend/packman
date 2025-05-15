namespace Packman.Testing.Data;

public static class DataSets
{
    public static IEnumerable<TestCaseDescription> GetTestCases()
    {
        using var stream = typeof(DataSets).Assembly.GetManifestResourceStream(
            "Packman.Testing.Data.Complete.json"
        )!;
        return Deserializer.DeserializeTestCases(stream);
    }
}
