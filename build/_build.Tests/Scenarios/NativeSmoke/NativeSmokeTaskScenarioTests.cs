using System.Globalization;
using System.Text.Json;
using Build.Data;
using Build.Data.Manifest.Models;
using Build.Targets.NativeSmoke;
using Build.Targets.NativeSmoke.Services;
using Build.Tests.Fixtures;
using Build.Validation;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.NativeSmoke;

/// <summary>
/// In-process behavior coverage for <c>NativeSmokeTask</c>: exercises real task orchestration
/// against the fake Cake world. Covers precondition gates (CMakeLists / presets missing),
/// library-set validation, harvest-payload readiness, and the MSVC probe contract — including
/// the runtime proof that probe failure short-circuits before <c>cmake.exe</c> is invoked
/// (asserted via <c>world.ProcessInvocations</c>) and that the per-arch cache prevents
/// duplicate dispatch when Configure + Build both run.
/// </summary>
public sealed class NativeSmokeTaskScenarioTests
{
    private const string LibraryName = "sdl2-core";
    private const string Rid = "win-x64";
    private const string Receipt = "artifacts/binding-layout/win-x64/native.json";
    private const string Measurements = "artifacts/binding-layout/win-x64/native-rows.json";
    private const string PresetOutput = "tests/smoke-tests/native-smoke/build/win-x64";
    private const string CompilerProfile = "MSVC\n19.51.36231\ncl.exe\nx64-windows-hybrid\nheaders-hash\nconfig-hash\nproducer-commit\n";
    private const string CompileCommands = """[{"file":"binding_layout.c","command":"cl.exe /O2 binding_layout.c"}]""";
    private const string MeasuredLayout = """{"target":"x86_64-pc-windows-msvc","rows":[{"type":"SDL_Event","size":56}]}""";

    [Test]
    public async Task RunAsync_Should_Throw_When_Rid_Is_Missing()
    {
        var world = SeedReadyWorld().WithRid("");
        var manifest = ManifestFixture.CreateTestManifestConfig();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("NativeSmoke requires --rid", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_CMakeLists_Is_Missing()
    {
        // CMakePresets present, CMakeLists absent → NativeSmokePreconditionsValidator fails.
        var world = FakeCakeWorld.CreateWindows()
            .WithRid(Rid)
            .WithTextFile("tests/smoke-tests/native-smoke/CMakePresets.json", "{}");
        var manifest = CreateSingleLibraryManifest();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("CMakeLists.txt", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_CMakePresets_Is_Missing()
    {
        var world = FakeCakeWorld.CreateWindows()
            .WithRid(Rid)
            .WithTextFile("tests/smoke-tests/native-smoke/CMakeLists.txt", "# placeholder");
        var manifest = CreateSingleLibraryManifest();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("CMakePresets.json", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Specified_Library_Not_In_Manifest()
    {
        var world = SeedReadyWorld().WithLibraries("sdl2-image");
        var manifest = CreateSingleLibraryManifest();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("sdl2-image", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("manifest.json", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Harvest_Payload_Is_Missing()
    {
        // Project files seeded; harvest output directory NOT seeded → payload check fails.
        var world = FakeCakeWorld.CreateWindows()
            .WithRid(Rid)
            .WithTextFile("tests/smoke-tests/native-smoke/CMakeLists.txt", "# placeholder")
            .WithTextFile("tests/smoke-tests/native-smoke/CMakePresets.json", "{}");
        var manifest = CreateSingleLibraryManifest();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("is missing for library", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("--target Harvest", StringComparison.Ordinal);
    }

    [Test]
    [WindowsOnly]
    public async Task RunAsync_Should_Surface_CakeException_And_Skip_Cmake_When_Msvc_Probe_Fails()
    {
        // Runtime proof for the inlined-runner design's "fail-fast before cmake" property:
        // ApplyMsvcEnvironmentAsync awaits BEFORE _cakeContext.CMake(settings) runs, so a probe
        // exception short-circuits ConfigureAsync before any cmake.exe invocation. Assertion
        // surface: world.ProcessInvocations stays empty + the configure log line never lands.
        var world = SeedReadyWorld();
        var manifest = CreateSingleLibraryManifest();

        var msvcStub = Substitute.For<IMsvcDevEnvironment>();
        msvcStub
            .ResolveAsync(Arg.Any<MsvcTargetArch>(), Arg.Any<CancellationToken>())
            .Returns<Task<IReadOnlyDictionary<string, string>>>(_ =>
                throw new CakeException("MsvcDevEnvironment could not locate Visual Studio."));

        var result = await CreateHost(world, manifest, msvcOverride: msvcStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Visual Studio", StringComparison.Ordinal);
        // Fail-fast signature: ConfigureAsync's first line is the configure-log info entry
        // (it lands BEFORE ApplyMsvcEnvironmentAsync awaits). Probe failure short-circuits
        // configure before _cakeContext.CMake(settings) runs, so log present + empty
        // ProcessInvocations is the runtime evidence that cmake.exe was never invoked.
        await Assert.That(result.Log.HasMessage(LogLevel.Information, "NativeSmoke configure: cmake --preset")).IsTrue();
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    [WindowsOnly]
    public async Task RunAsync_Should_Throw_When_Rid_Is_Not_A_Supported_Windows_Arch()
    {
        // FromRid throws PlatformNotSupportedException for non-Windows RIDs on Windows host;
        // ApplyMsvcEnvironmentAsync wraps it into a CakeException with operator-actionable
        // context. Belt-and-braces — RID validation primarily fails at HarvestPreconditions
        // (triplet missing for non-Windows RIDs), but ConfigureAsync defends in depth.
        var world = SeedReadyWorld()
            .WithRid("win-mips64")
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/runtimes/win-mips64/native/SDL2.dll", "fake");
        var manifest = CreateSingleLibraryManifest();

        var msvcStub = Substitute.For<IMsvcDevEnvironment>();
        msvcStub
            .ResolveAsync(Arg.Any<MsvcTargetArch>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        var result = await CreateHost(world, manifest, msvcOverride: msvcStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("no vcvarsall mapping", StringComparison.Ordinal);
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    [Arguments(0)]
    [Arguments(12)]
    public async Task RunAsync_Should_Replace_Stale_Layout_Receipt_Only_On_Success(int exitCode)
    {
        var staleAtExecution = true;
        var world = SeedReadyWorld()
            .WithTextFile(Receipt, "stale receipt")
            .WithTextFile(PresetOutput + "/native-smoke.exe", "fake smoke")
            .WithTextFile(PresetOutput + "/binding-layout-profile.txt", CompilerProfile)
            .WithTextFile(PresetOutput + "/compile_commands.json", CompileCommands)
            .WithToolPath("cmake.exe", "C:/tools/cmake.exe")
            .WithToolPath("native-smoke.exe", "C:/tools/native-smoke.exe")
            .WithProcessResult("cmake.exe", 0, "")
            .WithProcessResult("native-smoke.exe", exitCode, "")
            .WithProcessSideEffect("native-smoke.exe", current =>
            {
                staleAtExecution = current.FileExists(Receipt);
                current.WithTextFile(Measurements, MeasuredLayout);
            });
        var msvc = Substitute.For<IMsvcDevEnvironment>();
        msvc
            .ResolveAsync(Arg.Any<MsvcTargetArch>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        var result = await CreateHost(world, CreateSingleLibraryManifest(), msvc).RunAsync();

        await Assert.That(staleAtExecution).IsFalse();
        await Assert.That(result.Exception?.Message).IsEqualTo(exitCode == 0 ? null : "native-smoke: Process returned an error (exit code 12).");
        await Assert.That(world.FileExists(Measurements)).IsFalse();

        if (exitCode != 0)
        {
            await Assert.That(world.FileExists(Receipt)).IsFalse();
            return;
        }

        var file = world.FileSystem.GetFile(world.RepoRoot.CombineWithFilePath(Receipt));
        using var json = JsonDocument.Parse(file.GetTextContent());
        var receipt = json.RootElement;
        await Assert.That(receipt.GetProperty("schemaVersion").GetInt32()).IsEqualTo(1);
        await Assert.That(receipt.GetProperty("commit").GetString()).IsEqualTo("producer-commit");
        await Assert.That(receipt.GetProperty("rid").GetString()).IsEqualTo("win-x64");
        await Assert.That(receipt.GetProperty("triplet").GetString()).IsEqualTo("x64-windows-hybrid");
        var compiler = receipt.GetProperty("compiler");
        await Assert.That(compiler.GetProperty("target").GetString()).IsEqualTo("x86_64-pc-windows-msvc");
        await Assert.That(compiler.GetProperty("flags").GetString()).IsEqualTo("cl.exe /O2 binding_layout.c");
        await Assert.That(receipt.GetProperty("headersSha256").GetString()).IsEqualTo("headers-hash");
        await Assert.That(receipt.GetProperty("configurationSha256").GetString()).IsEqualTo("config-hash");
        var binary = receipt.GetProperty("libraries")[0].GetProperty("files")[0];
        await Assert.That(binary.GetProperty("name").GetString()).IsEqualTo("SDL2.dll");
        await Assert.That(binary.GetProperty("sha256").GetString()).IsEqualTo("b5d54c39e66671c9731b9f471e585d8262cd4f54963f0c93082d8dcf334d4c78");
        var measured = receipt
            .GetProperty("rows")
            .EnumerateArray()
            .Select(row => string.Create(CultureInfo.InvariantCulture, $"{row.GetProperty("type").GetString()}/{row.GetProperty("size").GetInt32()}"));
        await Assert.That(measured).IsEquivalentTo(["SDL_Event/56"], CollectionOrdering.Matching);
    }

    private static FakeCakeWorld SeedReadyWorld() =>
        FakeCakeWorld.CreateWindows()
            .WithRid(Rid)
            .WithTextFile("tests/smoke-tests/native-smoke/CMakeLists.txt", "# placeholder")
            .WithTextFile("tests/smoke-tests/native-smoke/CMakePresets.json", "{}")
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/runtimes/{Rid}/native/SDL2.dll", "fake");

    private static TargetTestHost<NativeSmokeTask> CreateHost(
        FakeCakeWorld world,
        ManifestConfig? manifest = null,
        IMsvcDevEnvironment? msvcOverride = null)
    {
        var host = new TargetTestHost<NativeSmokeTask>(world);

        if (manifest is not null)
        {
            host.WithManifest(manifest);
        }

        return host.WithServices(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddNativeSmoke();

            if (msvcOverride is not null)
            {
                services.AddSingleton(msvcOverride);
            }
        });
    }

    private static ManifestConfig CreateSingleLibraryManifest()
    {
        var baseline = ManifestFixture.CreateTestManifestConfig();
        var library = ManifestFixture.CreateTestCoreLibrary() with { Name = LibraryName };
        return baseline with
        {
            LibraryManifests = [library],
        };
    }
}
