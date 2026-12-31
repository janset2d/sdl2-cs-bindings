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
    private static readonly string[] Runs =
        [ArgumentsFor(Portable, "core"), ArgumentsFor(Portable, "satellite"), ArgumentsFor(Specific, "core"), ArgumentsFor(Specific, "satellite")];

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
        await Assert.That(world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(Runs, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(4)]
    public async Task Run_Should_Stop_When_A_Published_Consumer_Is_Cancelled(int calls)
    {
        using var cancellation = new CancellationTokenSource();
        var world = calls == 0 ? FakeCakeWorld.CreateLinux() : WithPortableProgram().WithBinaryFile(Specific, []);
        var expected = Runs[..calls];
        var completion = calls == 0 ? cancellation.CancelAsync() : Task.CompletedTask;
        world.WithCancellationToken(cancellation.Token).WithProcessSideEffect("dotnet", current =>
        {
            if (!cancellation.IsCancellationRequested && current.ProcessInvocations[^1].Arguments == expected[^1])
            {
                completion = cancellation.CancelAsync();
            }
        });

        var result = await RunAsync(world);
        await completion;
        await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token, calls);
        await Assert.That(world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0, "Missing published program " + Specific)]
    [Arguments(17, Portable + " (satellite first) failed with exit code 17")]
    public async Task Run_Should_Name_The_Missing_Or_Failed_Program(int exitCode, string message)
    {
        var world = WithPortableProgram().WithProcessResult("dotnet", ArgumentsFor(Portable, "satellite"), exitCode, "");
        var result = await RunAsync(world);

        await Assert.That(result.Exception?.Message).Contains(message);
    }

    private static string ArgumentsFor(string program, string order) =>
        $"\"{program}\" --zero-tests-policy strict --test-parameter \"feed=/repo dir/artifacts/packages\" " +
        $"--test-parameter \"first={order}\" --test-parameter \"expected-architecture=arm64\"";

    private static Task<TargetRunResult> RunAsync(FakeCakeWorld world) =>
        new TargetTestHost<RunPublishedConsumerTask>(world)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
}
