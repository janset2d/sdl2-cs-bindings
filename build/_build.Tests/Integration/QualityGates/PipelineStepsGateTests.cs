using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.QualityGates;

[GitWorkTreeOnly]
public sealed partial class PipelineStepsGateTests
{
    /// <summary>They choose what a release run builds or where its packages go. A local run has no use for them.</summary>
    private static readonly string[] ReleaseOnly = ["GenerateMatrix", "PublishStaging", "ResolveVersionsFromExplicit"];

    [Test]
    public async Task ReleaseSteps_Should_Run_Locally_Too()
    {
        var release = Targets(RepositoryFiles.ReadText(".github/workflows/release.yml")!);
        var ciSim = CiSimCommand().Match(RepositoryFiles.ReadText("tools.cs")!).Value;
        var local = Targets(ciSim).Concat(Targets(RepositoryFiles.ReadText("docker/harvest-linux.sh")!));

        var missing = release.Except([.. local, .. ReleaseOnly], StringComparer.Ordinal);

        await Assert.That(missing)
            .IsEmpty()
            .Because("a step of release.yml belongs into ci-sim (tools.cs) as well, or into docker/harvest-linux.sh when only the builder image can pass it");
    }

    /// <summary>A job that only builds or formats a test project does not count, and a target of Cake finds its projects in the path service.</summary>
    [Test]
    public async Task TestProjects_Should_Run_In_A_Workflow()
    {
        var workflows = string.Concat(WorkflowFiles.Paths.Select(RepositoryFiles.ReadText));
        var testCommands = string.Join('\n', TestCommand().Matches(workflows).Select(match => match.Value));
        var cakePaths = RepositoryFiles.ReadText("build/_build/Host/Paths/PathService.cs")!;

        var idle = RepositoryFiles.Tracked
            .Where(path => path.EndsWith(".csproj", StringComparison.Ordinal)
                && RepositoryFiles.ReadText(path)?.Contains("<IsTestProject>true", StringComparison.Ordinal) == true
                && !testCommands.Contains(path, StringComparison.Ordinal)
                && !cakePaths.Contains(Path.GetFileName(path), StringComparison.Ordinal));

        await Assert.That(idle)
            .IsEmpty()
            .Because("nobody sees a test fail that no workflow runs: give it to a job with 'dotnet test', or to a target of the release run");
    }

    private static IEnumerable<string> Targets(string text) => Target()
        .Matches(text)
        .Select(match => match.Groups["name"].Value);

    [GeneratedRegex("""--target(?:", ")?\s*(?<name>\w+)""", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Target();

    [GeneratedRegex("dotnet test [^\n]+", RegexOptions.None, 1000)]
    private static partial Regex TestCommand();

    [GeneratedRegex(@"class CiSimCommand\b.*?(?=\n    public sealed class )", RegexOptions.Singleline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CiSimCommand();
}
