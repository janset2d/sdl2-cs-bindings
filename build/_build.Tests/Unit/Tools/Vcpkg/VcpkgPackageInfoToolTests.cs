using Build.Tests.Fixtures;
using Build.Tools.Vcpkg;
using Build.Tools.Vcpkg.Settings;

namespace Build.Tests.Unit.Tools.Vcpkg;

public sealed class VcpkgPackageInfoToolTests
{
    [Test]
    public async Task GetPackageInfoJson_Should_Return_Output_And_Include_Expected_Arguments()
    {
        var world = VcpkgInstallData.CreateWorld()
            .WithToolPath("C:/tools/vcpkg.exe")
            .WithProcessResult("vcpkg.exe", exitCode: 0, stdOut: VcpkgPackageInfoFixture.EmptyResults);
        var tool = new VcpkgPackageInfoTool(world.CakeContext);

        var settings = new VcpkgPackageInfoSettings(VcpkgInstallData.Root)
        {
            Triplet = "x64-windows-hybrid",
            Installed = true,
            Transitive = true,
            JsonOutput = true,
        };

        var output = tool.GetPackageInfoJson(settings, "sdl2-image:x64-windows-hybrid");

        await Assert.That(output).IsEqualTo(VcpkgPackageInfoFixture.EmptyResults.TrimEnd());

        var invocation = world.ProcessInvocations.Single();
        await Assert.That(invocation.Command.FullPath).IsEqualTo(VcpkgInstallData.Root.CombineWithFilePath("vcpkg.exe").FullPath);
        var renderedArgs = invocation.Arguments;
        await Assert.That(renderedArgs).Contains("x-package-info");
        await Assert.That(renderedArgs).Contains("sdl2-image:x64-windows-hybrid");
        await Assert.That(renderedArgs).Contains("--triplet");
        await Assert.That(renderedArgs).Contains("x64-windows-hybrid");
        await Assert.That(renderedArgs).Contains("--x-installed");
        await Assert.That(renderedArgs).Contains("--x-transitive");
        await Assert.That(renderedArgs).Contains("--x-json");
    }

    [Test]
    public async Task GetPackageInfoJson_Should_Return_Output_When_Process_Exits_NonZero_But_Has_Stdout()
    {
        var world = VcpkgInstallData.CreateWorld()
            .WithProcessResult("vcpkg.exe", exitCode: 1, stdOut: VcpkgPackageInfoFixture.Sdl2MinimalWindows);
        var tool = new VcpkgPackageInfoTool(world.CakeContext);

        var settings = new VcpkgPackageInfoSettings(VcpkgInstallData.Root)
        {
            JsonOutput = true,
            Installed = true,
        };

        var output = tool.GetPackageInfoJson(settings, "sdl2:x64-windows-hybrid");

        await Assert.That(output).IsEqualTo(VcpkgPackageInfoFixture.Sdl2MinimalWindows.TrimEnd());
    }

    [Test]
    public async Task GetPackageInfoJson_Should_Join_Output_Lines_With_LineFeed_When_Stdout_Has_Multiple_Lines()
    {
        var world = VcpkgInstallData.CreateWorld()
            .WithProcessResult("vcpkg.exe", exitCode: 0, stdOut: VcpkgPackageInfoToolData.MultiLineEmptyResults);
        var tool = new VcpkgPackageInfoTool(world.CakeContext);

        var settings = new VcpkgPackageInfoSettings(VcpkgInstallData.Root);

        var output = tool.GetPackageInfoJson(settings, "sdl2:x64-windows-hybrid");

        await Assert.That(output).IsNotNull();
        await Assert.That(output).IsEqualTo(VcpkgPackageInfoToolData.MultiLineEmptyResults);
    }

    [Test]
    public async Task GetPackageInfoJson_Should_Return_Null_When_Command_Produces_No_Output()
    {
        var world = VcpkgInstallData.CreateWorld();
        var tool = new VcpkgPackageInfoTool(world.CakeContext);

        var settings = new VcpkgPackageInfoSettings(VcpkgInstallData.Root);

        var output = tool.GetPackageInfoJson(settings, "sdl2:x64-windows-hybrid");

        await Assert.That(output).IsNull();
    }
}
