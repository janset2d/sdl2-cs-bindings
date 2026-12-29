using Build.Targets.DumpbinDependents;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.DumpbinDependents;

public sealed class DumpbinDependentsTaskScenarios
{
    [Test]
    public async Task RunAsync_Should_Invoke_Dumpbin_When_Dll_Is_Provided()
    {
        var world = FakeCakeWorld.CreateWindows().WithDumpbinLibrary();

        var host = new TargetTestHost<DumpbinDependentsTask>(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(world.ProcessInvocations.Count).IsGreaterThanOrEqualTo(1);
        var dumpbinInv = world.ProcessInvocations[0];
        await Assert.That(dumpbinInv.Command.FullPath).Contains("dumpbin");
    }

    [Test]
    public async Task RunAsync_Should_Cancel_Before_Launching_Dumpbin()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var world = FakeCakeWorld.CreateWindows().WithDumpbinLibrary().WithCancellationToken(cancellation.Token);

        var result = await new TargetTestHost<DumpbinDependentsTask>(world).RunAsync();

        await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token);
    }

    [Test]
    [Arguments(null)]
    [Arguments("artifacts/missing.dll")]
    public async Task RunAsync_Should_Fail_When_Input_Is_Missing(string? path)
    {
        var world = FakeCakeWorld.CreateWindows().WithDlls(path is null ? [] : [path]);

        var result = await new TargetTestHost<DumpbinDependentsTask>(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains(path ?? "--dll");
    }
}
