using Build.Tests.Fixtures;
using Build.Tools.Vcpkg;
using Build.Tools.Vcpkg.Settings;
using Cake.Core;

namespace Build.Tests.Unit.Tools.Vcpkg;

public sealed class VcpkgInstallToolTests
{
    [Test]
    [Arguments(true, "vcpkg", "bootstrap-vcpkg.bat")]
    [Arguments(false, "vcpkg.exe", "bootstrap-vcpkg.sh")]
    public async Task Install_Should_Reject_An_Executable_For_Another_System(bool windows, string foreign, string bootstrap)
    {
        var world = windows ? FakeCakeWorld.CreateWindows() : FakeCakeWorld.CreateLinux();
        var root = world.RepoRoot.Combine("external/vcpkg");
        var executable = root.CombineWithFilePath(foreign);
        world.WithBinaryFile(executable, []).WithToolPath(executable);
        var tool = new VcpkgInstallTool(world.CakeContext);

        var error = await Assert.That(() => tool.Install(new VcpkgInstallSettings(root))).Throws<CakeException>();

        await Assert.That(error!.Message).Contains(executable.FullPath);
        await Assert.That(error.Message).Contains(bootstrap);
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    [MethodDataSource(typeof(VcpkgInstallData), nameof(VcpkgInstallData.MissingPackages))]
    public async Task Install_Should_Reject_Missing_Packages_In_Classic_Mode(IReadOnlyList<string>? packages)
    {
        var world = VcpkgInstallData.CreateWorld();
        var tool = new VcpkgInstallTool(world.CakeContext);

        var exception = await Assert.That(() => tool.Install(VcpkgInstallData.AllSwitches(), packages))
            .ThrowsExactly<ArgumentException>();

        await Assert.That(exception!.ParamName).IsEqualTo("packages");
    }

    [Test]
    public async Task Install_Should_Use_The_Repository_Before_Path()
    {
        const string own = "/repo/external/vcpkg/vcpkg";
        var world = FakeCakeWorld.CreateLinux("/repo")
            .WithTextFile(own, string.Empty)
            .WithTextFile("/usr/local/bin/vcpkg", string.Empty)
            .WithToolPath("/usr/local/bin/vcpkg")
            .WithProcessResult("vcpkg", exitCode: 0, stdOut: "");

        new VcpkgInstallTool(world.CakeContext).Install(new VcpkgInstallSettings("/repo/external/vcpkg"));

        await Assert.That(world.ProcessInvocations.Single().Command.FullPath).IsEqualTo(own);
    }

    [Test]
    public async Task Install_Should_Render_All_Switches_In_Order()
    {
        var world = VcpkgInstallData.CreateWorld();
        var tool = new VcpkgInstallTool(world.CakeContext);

        tool.Install(VcpkgInstallData.AllSwitches(), ["sdl2", "sdl2-image"]);

        await Assert.That(world.ProcessInvocations.Single().Arguments).IsEqualTo(VcpkgInstallData.ExpectedArguments);
    }
}
