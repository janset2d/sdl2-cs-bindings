using Build.Targets.Harvest.Models;
using Build.Tests.Fixtures;
using Cake.Core;

namespace Build.Tests.Unit.Targets.Harvest.Models;

public sealed class ForwardingLibraryActionTests
{
    [Test]
    public async Task Create_Should_Reject_An_Unknown_MacOS_Target_Before_Invoking_The_Compiler()
    {
        var world = FakeCakeWorld.CreateOsx();
        world.Environment.ChangeOperatingSystemFamily(PlatformFamily.OSX);
        var action = new ForwardingLibraryAction("real.dylib", "alias.dylib", "osx-unknown");

        await Assert.That(() => action.Create(world.CakeContext)).Throws<PlatformNotSupportedException>().WithMessageContaining("osx-unknown", StringComparison.Ordinal);
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }
}
