using Build.Targets.Harvest.Models;
using Build.Tests.Fixtures;
using Build.Tools.ForwardingLibrary;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.ForwardingLibrary;

public sealed class ForwardingLibraryToolTests
{
    [Test]
    public async Task Create_Should_Use_CC_And_Pass_Literal_Origin_And_Nonexecutable_Stack()
    {
        var world = FakeCakeWorld.CreateLinux().WithToolPath("gcc", "/usr/bin/gcc").WithToolPath("gcc-14", "/opt/bin/gcc-14").WithProcessResult("gcc-14", 0, "");
        world.Environment.SetEnvironmentVariable("CC", "/opt/bin/gcc-14");

        world.CakeContext.CreateForwardingLibrary(new ForwardingLibrarySettings("/lib dir/real.so.1", "alias.so", "/out dir/alias.so"));

        var invocation = world.ProcessInvocations.Single();
        await Assert.That(invocation.Command.FullPath).IsEqualTo("/opt/bin/gcc-14");
        await Assert.That(invocation.Arguments).IsEqualTo("-shared -nostdlib -s -o \"/out dir/alias.so\" -Wl,--no-as-needed \"/lib dir/real.so.1\" " +
            "-Wl,--enable-new-dtags -Wl,-rpath,$ORIGIN -Wl,--allow-shlib-undefined \"-Wl,-soname,alias.so\" -Wl,-z,noexecstack");
    }

    [Test]
    public async Task Create_Should_Prefer_The_Callers_Compiler_And_Ignore_An_Empty_CC()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("gcc", "/usr/bin/gcc")
            .WithToolPath("own-gcc", "/own/own-gcc")
            .WithProcessResult("gcc", 0, "")
            .WithProcessResult("own-gcc", 0, "");
        world.Environment.SetEnvironmentVariable("CC", "");
        world.CakeContext.CreateForwardingLibrary(new ForwardingLibrarySettings("/real.so.1", "alias.so", "/alias.so"));

        world.Environment.SetEnvironmentVariable("CC", "/opt/bin/gcc-14");
        world.CakeContext.CreateForwardingLibrary(new ForwardingLibrarySettings("/real.so.1", "alias.so", "/alias.so") { ToolPath = "/own/own-gcc" });

        await Assert.That(world.ProcessInvocations.Select(call => call.Command.FullPath)).IsEquivalentTo(["/usr/bin/gcc", "/own/own-gcc"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("arm64")]
    [Arguments("x86_64")]
    public async Task Create_Should_Reexport_For_The_Requested_MacOS_Architecture(string architecture)
    {
        var world = FakeCakeWorld.CreateOsx().WithToolPath("clang", "/usr/bin/clang").WithProcessResult("clang", 0, "");
        world.Environment.ChangeOperatingSystemFamily(PlatformFamily.OSX);
        var settings = new ForwardingLibrarySettings("/lib dir/real.dylib", "alias.dylib", "/out/alias.dylib") { MacOSArchitecture = architecture };

        world.CakeContext.CreateForwardingLibrary(settings);

        await Assert.That(world.ProcessInvocations.Single().Arguments).IsEqualTo($"-arch {architecture} -mmacosx-version-min=11.0 -dynamiclib -o \"/out/alias.dylib\" " +
            "-install_name \"@rpath/alias.dylib\" -Wl,-rpath,@loader_path -Xlinker -reexport_library -Xlinker \"/lib dir/real.dylib\"");
    }

    [Test]
    public async Task Create_Should_Reject_An_Unknown_MacOS_Target_Before_Invoking_The_Compiler()
    {
        var world = FakeCakeWorld.CreateOsx();
        world.Environment.ChangeOperatingSystemFamily(PlatformFamily.OSX);
        var action = new ForwardingLibraryAction("real.dylib", "alias.dylib", "osx-unknown");

        await Assert.That(() => action.Create(world.CakeContext)).Throws<PlatformNotSupportedException>().WithMessageContaining("osx-unknown", StringComparison.Ordinal);
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    public async Task Create_Should_Refuse_Windows_And_Missing_MacOS_Architecture()
    {
        var settings = new ForwardingLibrarySettings("real", "alias", "out");
        var world = FakeCakeWorld.CreateWindows();
        var error = Assert.Throws<PlatformNotSupportedException>(() => world.CakeContext.CreateForwardingLibrary(settings));
        await Assert.That(error.Message).Contains("Linux or macOS");

        world.Environment.ChangeOperatingSystemFamily(PlatformFamily.OSX);
        await Assert.That(() => world.CakeContext.CreateForwardingLibrary(settings)).Throws<ArgumentException>();
    }
}
