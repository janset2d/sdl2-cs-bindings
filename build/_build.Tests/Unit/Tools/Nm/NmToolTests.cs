using Build.Tests.Fixtures;
using Build.Tools.Nm;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.Nm;

public sealed class NmToolTests
{
    [Test]
    public async Task ReadMachOExports_Should_Take_The_Underscore_Away_And_Name_A_File_That_Nm_Cannot_Read()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("nm", "/usr/bin/nm")
            .WithProcessResult("nm", "-gU \"a.dylib\"", 0, "00000000000bd214 T _FT_Activate_Size\n00000000000c7f58 D __data\n                 I _one (indirect for _one)");

        await Assert.That(world.CakeContext.ReadMachOExports("a.dylib")).IsEquivalentTo(["FT_Activate_Size", "_data", "one"], CollectionOrdering.Matching);

        world.WithProcessResult("nm", "-gU \"a.dylib\"", 1, "");
        var error = Assert.Throws<CakeException>(() => world.CakeContext.ReadMachOExports("a.dylib"));
        await Assert.That(error.Message).Contains("a.dylib");
    }
}
