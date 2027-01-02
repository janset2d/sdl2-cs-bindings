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
    public async Task RunAsync_Should_Name_A_File_That_Is_Missing()
    {
        var world = FakeCakeWorld.CreateLinux().WithDll("artifacts/missing.so");
        var host = new TargetTestHost<LibraryExportsTask>(world).WithServices(services => services.AddSingleton(Substitute.For<IRuntimeScanner>()));

        await Assert.That((await host.RunAsync()).Exception?.Message).Contains("artifacts/missing.so");
    }
}
