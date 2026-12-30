using Build.Data;
using Build.Targets.Package;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.RunPublishedConsumer;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.RunPublishedConsumer;

public sealed class RunPublishedConsumerTaskTests
{
    private const string Programs = "/repo dir/artifacts/cross-publish/publish";
    private const string Portable = $"{Programs}/portable/PackageConsumer.Smoke.dll";
    private const string Specific = $"{Programs}/linux-arm64/PackageConsumer.Smoke.dll";

    private static FakeCakeWorld WithPortableProgram() => FakeCakeWorld.CreateLinux("/repo dir")
        .WithRid("linux-arm64")
        .WithBinaryFile(Portable, [])
        .WithProcessResult("dotnet", 0, "");

    [Test]
    public async Task Run_Should_Start_Only_The_Published_Programs_In_Both_Orders()
    {
        var world = WithPortableProgram().WithBinaryFile(Specific, []);
        var result = await RunAsync(world);

        await Assert.That(result.Exception).IsNull();
        string[] expected = [ArgumentsFor(Portable, "core"), ArgumentsFor(Portable, "satellite"), ArgumentsFor(Specific, "core"), ArgumentsFor(Specific, "satellite")];
        await Assert.That(world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Run_Should_Name_The_Missing_Program()
    {
        var result = await RunAsync(WithPortableProgram());

        await Assert.That(result.Exception?.Message).Contains($"Missing published program {Specific}");
    }

    [Test]
    public async Task Run_Should_Name_The_Failed_Program_And_Import_Order()
    {
        var world = WithPortableProgram().WithProcessResult("dotnet", ArgumentsFor(Portable, "satellite"), 17, "");
        var result = await RunAsync(world);

        await Assert.That(result.Exception?.Message).Contains($"{Portable} (satellite first)").And.Contains("exit code 17");
    }

    [Test]
    public async Task Run_Should_Cancel_Before_Looking_For_The_Program()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var world = FakeCakeWorld.CreateLinux().WithCancellationToken(cancellation.Token);
        var result = await RunAsync(world);

        await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token);
    }

    private static string ArgumentsFor(string program, string order) =>
        $"\"{program}\" --zero-tests-policy strict --test-parameter \"feed=/repo dir/artifacts/packages\" " +
        $"--test-parameter \"first={order}\" --test-parameter \"expected-architecture=arm64\"";

    private static Task<TargetRunResult> RunAsync(FakeCakeWorld world) =>
        new TargetTestHost<RunPublishedConsumerTask>(world)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
}
