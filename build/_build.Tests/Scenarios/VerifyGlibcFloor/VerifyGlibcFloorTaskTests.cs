using System.Text;
using Build.Targets.VerifyGlibcFloor;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.VerifyGlibcFloor;

public sealed class VerifyGlibcFloorTaskTests
{
    [Test]
    [Arguments("GLIBC_2.2.5 GLIBC_2.27", true)]
    [Arguments("GLIBC_2.2.5 GLIBC_2.29", false)]
    public async Task RunAsync_Should_Judge_The_Newest_Version_That_A_Library_Names(string names, bool accepted)
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithBinaryFile("artifacts/harvest_output/SDL2/runtimes/linux-x64/native/libSDL2.so", Encoding.Latin1.GetBytes($"\u007fELF\0{names}\0"));

        var result = await new TargetTestHost<VerifyGlibcFloorTask>(world).RunAsync();

        await Assert.That(result.Success).IsEqualTo(accepted);
        await Assert.That(result.Exception?.Message ?? "").Contains(accepted ? "" : "libSDL2.so needs 2.29");
    }

    [Test]
    public async Task RunAsync_Should_Refuse_A_Run_That_Finds_No_Library()
    {
        var result = await new TargetTestHost<VerifyGlibcFloorTask>(FakeCakeWorld.CreateLinux()).RunAsync();

        await Assert.That(result.Exception!.Message).Contains("has no library");
    }
}
