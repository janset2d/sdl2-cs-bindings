using Build.Data;
using Build.Data.ProjectMetadata;
using Build.Results;
using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.ValidateBindingPackages;

public sealed class ValidateBindingPackagesTaskTests
{
    [Test]
    public async Task RunAsync_Should_Pack_Every_Enabled_Family_Into_The_Isolated_Output()
    {
        var package = await PackageAssemblyFixture.WithPublicEnums();
        var world = PackageValidationLogData.PackWorld(ManifestFixture.RealManifest, exitCode: 0, world => PackageValidationLogData.SeedPackage(world, package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(world.ProcessInvocations.Select(invocation => invocation.Arguments))
            .IsEquivalentTo(PackageValidationLogData.PackInvocations, CollectionOrdering.Matching);
        await Assert.That(world.ProcessInvocations.Where(invocation => invocation.Arguments.Contains("artifacts/packages", StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    public async Task RunAsync_Should_Succeed_When_Only_The_Permitted_Difference_Remains()
    {
        var package = await PackageAssemblyFixture.WithPublicEnums("Janset.SDL2.Image", PackageValidationLogData.ImageEnum);
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, PackageValidationLogData.ImageLog), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(world.ReadAllText(PackageValidationLogData.ReportPath)).IsEqualTo(PackageValidationLogData.ImageReport);
    }

    [Test]
    public async Task RunAsync_Should_Reject_An_Enum_Diagnostic_For_Another_Assembly()
    {
        var log = PackageValidationLogData.ImageLog.Replace("Janset.SDL2.Image.dll", "Other.dll", StringComparison.Ordinal);
        var package = await PackageAssemblyFixture.WithPublicEnums("Janset.SDL2.Image", PackageValidationLogData.ImageEnum);
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, log), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo(PackageValidationLogData.WrongAssemblyFailure);
    }

    [Test]
    [Arguments("net472", false, "sdl2-image: missing library asset for framework 'net472'.")]
    [Arguments("net9.0", true, "sdl2-image: unexpected library asset for framework 'net9.0'.")]
    public async Task RunAsync_Should_Reject_A_Different_Framework_Set(string framework, bool extra, string expected)
    {
        var supported = PackageAssemblyFixture.SupportedFrameworks;
        var frameworks = extra ? supported.Append(framework) : supported.Except([framework], StringComparer.Ordinal);
        var package = await PackageAssemblyFixture.WithPublicEnums(frameworks, "Janset.SDL2.Image", PackageValidationLogData.ImageEnum);
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, PackageValidationLogData.ImageLog), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_Validation_Reports_An_Unexpected_Diagnostic()
    {
        var diagnostic = PackageValidationLogData.AbsentOnNet10Diagnostics[1];
        var package = await PackageAssemblyFixture.WithPublicEnums("PackageValidationFixture");
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath,
                PackageValidationLogData.ImagePackLog(diagnostic)), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo($"sdl2-image: unexpected package validation diagnostic CP0002: {diagnostic.Message}");
        await Assert.That(world.ReadAllText(PackageValidationLogData.ReportPath)).Contains($"- `CP0002` {diagnostic.Message}");
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_A_Public_Enum_Lacks_The_Permitted_Diagnostic()
    {
        var log = PackageValidationLogData.ImagePackLog(PackageValidationLogData.ImageEnumDiagnostic("SDL2.Image.B"));
        var package = await PackageAssemblyFixture.WithPublicEnums("Janset.SDL2.Image", "SDL2.Image.B", "SDL2.Image.A");
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, log), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo("sdl2-image: missing permitted package validation diagnostic for enum 'SDL2.Image.A'.");
        await Assert.That(world.ReadAllText(PackageValidationLogData.ReportPath)).Contains("- Missing permitted diagnostic for enum `SDL2.Image.A`");
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_Pack_Reports_A_Non_Validation_Error()
    {
        var package = await PackageAssemblyFixture.WithPublicEnums();
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath,
                $"  1:24>{PackageValidationLogData.CompilerError} [E:\\repo\\src\\Janset.SDL2.Image\\Janset.SDL2.Image.csproj]\r\n"), package));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .IsEqualTo($"sdl2-image: pack reported errors other than package validation:\n{PackageValidationLogData.CompilerError}");
    }

    [Test]
    public async Task RunAsync_Should_Fail_When_Pack_Fails_Without_Diagnostics()
    {
        var package = await PackageAssemblyFixture.WithPublicEnums();
        var world = PackageValidationLogData.PackWorld(PackageValidationLogData.ManifestWithOnly("sdl2-image"), exitCode: 1,
            world => PackageValidationLogData.SeedPackage(world.WithTextFile(PackageValidationLogData.ImageLogPath, string.Empty), package));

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
    {
        var metadataReader = Substitute.For<IProjectMetadataReader>();
        metadataReader.Read(Arg.Any<FilePath>()).Returns(Result<EvaluatedProjectMetadata, ProjectMetadataError>.Success(
            new EvaluatedProjectMetadata(PackageAssemblyFixture.SupportedFrameworks, "Authors", "LICENSE", "icon.png")));

        return new TargetTestHost<ValidateBindingPackagesTask>(world).WithServices(services => services
            .AddData()
            .AddSingleton(metadataReader));
    }
}
