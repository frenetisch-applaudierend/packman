using Packman.Util.Cli.Reference;
using Shouldly;

namespace Packman.Util.Cli.Tests;

public class ReferenceTimeoutShould
{
    // Among the slowest cases of the corpus: --compare-all packs it in roughly 250ms on a
    // developer machine, far above the timeout below.
    private const string SlowTestCase = "51 2507505 7";

    [Fact]
    public async Task InterruptATestCaseThatIsStillPacking()
    {
        var output = new StringWriter();
        var originalOutput = Console.Out;
        Console.SetOut(output);
        int exitCode;
        try
        {
            exitCode = await ReferenceTestRunner.ExecuteAsync(
                new FileInfo(Path.Combine(AppContext.BaseDirectory, "Data", "Complete.json")),
                [SlowTestCase],
                DetailLevel.Summary,
                compareAll: true,
                timeout: TimeSpan.FromMilliseconds(10),
                PackingOptions.Default,
                TestContext.Current.CancellationToken
            );
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        exitCode.ShouldBe(0);
        output.ToString().ShouldMatch($@"{SlowTestCase}\s+TIMEOUT after 0.01s");
        output.ToString().ShouldContain("Timed Out: 1");
        output.ToString().ShouldContain("Packing Results: 0 better, 0 worse, 0 same");
    }
}
