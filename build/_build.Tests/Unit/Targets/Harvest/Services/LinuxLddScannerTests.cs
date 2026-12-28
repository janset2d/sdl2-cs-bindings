using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Tests.Unit.Targets.Harvest.Services;

public sealed class LinuxLddScannerTests
{
    [Test]
    public async Task ScanAsync_Should_Return_The_Files_From_Ldd_Output()
    {
        var binary = new FilePath("/app/bin/libSDL2_image.so");
        var existingDependency = new FilePath("/deps/libSDL2-2.0.so.0");

        var world = FakeCakeWorld.CreateLinux()
            .WithBinaryFile(binary, [])
            .WithBinaryFile(existingDependency, [])
            .WithToolPath(new FilePath("/usr/bin/ldd"))
            .WithProcessResult("ldd", exitCode: 0, stdOut: string.Join('\n',
                "libSDL2-2.0.so.0 => /deps/libSDL2-2.0.so.0 (0x00007f)",
                "linux-vdso.so.1 (0x00007f)"));

        var scanner = new LinuxLddScanner(world.CakeContext);

        var result = await scanner.ScanAsync(binary);

        await Assert.That(result).Contains(existingDependency);
        await Assert.That(result.Count).IsEqualTo(1);
    }

    [Test]
    [Arguments("libmissing.so.1 => /deps/libmissing.so.1 (0x00007f)", "(ldd: libmissing.so.1 => /deps/libmissing.so.1)")]
    [Arguments("libmissing.so.1 => not found", "(ldd: libmissing.so.1 => not found)")]
    public async Task ScanAsync_Should_Name_The_Library_And_The_Dependency_When_No_File_Exists(string line, string shown)
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath(new FilePath("/usr/bin/ldd"))
            .WithProcessResult("ldd", exitCode: 0, stdOut: line);

        var scanner = new LinuxLddScanner(world.CakeContext);

        var exception = await Assert.ThrowsAsync<CakeException>(() => scanner.ScanAsync(new FilePath("/app/bin/libSDL2_image.so")));
        await Assert.That(exception!.Message).IsEqualTo($"'libSDL2_image.so' depends on 'libmissing.so.1', which does not exist {shown}.");
    }

    [Test]
    public async Task ScanAsync_Should_Throw_When_Ldd_Command_Throws()
    {
        var binary = new FilePath("/app/bin/libSDL2_image.so");

        var world = FakeCakeWorld.CreateLinux()
            .WithBinaryFile(binary, [])
            .WithToolPath(new FilePath("/usr/bin/ldd"))
            .WithProcessException("ldd", new CakeException("ldd failed"));

        var scanner = new LinuxLddScanner(world.CakeContext);

        await Assert.That(() => scanner.ScanAsync(binary)).Throws<CakeException>().WithMessage("ldd failed", StringComparison.Ordinal);
    }
}
