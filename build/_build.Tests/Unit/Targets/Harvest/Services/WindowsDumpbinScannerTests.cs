using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Tests.Unit.Targets.Harvest.Services;

public sealed class WindowsDumpbinScannerTests
{
    [Test]
    public async Task ScanAsync_Should_Return_The_Dependencies_That_Are_Not_Of_The_System()
    {
        var binary = new FilePath("C:/app/bin/SDL2_image.dll");
        var existingDependency = new FilePath("C:/app/bin/SDL2.dll");

        var world = FakeCakeWorld.CreateWindows()
            .WithBinaryFile(binary, [])
            .WithBinaryFile(existingDependency, [])
            .WithToolPath(new FilePath("C:/tools/dumpbin.exe"))
            .WithProcessResult("dumpbin.exe", exitCode: 0, stdOut: string.Join('\n',
                "Dump of file SDL2_image.dll",
                "Image has the following dependencies:",
                "    SDL2.dll",
                "    KERNEL32.dll",
                "Summary"));

        var scanner = new WindowsDumpbinScanner(world.CakeContext, RuntimeProfileFixture.CreateWindows());

        var result = await scanner.ScanAsync(binary);

        await Assert.That(result).Contains(existingDependency);
        await Assert.That(result.Count).IsEqualTo(1);
    }

    [Test]
    [Arguments("", "dumpbin did not list the dependencies of 'SDL2_image.dll'.")]
    [Arguments("Image has the following dependencies:\nSummary", "dumpbin did not list the dependencies of 'SDL2_image.dll'.")]
    [Arguments("Image has the following dependencies:\n    SDL2.dll\n    zlib1.dll\nSummary",
        "'SDL2_image.dll' depends on 'zlib1.dll', which is no system library and does not exist at 'C:/app/bin/zlib1.dll'.")]
    public async Task ScanAsync_Should_Throw_When_A_Dependency_Cannot_Be_Read_Or_Found(string output, string message)
    {
        var binary = new FilePath("C:/app/bin/SDL2_image.dll");

        var world = FakeCakeWorld.CreateWindows()
            .WithBinaryFile(binary, [])
            .WithBinaryFile(new FilePath("C:/app/bin/SDL2.dll"), [])
            .WithToolPath(new FilePath("C:/tools/dumpbin.exe"))
            .WithProcessResult("dumpbin.exe", exitCode: 0, stdOut: output);

        var scanner = new WindowsDumpbinScanner(world.CakeContext, RuntimeProfileFixture.CreateWindows());

        await Assert.That(() => scanner.ScanAsync(binary)).Throws<CakeException>().WithMessage(message, StringComparison.Ordinal);
    }
}
