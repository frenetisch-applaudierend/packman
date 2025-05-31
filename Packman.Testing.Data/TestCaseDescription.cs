namespace Packman.Testing.Data;

public sealed record TestCaseDescription(
    string Id,
    TestCaseInput Input,
    TestCaseResult ExpectedResults
)
{
    public override string ToString() => Id;
}
