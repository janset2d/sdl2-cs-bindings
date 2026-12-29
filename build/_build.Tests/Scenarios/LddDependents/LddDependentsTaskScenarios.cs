using Build.Targets.LddDependents;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.LddDependents;

public sealed class LddDependentsTaskScenarios
{
    [Test]
    public async Task RunAsync_Should_Invoke_Ldd_When_Dll_Is_Provided()
    {
        var world = FakeCakeWorld.CreateLinux().WithLddLibrary();

        var host = new TargetTestHost<LddDependentsTask>(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(world.ProcessInvocations.Count).IsGreaterThanOrEqualTo(1);
        var lddInv = world.ProcessInvocations[0];
        await Assert.That(lddInv.Command.FullPath).Contains("ldd");
    }

    [Test]
    public async Task RunAsync_Should_Cancel_Before_Launching_Ldd()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var world = FakeCakeWorld.CreateLinux().WithLddLibrary().WithCancellationToken(cancellation.Token);

        var result = await new TargetTestHost<LddDependentsTask>(world).RunAsync();

        await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token);
    }

    [Test]
    [Arguments(null)]
    [Arguments("artifacts/missing.so")]
    public async Task RunAsync_Should_Fail_When_Input_Is_Missing(string? path)
    {
        var world = FakeCakeWorld.CreateLinux().WithDlls(path is null ? [] : [path]);

        var result = await new TargetTestHost<LddDependentsTask>(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains(path ?? "--dll");
    }
}
