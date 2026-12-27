using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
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

    private static IEnumerable<string> Targets(string text) => Target()
        .Matches(text)
        .Select(match => match.Groups["name"].Value);

    [GeneratedRegex("""--target(?:", ")?\s*(?<name>\w+)""", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Target();

    [GeneratedRegex(@"class CiSimCommand\b.*?(?=\n    public sealed class )", RegexOptions.Singleline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CiSimCommand();
}
