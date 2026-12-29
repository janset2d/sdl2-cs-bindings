using Build.Tests.Fixtures;
using Build.Tools.Otool;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.Otool;

public sealed class OtoolAliasesTests
{
    [Test]
    public async Task ReadMachOLibrary_Should_Distinguish_The_Install_Name_Links_And_Reexports()
    {
        var output = FixtureLoader.Load("NativeTools/otool.txt");
        var world = FakeCakeWorld.CreateOsx()
            .WithToolPath("otool", "/usr/bin/otool")
            .WithProcessResult("otool", "-l \"libforward.dylib\"", 0, output);

        var library = world.CakeContext.ReadMachOLibrary("libforward.dylib");

        await Assert.That(library.InstallName).IsEqualTo("@rpath/libforward.dylib");
        await Assert.That(library.LinkedLibraries).IsEquivalentTo(["@rpath/libreal.1.dylib", "/usr/lib/libSystem.B.dylib"], CollectionOrdering.Matching);
        await Assert.That(library.ReexportedLibraries).IsEquivalentTo(["@rpath/libreal.1.dylib"], CollectionOrdering.Matching);
        await Assert.That(library.RPaths).IsEquivalentTo(["@loader_path"], CollectionOrdering.Matching);
        await Assert.That(library.MinimumVersion).IsEqualTo(new Version(11, 0));
    }

    [Test]
    public async Task ReadMachOLibrary_Should_Name_The_File_When_The_Load_Commands_Are_Unreadable()
    {
        var world = FakeCakeWorld.CreateOsx().WithToolPath("/usr/bin/otool").WithProcessResult("otool", 0, "invalid");
        var error = Assert.Throws<InvalidDataException>(() => world.CakeContext.ReadMachOLibrary("broken.dylib"));
        await Assert.That(error.Message).Contains("broken.dylib");

        var slice = FixtureLoader.Load("NativeTools/otool.txt");
        world.WithProcessResult("otool", 0, slice + slice);
        var universal = Assert.Throws<InvalidDataException>(() => world.CakeContext.ReadMachOLibrary("universal.dylib"));
        await Assert.That(universal.Message).Contains("universal.dylib holds more than one architecture");

        world.WithProcessResult("otool", 1, "");
        var failure = Assert.Throws<CakeException>(() => world.CakeContext.ReadMachOLibrary("missing.dylib"));
        await Assert.That(failure.Message).Contains("missing.dylib");
    }
}
