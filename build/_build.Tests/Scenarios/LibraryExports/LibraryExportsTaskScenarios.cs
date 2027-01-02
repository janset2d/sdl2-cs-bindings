using Build.Targets.Harvest.Services;
using Build.Targets.LibraryExports;
using Build.Tests.Fixtures;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Build.Tests.Scenarios.LibraryExports;

public sealed class LibraryExportsTaskScenarios
{
    [Test]
    public async Task RunAsync_Should_Print_The_Exports()
    {
        var scanner = Substitute.For<IRuntimeScanner>();
        scanner.ReadExports(Arg.Any<FilePath>()).Returns(["TTF_Init"]);
        var world = FakeCakeWorld.CreateLinux().WithLddLibrary();

        var result = await new TargetTestHost<LibraryExportsTask>(world).WithServices(services => services.AddSingleton(scanner)).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.Log.HasMessage(LogLevel.Information, "TTF_Init")).IsTrue();
    }

    [Test]
    [Arguments(null)]
    [Arguments("artifacts/missing.so")]
    public async Task RunAsync_Should_Fail_When_Input_Is_Missing(string? path)
    {
        var world = FakeCakeWorld.CreateLinux().WithDlls(path is null ? [] : [path]);

        var result = await new TargetTestHost<LibraryExportsTask>(world).WithServices(services => services.AddSingleton(Substitute.For<IRuntimeScanner>())).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains(path ?? "--dll");
    }
}
