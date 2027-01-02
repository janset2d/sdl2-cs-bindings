using Build.Tests.Fixtures;
using Build.Tools.Dumpbin;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.Dumpbin;

public sealed class DumpbinExportsToolTests
{
    [Test]
    public async Task ReadPeExports_Should_Take_The_Exported_Name()
    {
        var world = FakeCakeWorld.CreateWindows()
            .WithToolPath("C:/tools/dumpbin.exe")
            .WithProcessResult("dumpbin.exe", "/nologo /exports \"a.dll\"", 0, FixtureLoader.Load("NativeTools/dumpbin-exports.txt"));

        await Assert.That(world.CakeContext.ReadPeExports("a.dll")).IsEquivalentTo(["SDLNet_AddSocket", "SDLNet_AllocPacket"], CollectionOrdering.Matching);
    }
}
