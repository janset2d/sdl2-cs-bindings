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
    private const string Triplet = "x64-windows-hybrid";
    private const string CompilerProfile = "MSVC\n19.51.36231\ncl.exe\nx64-windows-hybrid\nheaders-hash\nconfig-hash\nproducer-commit\nsources-hash\ntrue\n";
    private const string CompileCommands = """[{"file":"binding_layout.c","command":"cl.exe /O2 binding_layout.c"}]""";
    private const string MeasuredLayout = """
        {"target":"x86_64-pc-windows-msvc","rows":[
          {"kind":"record","family":"SDL2","type":"SDL_Event","size":56},
          {"kind":"enumerator","family":"SDL2","type":"SDL_bool","name":"SDL_TRUE","unsignedBits":1}
        ]}
        """;
    private const string InstalledAbi = "triplet x64-windows-hybrid\ntriplet_abi fixture-triplet-abi\n";
    private const string PayloadHash = "b5d54c39e66671c9731b9f471e585d8262cd4f54963f0c93082d8dcf334d4c78";
    private const string OtherPayloadHash = "9d6f965ac832e40a5df6c06afe983e3b449c07b843ff51ce76204de05c690d11";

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
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root)
            .WithTextFile(Receipt, "stale receipt")
            .WithProcessResult("native-smoke.exe", exitCode, "")
            .WithProcessSideEffect("native-smoke.exe", current =>
            {
                staleAtExecution = current.FileExists(Receipt);
                WriteRawRows(current, MeasuredLayout);
            });

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        await Assert.That(staleAtExecution).IsFalse();
        var smoke = world.ProcessInvocations[^1];
        await Assert.That(smoke.Command.FullPath).IsEqualTo($"{world.RepoRoot.FullPath}/{PresetOutput}/native-smoke.exe");
        await Assert.That(smoke.Arguments).IsEqualTo($"\"{world.RepoRoot.FullPath}/{Measurements}\"");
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
        await Assert.That(receipt.GetProperty("schemaVersion").GetInt32()).IsEqualTo(2);
        await Assert.That(receipt.GetProperty("commit").GetString()).IsEqualTo("producer-commit");
        await Assert.That(receipt.GetProperty("producerMatchesCommit").GetBoolean()).IsTrue();
        await Assert.That(receipt.GetProperty("producerSourcesSha256").GetString()).IsEqualTo("sources-hash");
        await Assert.That(receipt.GetProperty("rid").GetString()).IsEqualTo("win-x64");
        await Assert.That(receipt.GetProperty("triplet").GetString()).IsEqualTo("x64-windows-hybrid");
        var compiler = receipt.GetProperty("compiler");
        await Assert.That(compiler.GetProperty("target").GetString()).IsEqualTo("x86_64-pc-windows-msvc");
        await Assert.That(compiler.GetProperty("measurementCommand").GetString()).IsEqualTo("cl.exe /O2 binding_layout.c");
        await Assert.That(receipt.GetProperty("headersSha256").GetString()).IsEqualTo("headers-hash");
        await Assert.That(receipt.GetProperty("configurationSha256").GetString()).IsEqualTo("config-hash");
        var library = receipt.GetProperty("libraries")[0];
        var installed = library.GetProperty("installedPackage");
        await Assert.That(installed.GetProperty("abiInfoSha256").GetString()).IsEqualTo("886c8a1c2dd69c954324d26c5c9746ad694ef6bc7de3f79b9f33447798c4a92e");
        await Assert.That(installed.GetProperty("triplet").GetString()).IsEqualTo(Triplet);
        await Assert.That(installed.GetProperty("tripletAbi").GetString()).IsEqualTo("fixture-triplet-abi");
        await Assert.That(installed.GetProperty("version").GetString()).IsEqualTo("2.32.10");
        await Assert.That(installed.GetProperty("spdxVerified").GetBoolean()).IsTrue();
        var binary = library.GetProperty("files")[0];
        await Assert.That(binary.GetProperty("name").GetString()).IsEqualTo("SDL2.dll");
        await Assert.That(binary.GetProperty("sha256").GetString()).IsEqualTo("b5d54c39e66671c9731b9f471e585d8262cd4f54963f0c93082d8dcf334d4c78");
        var rows = receipt.GetProperty("rows").EnumerateArray().ToArray();
        var measured = rows
            .Where(row => row.GetProperty("kind").GetString() == "record")
            .Select(row => string.Create(CultureInfo.InvariantCulture, $"{row.GetProperty("type").GetString()}/{row.GetProperty("size").GetInt32()}"));
        await Assert.That(measured).IsEquivalentTo(["SDL_Event/56"], CollectionOrdering.Matching);
        var values = rows
            .Where(row => row.GetProperty("kind").GetString() == "enumerator")
            .Select(row => string.Create(CultureInfo.InvariantCulture,
                $"{row.GetProperty("family").GetString()}/{row.GetProperty("type").GetString()}.{row.GetProperty("name").GetString()}={row.GetProperty("unsignedBits").GetInt32()}"));
        await Assert.That(values).IsEquivalentTo(["SDL2/SDL_bool.SDL_TRUE=1"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("sdl2-core")]
    [Arguments("sdl2-core", "SDL2_image", "sdl2-core")]
    public async Task RunAsync_Should_Keep_Canonical_Receipt_When_Selection_Is_Scoped_Or_Repeated(params string[] selection)
    {
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root).WithLibraries(selection).WithTextFile(Receipt, "prior full receipt");
        var single = CreateSingleLibraryManifest();
        var manifest = single with { LibraryManifests = single.LibraryManifests.Add(ManifestFixture.CreateTestSatelliteLibrary()) };
        world.WithTextFile($"artifacts/harvest_output/SDL2_image/runtimes/{Rid}/native/SDL2_image.dll", "image");

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Exception?.Message).IsNull();
        await Assert.That(world.ProcessInvocations[^1].Command.GetFilename().FullPath).IsEqualTo("native-smoke.exe");
        await Assert.That(world.ReadAllText(Receipt)).IsEqualTo("prior full receipt");
        await Assert.That(world.FileExists(Measurements)).IsFalse();
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RunAsync_Should_Use_The_Resolved_Install_And_Refuse_Different_Harvest_Bytes(bool mismatch)
    {
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root);
        var installRoot = $"{world.RepoRoot.FullPath}/other install";
        world.VcpkgInstalledDir = new DirectoryInfo(installRoot);
        SeedInstall(world, installRoot, mismatch ? "different" : "fake", mismatch ? OtherPayloadHash : PayloadHash);

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        var expected = mismatch ? $"SDL2.dll: harvested SHA-256 {PayloadHash}, installed SHA-256 {OtherPayloadHash}." : null;
        await Assert.That(result.Exception?.Message).IsEqualTo(expected);
        await Assert.That(world.ProcessInvocations[0].Arguments).Contains($"\"-DVCPKG_INSTALLED_DIR={installRoot}\"", StringComparison.Ordinal);
        await Assert.That(world.ProcessInvocations[0].Arguments)
            .Contains($"\"-DCMAKE_TOOLCHAIN_FILE={world.RepoRoot.FullPath}/external/vcpkg/scripts/buildsystems/vcpkg.cmake\"", StringComparison.Ordinal);
        await Assert.That(world.FileExists(Receipt)).IsEqualTo(!mismatch);
    }

    [Test]
    [Arguments("SDL.h", "1e0584a25d9f43bf5cbd0aec01eb1af2220ed085b4e7f1837b0d89958cae353a")]
    [Arguments("unlisted.h", "missing")]
    public async Task RunAsync_Should_Refuse_A_Header_That_Differs_From_The_Installed_Record(string header, string expectedHash)
    {
        const string list = $"vcpkg_installed/vcpkg/info/sdl2_2.32.10_{Triplet}.list";
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root).WithTextFile($"vcpkg_installed/{Triplet}/include/SDL2/{header}", "different");
        world.WithTextFile(list, $"{Triplet}/include/SDL2/{header}\n{Triplet}/bin/SDL2.dll\n");

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        await Assert.That(result.Exception?.Message)
            .IsEqualTo($"include/SDL2/{header}: vcpkg SPDX SHA-256 {expectedHash}, installed SHA-256 {OtherPayloadHash}.");
        await Assert.That(world.FileExists(Receipt)).IsFalse();
    }

    [Test]
    public async Task RunAsync_Should_Refuse_A_Closure_That_Differs_From_The_Harvest_Status()
    {
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root);
        const string status = $"artifacts/harvest_output/{LibraryName}/rid-status/{Rid}.json";
        world.WithTextFile(status, world.ReadAllText(status).Replace("\"runtime_files_count\": 0", "\"runtime_files_count\": 1", StringComparison.Ordinal));

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        await Assert.That(result.Exception?.Message).IsEqualTo("Incomplete harvest closure for 'sdl2-core' on 'win-x64'.");
        await Assert.That(world.FileExists(Receipt)).IsFalse();
    }

    [Test]
    public async Task RunAsync_Should_Record_When_The_Installed_Package_Has_No_Spdx()
    {
        using var root = new TempDirectory();
        var world = SeedReceiptRun(root);
        world.FileSystem.GetFile(world.RepoRoot.CombineWithFilePath($"vcpkg_installed/{Triplet}/share/sdl2/vcpkg.spdx.json")).Delete();

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        await Assert.That(result.Exception?.Message).IsNull();
        using var receipt = JsonDocument.Parse(world.ReadAllText(Receipt));
        var library = receipt.RootElement.GetProperty("libraries")[0];
        await Assert.That(library.GetProperty("family").GetString()).IsEqualTo(LibraryName);
        await Assert.That(library.GetProperty("installedPackage").GetProperty("spdxVerified").GetBoolean()).IsFalse();
    }

    private static FakeCakeWorld SeedReceiptRun(TempDirectory root)
    {
        // Cake.CMake creates the source directory on disk even with a fake process runner.
        // The globber and DirectoryInfo need the host's path syntax, independent of the target RID.
        var world = SeedReadyWorld(root.Path);
        world
            .WithTextFile(PresetOutput + "/native-smoke.exe", "fake smoke")
            .WithTextFile(PresetOutput + "/binding-layout-profile.txt", CompilerProfile)
            .WithTextFile(PresetOutput + "/compile_commands.json", CompileCommands)
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{Rid}.json", FixtureLoader.Load("Harvest/rid-status-success-win-x64.json"))
            .WithToolPath("cmake.exe", world.RepoRoot.CombineWithFilePath("tools/cmake.exe"))
            .WithToolPath("native-smoke.exe", world.RepoRoot.CombineWithFilePath("tools/native-smoke.exe"))
            .WithProcessResult("cmake.exe", 0, "")
            .WithProcessResult("native-smoke.exe", 0, "")
            .WithProcessSideEffect("native-smoke.exe", current => WriteRawRows(current, MeasuredLayout));
        SeedInstall(world, "vcpkg_installed", "fake", PayloadHash);
        return world;
    }

    private static void WriteRawRows(FakeCakeWorld world, string rows)
    {
        var argument = world.ProcessInvocations[^1].Arguments.Trim('"');
        var prefix = $"{world.RepoRoot.FullPath}/";

        if (argument.StartsWith(prefix, StringComparison.Ordinal))
        {
            world.WithTextFile(argument[prefix.Length..], rows);
        }
    }

    private static void SeedInstall(FakeCakeWorld world, string root, string payload, string payloadHash)
    {
        var triplet = $"{root}/{Triplet}";
        world
            .WithTextFile($"{triplet}/bin/SDL2.dll", payload)
            .WithTextFile($"{triplet}/include/SDL2/SDL.h", "header")
            .WithTextFile($"{root}/vcpkg/info/sdl2_2.32.10_{Triplet}.list", $"{Triplet}/include/SDL2/SDL.h\n{Triplet}/bin/SDL2.dll\n")
            .WithTextFile($"{triplet}/share/sdl2/vcpkg_abi_info.txt", InstalledAbi)
            .WithTextFile($"{triplet}/share/sdl2/vcpkg.spdx.json", $$"""
                {"packages":[{"name":"sdl2","versionInfo":"2.32.10"}],"files":[
                  {"fileName":"./bin/SDL2.dll","checksums":[{"algorithm":"SHA256","checksumValue":"{{payloadHash}}"}]},
                  {"fileName":"./include/SDL2/SDL.h","checksums":[{"algorithm":"SHA256","checksumValue":"1e0584a25d9f43bf5cbd0aec01eb1af2220ed085b4e7f1837b0d89958cae353a"}]}
                ]}
                """);
    }

    private static FakeCakeWorld SeedReadyWorld(string? repoRoot = null) =>
        FakeCakeWorld.Create(OperatingSystem.IsWindows() ? FakeRepoPlatform.Windows : FakeRepoPlatform.Unix, repoRoot)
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

            var msvc = msvcOverride ?? Substitute.For<IMsvcDevEnvironment>();

            if (msvcOverride is null)
            {
                msvc
                    .ResolveAsync(Arg.Any<MsvcTargetArch>(), Arg.Any<CancellationToken>())
                    .Returns(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
            }

            services.AddSingleton(msvc);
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
