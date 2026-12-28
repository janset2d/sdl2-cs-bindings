using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Tests.Unit.Targets.Harvest.Services;

public sealed class MacOtoolScannerTests
{
    [Test]
    public async Task ScanAsync_Should_Resolve_Rpath_And_LoaderPath_Dependencies()
    {
        var binary = new FilePath("/app/bin/libSDL2_image.dylib");
        var resolvedRpathDependency = new FilePath("/app/bin/libSDL2.dylib");
        var resolvedLoaderPathDependency = new FilePath("/app/bin/plugins/libcodec.dylib");

        var world = FakeCakeWorld.CreateOsx()
            .WithBinaryFile(binary, [])
            .WithBinaryFile(resolvedRpathDependency, [])
            .WithBinaryFile(resolvedLoaderPathDependency, [])
            .WithToolPath(new FilePath("/usr/bin/otool"))
            .WithProcessResult("otool", exitCode: 0, stdOut: string.Join('\n',
                "/app/bin/libSDL2_image.dylib:",
                "    @rpath/libSDL2.dylib (compatibility version 1.0.0, current version 1.0.0)",
                "    @loader_path/plugins/libcodec.dylib (compatibility version 1.0.0, current version 1.0.0)",
                "    /System/Library/Frameworks/CoreFoundation.framework/Versions/A/CoreFoundation (compatibility version 150.0.0, current version 1856.105.0)"));

        var scanner = new MacOtoolScanner(world.CakeContext);

        var result = await scanner.ScanAsync(binary);

        await Assert.That(result).Contains(resolvedRpathDependency);
        await Assert.That(result).Contains(resolvedLoaderPathDependency);
        await Assert.That(result.Count).IsEqualTo(2);
    }

    [Test]
    [Arguments("@rpath/libmissing.dylib")]
    [Arguments("/opt/homebrew/lib/libmissing.dylib")]
    public async Task ScanAsync_Should_Name_The_Library_And_The_Dependency_When_No_File_Exists(string path)
    {
        var world = FakeCakeWorld.CreateOsx()
            .WithToolPath(new FilePath("/usr/bin/otool"))
            .WithProcessResult("otool", exitCode: 0, stdOut: $"/app/bin/libSDL2_image.dylib:\n    {path} (compatibility version 1.0.0, current version 1.0.0)");

        var scanner = new MacOtoolScanner(world.CakeContext);

        var exception = await Assert.ThrowsAsync<CakeException>(() => scanner.ScanAsync(new FilePath("/app/bin/libSDL2_image.dylib")));
        await Assert.That(exception!.Message).IsEqualTo($"'libSDL2_image.dylib' depends on 'libmissing.dylib', which does not exist (otool: {path}).");
    }

    [Test]
    public async Task ScanAsync_Should_Throw_When_Otool_Lists_No_Dependency()
    {
        var binary = new FilePath("/app/bin/libSDL2_image.dylib");
        var world = FakeCakeWorld.CreateOsx()
            .WithToolPath(new FilePath("/usr/bin/otool"))
            .WithProcessResult("otool", exitCode: 0, stdOut: "/app/bin/libSDL2_image.dylib:");

        var scanner = new MacOtoolScanner(world.CakeContext);

        var exception = await Assert.ThrowsAsync<CakeException>(() => scanner.ScanAsync(binary));
        await Assert.That(exception!.Message).IsEqualTo("otool did not list the dependencies of 'libSDL2_image.dylib'.");
    }

    [Test]
    public async Task ScanAsync_Should_Throw_When_Otool_Command_Throws()
    {
        var binary = new FilePath("/app/bin/libSDL2_image.dylib");

        var world = FakeCakeWorld.CreateOsx()
            .WithBinaryFile(binary, [])
            .WithToolPath(new FilePath("/usr/bin/otool"))
            .WithProcessException("otool", new CakeException("otool failed"));

        var scanner = new MacOtoolScanner(world.CakeContext);

        await Assert.That(() => scanner.ScanAsync(binary)).Throws<CakeException>().WithMessage("otool failed", StringComparison.Ordinal);
    }
}
