using Build.Tests.Fixtures;
using Build.Tools.Readelf;
using Cake.Core;
using Cake.Core.IO;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.Readelf;

public sealed class ReadelfToolTests
{
    [Test]
    public async Task Read_Should_Report_Direct_Names_Runpath_And_Stack_Permissions()
    {
        var output = FixtureLoader.Load("NativeTools/readelf.txt");
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("readelf", "/usr/bin/readelf")
            .WithProcessResult("readelf", "-d -lW \"libforward.so\"", 0, output);

        var library = world.CakeContext.ReadElfLibrary("libforward.so");

        await Assert.That(library.Soname).IsEqualTo("libforward.so");
        await Assert.That(library.Needed).IsEquivalentTo(["libreal.so.1"], CollectionOrdering.Matching);
        await Assert.That(library.RunPath).IsEqualTo("$ORIGIN");
        await Assert.That(library.GnuStackFlags).IsEqualTo("RW");
        world.CakeContext.ProcessRunner.Received().Start(Arg.Any<FilePath>(), Arg.Is<ProcessSettings>(s => s.EnvironmentVariables["LC_ALL"] == "C"));
    }

    [Test]
    public async Task Read_Should_Distinguish_An_Absent_Stack_From_Unreadable_Output()
    {
        var lines = FixtureLoader.Load("NativeTools/readelf.txt").Split('\n');
        var missing = lines.Where(line => !line.Contains("GNU_STACK", StringComparison.Ordinal));
        var world = FakeCakeWorld.CreateLinux().WithToolPath("/usr/bin/readelf").WithProcessResult("readelf", 0, string.Join('\n', missing));
        await Assert.That(world.CakeContext.ReadElfLibrary("no-stack.so").GnuStackFlags).IsNull();

        world.WithProcessResult("readelf", 0, "invalid");
        var error = Assert.Throws<InvalidDataException>(() => world.CakeContext.ReadElfLibrary("broken.so"));
        await Assert.That(error.Message).Contains("broken.so");

        world.WithProcessResult("readelf", 1, "");
        var failure = Assert.Throws<CakeException>(() => world.CakeContext.ReadElfLibrary("missing.so"));
        await Assert.That(failure.Message).Contains("missing.so");
    }

    [Test]
    public async Task ReadElfExports_Should_Take_Assembler_Names_And_Leave_Imports_And_Sections()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("readelf", "/usr/bin/readelf")
            .WithProcessResult("readelf", "-W --dyn-syms \"a.so\"", 0, FixtureLoader.Load("NativeTools/readelf-exports.txt"));

        await Assert.That(world.CakeContext.ReadElfExports("a.so")).IsEquivalentTo(["Mix_Init", "unpack_decorr_mono_pass_cont_x64", "_ZN1AIiE1vE"], CollectionOrdering.Matching);
    }
}
