using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.QualityGates;

[GitWorkTreeOnly]
public sealed partial class PipelineStepsGateTests
{
    /// <summary>In a repeated run the actor stays the person who started the first one, and only the other name is the bot.</summary>
    private const string Bot = "(endsWith(github.actor, '[bot]') || endsWith(github.triggering_actor, '[bot]'))";

    /// <summary>These steps choose the release, publish it or pass a program between machines.</summary>
    private static readonly string[] ReleaseOnly =
        ["GenerateMatrix", "PublishPublic", "PublishStaging", "ResolveVersionsFromExplicit", "PublishCrossPlatformConsumer", "RunPublishedConsumer"];

    [Test]
    public async Task ReleaseSteps_Should_Run_Locally_Too()
    {
        var release = Targets(RepositoryFiles.ReadText(".github/workflows/release.yml")!);
        var ciSim = CiSimCommand().Match(RepositoryFiles.ReadText("tools.cs")!).Value;
        var local = Targets(ciSim).Concat(Targets(RepositoryFiles.ReadText("docker/harvest-linux.sh")!));

        // Docker runs on the host, outside the builder that runs ci-sim.
        const string dockerTarget = "LinuxRuntimeSmoke";
        // Its servers need packages that neither the builder image nor every developer's Linux has.
        const string desktopTarget = "LinuxDesktopSmoke";
        var missing = release.Except([.. local, .. ReleaseOnly, dockerTarget, desktopTarget], StringComparer.Ordinal);

        var guide = RepositoryFiles.Tracked.Single(path => Path.GetFileName(path) == "developing.md");
        await Assert.That(RepositoryFiles.ReadText(guide)).Contains($"--target {dockerTarget} --rid linux-x64 --versions-file");
        await Assert.That(missing)
            .IsEmpty()
            .Because("a step of release.yml belongs into ci-sim (tools.cs) as well, or into docker/harvest-linux.sh when only the builder image can pass it");
    }

    /// <summary>A job that only builds or formats a test project does not count. A step that is switched off is not noticed.</summary>
    [Test]
    public async Task TestProjects_Should_Run_In_A_Workflow()
    {
        var testCommands = string.Join('\n', WorkflowFiles.Paths.Select(Commands).SelectMany(text => TestCommand().Matches(text)).Select(match => match.Value));
        var ranByRelease = ProjectsOfTargets(Targets(Commands(".github/workflows/release.yml")).ToHashSet(StringComparer.Ordinal));

        var idle = RepositoryFiles.Tracked
            .Where(path => path.EndsWith(".csproj", StringComparison.Ordinal)
                && TestProject().IsMatch(RepositoryFiles.ReadText(path) ?? string.Empty)
                && !testCommands.Contains(path, StringComparison.Ordinal)
                && !ranByRelease.Contains(Path.GetFileName(path)));

        await Assert.That(idle)
            .IsEmpty()
            .Because("nobody sees a test fail that no workflow runs: give it to a job with 'dotnet test', or to a target of the release run");
    }

    [Test]
    [Arguments("publish-public")]
    [Arguments("publish-staging")]
    public async Task PublishedPackages_Should_Be_The_Tested_Ones_And_Need_The_Checkbox(string feed)
    {
        var release = Commands(".github/workflows/release.yml").ReplaceLineEndings("\n");
        var publish = Job(release, feed);
        var matrix = Job(release, "generate-matrix");
        var producer = Job(release, "publish-on-windows");
        var destination = Job(release, "run-from-windows");
        var layouts = Job(release, "binding-layouts");
        const string testedPackages = "artifact-ids: ${{ needs.pack.outputs.packages-id }}";
        const string run = "run: dotnet ./cake-host/Build.dll --target ";

        await Assert.That(Job(release, "pack")).Contains("\n    env:\n      JANSET_RELEASE_COMMIT: ${{ github.sha }}\n");
        await Assert.That(Job(release, "consumer-smoke")).Contains(testedPackages);
        await Assert.That(Steps(matrix)).Contains("name: Emit matrix JSON\n        id: matrix\n        " + run + "GenerateMatrix --rid win-x64");
        await Assert.That(matrix).Contains("destinations: ${{ steps.matrix.outputs.destinations }}").And.Contains("producer: ${{ steps.matrix.outputs.producer }}");
        await Assert.That(producer).Contains("    runs-on: ${{ needs.generate-matrix.outputs.producer }}");
        await Assert.That(destination).Contains("      matrix: ${{ fromJson(needs.generate-matrix.outputs.destinations) }}\n    runs-on: ${{ matrix.runner }}");
        await Assert.That(producer).Contains(testedPackages).And.Contains("consumer-id: ${{ steps.consumer.outputs.artifact-id }}");
        await Assert.That(destination).Contains(testedPackages).And.Contains("artifact-ids: ${{ needs.publish-on-windows.outputs.consumer-id }}");
        await Assert.That(Steps(producer)).Contains(run + "PublishCrossPlatformConsumer --versions-file ${{ env.VERSIONS_FILE }}");
        await Assert.That(Steps(destination)).Contains(run + "RunPublishedConsumer --rid ${{ matrix.rid }}");
        await Assert.That(Steps(destination))
            .Contains("if: ${{ !cancelled() && runner.os == 'Linux' }}\n        " + run + "LinuxRuntimeSmoke --rid ${{ matrix.rid }} --versions-file ${{ env.VERSIONS_FILE }}");
        await Assert.That(layouts).Contains("      matrix: ${{ fromJson(needs.generate-matrix.outputs.matrix) }}\n").And.DoesNotContain("continue-on-error");
        await Assert.That(Steps(layouts)).Contains(run + "ValidateBindingLayouts --rid ${{ matrix.rid }}");
        await Assert.That(publish).Contains(testedPackages).And.Contains("\n    needs: [pack, consumer-smoke, run-from-windows, binding-layouts]\n");
        var person = feed == "publish-public" ? $" && !{Bot}" : string.Empty;
        await Assert.That(publish).Contains($"if: ${{{{ github.event_name == 'workflow_dispatch' && inputs.{feed} == true{person} }}}}\n");
    }

    [Test]
    public async Task Generation_Should_Protect_The_Pull_Request_Consumer_After_Comparison()
    {
        var steps = Steps(Job(Commands(".github/workflows/ci.yml").ReplaceLineEndings("\n"), "generation")).ToArray();
        const string diff = "name: Compare with the committed files\n        run: |\n          git add --intent-to-add src\n          git diff --exit-code --stat -p HEAD -- src";
        const string check = "name: Check affected native packages on current glibc\n" +
            "        if: github.event_name == 'pull_request' && steps.native.outputs.affected != 'false'\n        timeout-minutes: 20\n        run: >\n" +
            "          dotnet run --file tools.cs -- build --target CheckNativePackages --rid linux-x64\n" +
            "          --suffix=local.${{ github.run_id }} --versions-file artifacts/resolve-versions/versions.json";
        await Assert.That(steps.SkipWhile(step => step != diff)).Contains(check);
        await Assert.That(steps.SkipWhile(step => step != check)).Contains("name: Keep the dump of a test host that hung\n        if: failure()\n        " +
            "uses: actions/upload-artifact@v7\n        with:\n          name: hang-generation\n          path: '**/TestResults/*_hang.*'\n          if-no-files-found: ignore");
        await Assert.That(string.Join('\n', steps)).Matches(@"failure\(\)\s+run: mkdir -p (artifacts/linux-runtime-smoke) && sudo chown -R ""\$\(id -u\)"" \1\nname: Keep the");
    }

    [Test]
    public async Task OneRun_Should_Not_Publish_To_Both_Feeds()
    {
        var release = Commands(".github/workflows/release.yml").ReplaceLineEndings("\n");

        await Assert.That(Job(release, "check-inputs")).Contains("if: ${{ inputs.publish-staging && inputs.publish-public }}").And.Contains("exit 1");
        await Assert.That(Job(release, "build-cake-host")).Contains("needs: [check-inputs]");
    }

    [Test]
    public async Task AutomaticRun_Should_Follow_The_Whole_Ci_And_Never_Reach_NuGetOrg()
    {
        var ci = Commands(".github/workflows/ci.yml").ReplaceLineEndings("\n");
        var question = Job(ci, "changed-packages");
        var start = Job(ci, "internal-packages");
        var others = JobStart().Split(ci[ci.IndexOf("\njobs:", StringComparison.Ordinal)..]).Skip(1).Select(text => text.Split(':')[0]).SkipLast(2);
        var inputs = Job(Commands(".github/workflows/release.yml"), "check-inputs");

        await Assert.That(question).Contains("\n    if: github.event_name == 'push' && github.ref == 'refs/heads/master'\n");
        await Assert.That(question).Contains($"\n    needs: [{string.Join(", ", others)}]\n");
        await Assert.That(question).Contains("fetch-depth: 0\n").And.DoesNotContain(": write");
        await Assert.That(start).Contains("if: github.event_name == 'push' && needs.changed-packages.outputs.changed != 'false'\n    needs: [changed-packages]\n");
        await Assert.That(start).Contains("\n    permissions:\n      actions: write\n    steps:\n      - run: gh workflow run release.yml ").And.DoesNotContain("uses:");
        await Assert.That(start).Contains(" --ref master -f mode=manifest-derived -f publish-staging=true -f commit=${{ github.sha }}\n");
        await Assert.That(inputs).Contains($"if: ${{{{ {Bot} && inputs.publish-public }}}}");
        await Assert.That(inputs).Contains($"if: ${{{{ ({Bot} || inputs.commit) && inputs.commit != github.sha }}}}");
        await Assert.That(inputs.ReplaceLineEndings("\n").Split(" && exit 1\n").Length).IsEqualTo(3).Because("both refusals have to end the run");
        var writers = string.Concat(WorkflowFiles.Paths.Select(Commands)).Split("actions: write").Length - 1;
        await Assert.That(writers).IsEqualTo(1).Because("only the job that starts the release run may start a workflow");
    }

    private static string Job(string workflow, string name) => JobStart().Split(workflow).Single(job => job.StartsWith($"{name}:", StringComparison.Ordinal));

    private static IEnumerable<string> Steps(string job) =>
        job.Contains("\n    if:", StringComparison.Ordinal) ? [] : job.Split("\n      - ", StringSplitOptions.TrimEntries).Skip(1);

    /// <summary>The files that the path service names, as far as the code of one of these targets asks for them.</summary>
    private static HashSet<string> ProjectsOfTargets(HashSet<string> targets)
    {
        var code = string.Concat(RepositoryFiles.Tracked
            .Where(path => path.StartsWith("build/_build/Targets/", StringComparison.Ordinal) && targets.Contains(path.Split('/')[3]))
            .Select(RepositoryFiles.ReadText));
        return ProjectPath()
            .Matches(RepositoryFiles.ReadText("build/_build/Host/Paths/PathService.cs")!)
            .Where(path => code.Contains($".{path.Groups["property"].Value}", StringComparison.Ordinal))
            .Select(path => path.Groups["file"].Value)
            .ToHashSet(StringComparer.Ordinal);
    }

    private static string Commands(string workflow) => Comment().Replace(RepositoryFiles.ReadText(workflow)!, string.Empty);

    private static IEnumerable<string> Targets(string text) => Target()
        .Matches(text)
        .Select(match => match.Groups["name"].Value);

    [GeneratedRegex("""--target(?:", ")?\s*(?<name>\w+)""", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Target();

    [GeneratedRegex(@"^  (?=[\w-]+:$)", RegexOptions.Multiline, 1000)]
    private static partial Regex JobStart();

    [GeneratedRegex("dotnet test [^\n]+", RegexOptions.None, 1000)]
    private static partial Regex TestCommand();

    [GeneratedRegex(@"(^|\s)#.*$", RegexOptions.Multiline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Comment();

    [GeneratedRegex(@"<IsTestProject>\s*true\s*<", RegexOptions.IgnoreCase, 1000)]
    private static partial Regex TestProject();

    [GeneratedRegex(@"public FilePath (?<property>\w+) =>[^;]*?(?<file>[\w.]+\.csproj)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex ProjectPath();

    [GeneratedRegex(@"class CiSimCommand\b.*?(?=\n    public sealed class )", RegexOptions.Singleline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CiSimCommand();
}
