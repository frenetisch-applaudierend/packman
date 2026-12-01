using System.Diagnostics;
using Shouldly;

namespace Packman.Util.Cli.Tests;

/// <summary>
/// Runs the built CLI as a separate process, so that the exit code is the one a CI script sees.
/// </summary>
public sealed class ExitCodeShould : IDisposable
{
    private const string ValidEntry = """
        1 1
        1 3 3 75.0 75.0 1
        10 10 10
        1
        1 5 1 5 1 5 1 8
        """;

    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("packman-cli-");

    public void Dispose()
    {
        _directory.Delete(recursive: true);
    }

    [Fact]
    public async Task BeZeroWhenConvertingAValidOrLibraryFile()
    {
        var input = WriteFile("valid.txt", ValidEntry);

        var run = await RunCliAsync("orlibrary", input);

        run.ExitCode.ShouldBe(0, run.Error);
    }

    [Fact]
    public async Task BeNonZeroWhenTheOrLibraryFileIsMissing()
    {
        var run = await RunCliAsync("orlibrary", Path.Combine(_directory.FullName, "missing.txt"));

        run.ExitCode.ShouldBe(1);
    }

    [Fact]
    public async Task BeNonZeroWhenAnOrLibraryEntryIsMalformed()
    {
        var input = WriteFile("malformed.txt", ValidEntry + "\n2 1\nnot a result line\n");

        var run = await RunCliAsync("orlibrary", input);

        run.ExitCode.ShouldBe(1);
        run.Error.ShouldContain("Invalid entry '2 1'");
    }

    [Fact]
    public async Task BeNonZeroWhenAnOrLibraryEntryHasANonNumericField()
    {
        var input = WriteFile("non-numeric.txt", ValidEntry.Replace("10 10 10", "10 ten 10"));

        var run = await RunCliAsync("orlibrary", input);

        run.ExitCode.ShouldBe(1);
        run.Error.ShouldContain("Invalid entry '1 1'");
    }

    [Fact]
    public async Task BeZeroWhenRunningAnExistingReferenceTestCase()
    {
        var input = await ConvertValidEntryAsync();

        var run = await RunCliAsync("reference", input, "--test-case", "1 1 1");

        run.ExitCode.ShouldBe(0, run.Error);
        run.Output.ShouldContain("=== SUMMARY ===");
    }

    [Fact]
    public async Task BeNonZeroWhenTheReferenceFileIsMissing()
    {
        var run = await RunCliAsync("reference", Path.Combine(_directory.FullName, "missing.json"));

        run.ExitCode.ShouldBe(1);
    }

    [Fact]
    public async Task BeNonZeroWithoutRunningAnyCaseWhenAReferenceTestCaseIsMissing()
    {
        var input = await ConvertValidEntryAsync();

        var run = await RunCliAsync(
            "reference",
            input,
            "--test-case",
            "1 1 1",
            "--test-case",
            "no such case"
        );

        run.ExitCode.ShouldBe(1);
        run.Error.ShouldContain("Test case 'no such case' not found");
        run.Output.ShouldNotContain("Items:");
    }

    private async Task<string> ConvertValidEntryAsync()
    {
        var conversion = await RunCliAsync("orlibrary", WriteFile("valid.txt", ValidEntry));
        conversion.ExitCode.ShouldBe(0, conversion.Error);
        return WriteFile("valid.json", conversion.Output);
    }

    private string WriteFile(string name, string content)
    {
        var path = Path.Combine(_directory.FullName, name);
        File.WriteAllText(path, content);
        return path;
    }

    private static async Task<CliRun> RunCliAsync(params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Packman.Util.Cli.dll"));
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)!;
        var cancellationToken = TestContext.Current.CancellationToken;
        var output = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var error = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        return new CliRun(process.ExitCode, await output, await error);
    }

    private sealed record CliRun(int ExitCode, string Output, string Error);
}
