using System.Formats.Tar;
using System.IO.Compression;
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
            .WithBinaryFile("artifacts/harvest_output/SDL2/runtimes/linux-x64/native/native.tar.gz", await ArchiveWithAsync("libSDL2.so", $"\u007fELF\0{names}\0"));

        var result = await new TargetTestHost<VerifyGlibcFloorTask>(world).RunAsync();

        await Assert.That(result.Success).IsEqualTo(accepted);
        await Assert.That(result.Exception?.Message ?? "").Contains(accepted ? "" : "libSDL2.so needs 2.29");
    }

    [Test]
    public async Task RunAsync_Should_Refuse_A_Run_That_Finds_No_Archive()
    {
        var result = await new TargetTestHost<VerifyGlibcFloorTask>(FakeCakeWorld.CreateLinux()).RunAsync();

        await Assert.That(result.Exception!.Message).Contains("has no archive");
    }

    private static async Task<byte[]> ArchiveWithAsync(string name, string content)
    {
        await using var stream = new MemoryStream();

        await using (var packed = new GZipStream(stream, CompressionMode.Compress, leaveOpen: true))
        await using (var writer = new TarWriter(packed))
        {
            await writer.WriteEntryAsync(new PaxTarEntry(TarEntryType.RegularFile, name) { DataStream = new MemoryStream(Encoding.Latin1.GetBytes(content)) });
        }

        return stream.ToArray();
    }
}
