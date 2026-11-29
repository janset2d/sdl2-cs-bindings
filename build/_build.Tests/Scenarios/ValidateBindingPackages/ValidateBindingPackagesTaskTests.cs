using Build.Data;
using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.ValidateBindingPackages;

public sealed class ValidateBindingPackagesTaskTests
{
    [Test]
    public async Task RunAsync_Should_Pack_Every_Enabled_Family_Into_The_Isolated_Output()
    {
        var world = PackageValidationLogData.PackWorld(ManifestFixture.RealManifest, exitCode: 0, PackageValidationLogData.SeedPackage);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(world.ProcessInvocations.Select(invocation => invocation.Arguments))
            .IsEquivalentTo(PackageValidationLogData.PackInvocations, CollectionOrdering.Matching);
        await Assert.That(world.ProcessInvocations.Where(invocation => invocation.Arguments.Contains("artifacts/packages", StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    public async Task RunAsync_Should_Succeed_And_Write_The_Report_When_Validation_Reports_Diagnostics()
    {
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, PackageValidationLogData.ImageLog)));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(world.ReadAllText(PackageValidationLogData.ReportPath)).IsEqualTo(PackageValidationLogData.ImageReport);
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_Pack_Reports_A_Non_Validation_Error()
    {
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath,
                $"  1:24>{PackageValidationLogData.CompilerError} [E:\\repo\\src\\Janset.SDL2.Image\\Janset.SDL2.Image.csproj]\r\n")));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .IsEqualTo($"sdl2-image: pack reported errors other than package validation:\n{PackageValidationLogData.CompilerError}");
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_Pack_Fails_Without_Diagnostics()
    {
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, string.Empty)));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .IsEqualTo($"sdl2-image: pack exited with code 1 without a package validation diagnostic; see {PackageValidationLogData.ImageLogPath}.");
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_A_Package_Is_Missing()
    {
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 0, world => world);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo($"sdl2-image: pack produced 0 packages in {PackageValidationLogData.Packages}; expected one.");
        await Assert.That(world.FileExists(PackageValidationLogData.ReportPath)).IsFalse();
    }

    private static TargetTestHost<ValidateBindingPackagesTask> CreateHost(FakeCakeWorld world)
        => new TargetTestHost<ValidateBindingPackagesTask>(world).WithServices(services => services.AddData());
}
