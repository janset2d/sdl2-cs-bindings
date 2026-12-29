using Build.Targets.VerifyClones;
using Build.Tests.Fixtures;
using Cake.Core.IO;
using Cake.Frosting;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.VerifyClones;

public sealed class VerifyClonesTaskTests
{
    [Test]
    public async Task RunAsync_Should_Prove_The_Patterns_And_Then_Compare_Every_Scope()
    {
        var world = CloneGateWorld.Create();

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception).IsNull();
        await Assert.That(Commands(world)).IsEquivalentTo(
        [
            "\"build/jscpd/check-patterns.mjs\"",
            "\"build/jscpd/node_modules/jscpd/run-jscpd.js\" --config \"build/jscpd/product.json\" --reporters json --output \"artifacts/clones/product\" " +
            "--baseline \"artifacts/clones/product/baseline.json\" --update-baseline",
            "\"build/jscpd/node_modules/jscpd/run-jscpd.js\" --config \"build/jscpd/tests.json\" --reporters json --output \"artifacts/clones/tests\" " +
            "--baseline \"artifacts/clones/tests/baseline.json\" --update-baseline",
            "\"build/jscpd/node_modules/jscpd/run-jscpd.js\" --config \"build/jscpd/generated.json\" --reporters json --output \"artifacts/clones/generated\"",
        ], CollectionOrdering.Matching);
        await Assert.That(Messages(world)).Contains("generated: 4 clones, 1.25% of the lines, reported only");
    }

    [Test]
    public async Task RunAsync_Should_Fail_On_A_New_Clone_And_Name_Both_Places()
    {
        var world = CloneGateWorld.Create(newClone: true);

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception?.Message).IsEqualTo("The clone gate failed for: tests.");
        await Assert.That(Messages(world)).Contains("212 tokens: Nested/A.cs:3-33 <-> Nested/B.cs:5-35");
    }

    [Test]
    [Arguments("0000000000000000", "1")]
    [Arguments(CloneGateWorld.Known, "2")]
    public async Task RunAsync_Should_Fail_On_A_Baseline_Entry_Whose_Clone_Is_Gone(string fingerprint, string count)
    {
        var world = CloneGateWorld.Create(baselineEntry: fingerprint, baselineCount: count);
        var original = world.ReadAllText("build/jscpd/tests.baseline.json");

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception?.Message).IsEqualTo("The clone gate failed for: tests.");
        await Assert.That(Messages(world)).Contains($"the clone of baseline entry {fingerprint} is gone");
        await Assert.That(world.ReadAllText("build/jscpd/tests.baseline.json")).IsEqualTo(original);
    }

    [Test]
    public async Task RunAsync_Should_Not_Take_The_Report_Of_An_Earlier_Run_For_A_Clean_Scope()
    {
        var world = CloneGateWorld.Create(writesReport: false);
        CloneGateWorld.WriteReports(world, newClone: false);
        world.WithTextFile("artifacts/clones/product/baseline.json", "earlier run");

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception?.Message).IsEqualTo("jscpd wrote no report for 'product' (exit code 0).");
        await Assert.That(world.ReadAllText("artifacts/clones/product/baseline.json")).IsEqualTo(world.ReadAllText("build/jscpd/product.baseline.json"));
    }

    [Test]
    [Arguments("/repo/artifacts")]
    [Arguments("/repo/artifacts/clones")]
    [Arguments("/repo/artifacts/clones/product")]
    public async Task RunAsync_Should_Refuse_A_Linked_Directory_Before_Changing_Any_Output(string directory)
    {
        const string report = "artifacts/clones/product/jscpd-report.json";
        const string copy = "artifacts/clones/product/baseline.json";
        var world = CloneGateWorld.Create(writesReport: false).WithTextFile(report, "keep report").WithTextFile(copy, "keep baseline");
        // Cake's fake creates a fresh file view for a directory each time. Keep the link flag visible on this path.
        var linked = world.FileSystem.GetFile(directory);
        linked.Attributes = FileAttributes.Directory | FileAttributes.ReparsePoint;
        var files = Substitute.For<IFileSystem>();
        files.GetDirectory(Arg.Any<DirectoryPath>()).Returns(call => world.FileSystem.GetDirectory(call.Arg<DirectoryPath>()));
        files.GetFile(Arg.Any<FilePath>()).Returns(call => linked.Path.Equals(call.Arg<FilePath>()) ? linked : world.FileSystem.GetFile(call.Arg<FilePath>()));
        world.CakeContext.FileSystem.Returns(files);

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception?.Message).IsEqualTo($"Refusing to write clone reports through linked directory '{directory}'.");
        await Assert.That(world.ReadAllText(report)).IsEqualTo("keep report");
        await Assert.That(world.ReadAllText(copy)).IsEqualTo("keep baseline");
        await Assert.That(Commands(world)).IsEquivalentTo(["\"build/jscpd/check-patterns.mjs\""], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(true, "File not found at: /repo/build/jscpd/product.baseline.json")]
    [Arguments(false, "Expected a version 2 clone baseline at /repo/build/jscpd/product.baseline.json.")]
    public async Task RunAsync_Should_Require_A_Committed_Token_Baseline_Before_Scanning(bool missing, string expected)
    {
        const string path = "build/jscpd/product.baseline.json";
        var world = CloneGateWorld.Create();

        if (missing)
        {
            world.FileSystem.GetFile(world.RepoRoot.CombineWithFilePath(path)).Delete();
        }
        else
        {
            world.WithTextFile(path, world.ReadAllText(path).Replace("\"version\": 2", "\"version\": 1", StringComparison.Ordinal));
        }

        var result = await RunAsync<VerifyClonesTask>(world);

        await Assert.That(result.Exception?.Message).IsEqualTo(expected);
        await Assert.That(Commands(world)).IsEquivalentTo(["\"build/jscpd/check-patterns.mjs\""], CollectionOrdering.Matching);
    }

    [Test]
    public async Task RunAsync_Should_Stop_When_The_Pattern_Check_Fails()
    {
        var result = await RunAsync<VerifyClonesTask>(CloneGateWorld.Create(exitCode: 1));

        await Assert.That(result.Exception?.Message).IsEqualTo("An ignore pattern of the clone detector hides nothing, or too much. The output above names it.");
    }

    [Test]
    public async Task RunAsync_Should_Give_The_Install_Command_When_The_Detector_Is_Missing()
    {
        var result = await RunAsync<VerifyClonesTask>(FakeCakeWorld.CreateLinux());

        await Assert.That(result.Exception?.Message).IsEqualTo("The clone detector is not installed. Run once: npm ci --prefix build/jscpd");
    }

    [Test]
    public async Task Update_Should_Rewrite_The_Gated_Scopes_Only()
    {
        var world = CloneGateWorld.Create(baselineEntry: "0000000000000000");

        var result = await RunAsync<UpdateCloneBaselinesTask>(world);

        await Assert.That(result.Exception).IsNull();
        await Assert.That(Commands(world)).IsEquivalentTo(
        [
            "\"build/jscpd/check-patterns.mjs\"",
            "\"build/jscpd/node_modules/jscpd/run-jscpd.js\" --config \"build/jscpd/product.json\" --reporters json --output \"artifacts/clones/product\" --update-baseline",
            "\"build/jscpd/node_modules/jscpd/run-jscpd.js\" --config \"build/jscpd/tests.json\" --reporters json --output \"artifacts/clones/tests\" --update-baseline",
        ], CollectionOrdering.Matching);
    }

    private static Task<TargetRunResult> RunAsync<TTask>(FakeCakeWorld world) where TTask : class, IFrostingTask =>
        new TargetTestHost<TTask>(world).WithServices(services => services.AddVerifyClones()).RunAsync();

    private static IEnumerable<string> Commands(FakeCakeWorld world) =>
        world.ProcessInvocations.Select(call => call.Arguments.Replace(world.RepoRoot.FullPath + "/", string.Empty, StringComparison.Ordinal));

    private static string Messages(FakeCakeWorld world) => string.Join('\n', world.Log.Entries.Select(entry => entry.Message));
}
