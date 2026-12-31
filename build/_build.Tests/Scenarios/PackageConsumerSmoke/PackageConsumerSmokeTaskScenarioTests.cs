using Build.Data;
using Build.Data.ProjectMetadata;
using Build.Host.Processes;
using Build.Results;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PackageConsumerSmoke.Services;
using Build.Tests.Fixtures;
using Build.Validation;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Build.Tests.Scenarios.PackageConsumerSmoke;

/// <summary>
/// In-process behavior coverage for <c>PackageConsumerSmokeTask</c>: exercises real task
/// orchestration against the fake Cake world. Happy path validates dotnet build + test
/// invocation surfaces; failure paths cover boundary preconditions, scope drift, and
/// missing version mappings.
/// </summary>
public sealed class PackageConsumerSmokeTaskScenarioTests
{
    [Test]
    public async Task RunAsync_Should_Invoke_Compile_Sanity_And_Smoke_Test_When_Happy_Path()
    {
        var world = NewWorld(repoRoot: "C:/repo dir");
        SeedSmokeProjects(world);
        // Versions match the multi-family fixture: sdl2-core@2.32.0 + sdl2-image@2.8.0.
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));
        world.Environment.SetEnvironmentVariable("ProgramFiles(x86)", @"C:\Programs");
        world.Environment.SetEnvironmentVariable("PATH", @"C:\Tools");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(result.Success).IsTrue();

        var dotnetInvocations = world.ProcessInvocations
            .Where(p => string.Equals(p.Command.GetFilename().FullPath, "dotnet", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Arguments)
            .Where(command => !command.StartsWith("build-server ", StringComparison.Ordinal))
            .ToArray();

        await Assert.That(dotnetInvocations.Length).IsEqualTo(4);

        foreach (var command in dotnetInvocations)
        {
            var properties = command.Split(' ').Where(token => token.StartsWith("/property:", StringComparison.Ordinal));
            await Assert.That(string.Join(' ', properties)).IsEqualTo(
                "/property:LocalPackageFeed=C:/repo%20dir/artifacts/packages " +
                "/property:RestorePackagesPath=C:/repo%20dir/artifacts/package-consumer-smoke/packages-cache " +
                "/property:JansetSdl2CorePackageVersion=2.32.0 /property:JansetSdl2ImagePackageVersion=2.8.0");
        }

        var commands = string.Join('\n', dotnetInvocations);
        await Assert.That(commands).Matches(@"(?m)^build .*Compile\.NetStandard");
        await Assert.That(commands).Matches(@"(?m)^test .*PackageConsumer\.Smoke\.csproj.*net10\.0");
        await Assert.That(commands).Matches(@"(?m)^test .*AbiTests\.csproj.*net10\.0.*--zero-tests-policy strict");
        await Assert.That(commands).Matches(@"(?m)^publish .*Publish\.NativeAot\.csproj.*-f net10\.0 -r win-x64 -o .*native-aot/net10\.0");
        // The program comes last, right after its publish.
        await Assert.That(world.ProcessInvocations[^2].EnvironmentVariables["PATH"]).IsEqualTo(@"C:\Programs\Microsoft Visual Studio\Installer;C:\Tools");
    }

    [Test]
    [Arguments("win-x86", "net11.0", "", "net11.0, native AOT")]
    [Arguments("win-x86", "net10.0", "C:/repo/artifacts/package-consumer-smoke/native-aot/net10.0/Publish.NativeAot.exe", "")]
    [Arguments("linux-x64", "net11.0", "/repo/artifacts/package-consumer-smoke/native-aot/net11.0/Publish.NativeAot", "")]
    [Arguments("win-x64", "net472", "", "net472")]
    public async Task RunAsync_Should_Start_The_Native_Aot_Program_Or_Say_Why_Not(string rid, string framework, string program, string skipped)
    {
        var world = NewSeededWorld(rid);

        var result = await CreateHost(world, framework: framework).RunAsync();
        var programs = world.ProcessInvocations
            .Select(invocation => invocation.Command.FullPath)
            .Where(command => command.Contains("Publish.NativeAot", StringComparison.Ordinal));

        await Assert.That(result.Exception).IsNull();
        await Assert.That(string.Join(", ", programs)).IsEqualTo(program);
        await Assert.That(world.Log.HasMessage(LogLevel.Warning, $"skipping TFM '{skipped}")).IsEqualTo(!string.IsNullOrEmpty(skipped));
    }

    [Test]
    public async Task RunAsync_Should_Fail_With_The_Message_Of_The_Native_Aot_Program_When_It_Gets_A_Wrong_Answer()
    {
        var world = NewSeededWorld().WithProcessResult("Publish.NativeAot.exe", exitCode: 1, stdOut: "", stdErr: "SDL_Init gave a wrong answer.");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("exit code 1", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("SDL_Init gave a wrong answer.", StringComparison.Ordinal);
    }

    [Test]
    [WindowsOnly]
    [Arguments("win-x64", "win-x64", "none/bin X64, none/publish X64")]
    [Arguments("win-x86", "win-x64", "x86/bin X86, x86/publish X86")]
    [Arguments("win-arm64", "win-arm64", "ARM64/bin Arm64, ARM64/publish Arm64")]
    [Arguments("win-arm64", "win-x64", "ARM64/bin Arm64, ARM64/publish Arm64, none/bin X64, none/publish X64")]
    public async Task RunAsync_Should_Start_Each_Framework_Program_From_Both_Folders_For_The_Architecture_It_Must_Have(string rid, string held, string expected)
    {
        var library = $"artifacts/package-consumer-smoke/packages-cache/janset.sdl2.core.native/2.32.0/runtimes/{held}/native/SDL2.dll";
        var world = NewSeededWorld(rid).WithProcessSideEffect("dotnet", restored => restored.WithBinaryFile(library, []));

        var result = await CreateHost(world, framework: "net472").RunAsync();
        var publishes = string.Join('\n', world.ProcessInvocations
            .Select(invocation => invocation.Arguments)
            .Where(arguments => arguments.Contains("Publish.NetFramework.csproj", StringComparison.Ordinal)));
        var programs = world.ProcessInvocations
            .Where(invocation => invocation.Command.FullPath.EndsWith("/Publish.NetFramework/release/Publish.NetFramework.exe", StringComparison.Ordinal))
            .Select(invocation => $"{invocation.Command.FullPath.Split("/net-framework/")[1].Split("/Publish.")[0]} {invocation.Arguments}");

        await Assert.That(result.Exception).IsNull();
        await Assert.That(string.Join(", ", programs)).IsEqualTo(expected);
        await Assert.That(publishes).DoesNotContain(" -r ", StringComparison.Ordinal);
        await Assert.That(publishes).DoesNotContain("-p:Platform=", StringComparison.Ordinal);
    }

    [Test]
    [Arguments("win-x86", "net11.0", "PackageConsumer.Smoke")]
    [Arguments("win-x86", "net10.0", "PackageConsumer.Smoke, AbiTests")]
    [Arguments("win-x64", "net11.0", "PackageConsumer.Smoke, AbiTests")]
    public async Task RunAsync_Should_Leave_The_Abi_Tests_Out_Only_Where_The_Runtime_Breaks_Them(string rid, string framework, string expected)
    {
        var world = NewWorld().WithRid(rid);
        SeedSmokeProjects(world);
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));

        var result = await CreateHost(world, framework: framework).RunAsync();
        var projects = world.ProcessInvocations
            .Where(invocation => invocation.Arguments.StartsWith("test ", StringComparison.Ordinal))
            .Select(invocation => new FilePath(invocation.Arguments.Split('"')[1]).GetFilenameWithoutExtension().FullPath);

        await Assert.That(result.Exception).IsNull();
        await Assert.That(string.Join(", ", projects)).IsEqualTo(expected);
    }

    [Test]
    [WindowsOnly]
    public async Task RunAsync_Should_Run_Both_Projects_On_Framework_For_The_Requested_Platform()
    {
        var world = NewWorld().WithRid("win-x86");
        SeedSmokeProjects(world);
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));

        await CreateHost(world, framework: "net472").RunAsync();
        var commands = string.Join('\n', world.ProcessInvocations.Select(invocation => invocation.Arguments));

        await Assert.That(commands).Matches(@"(?m)^test .*PackageConsumer\.Smoke\.csproj.*-f net472 -r win-x86.*-p:Platform=x86");
        await Assert.That(commands).Matches(@"(?m)^test .*AbiTests\.csproj.*-f net472 -r win-x86.*-p:Platform=x86");
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_FamilyVersions_Empty()
    {
        // No --versions-file passed at all — task entry should fail-loud.
        var world = NewWorld();
        world.WithVersionsFile(null);
        SeedSmokeProjects(world);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("requires --versions-file", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Smoke_Project_Missing()
    {
        var world = NewWorld();
        // Only seed compile-sanity + feed; smoke project absent → preconditions validator surfaces.
        world.WithTextFile("tests/smoke-tests/package-smoke/Compile.NetStandard/Compile.NetStandard.csproj", BuildSmokeCsproj("sdl2-core", "sdl2-image"));
        world.WithTextFile("artifacts/packages/.placeholder", "");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("[PCSP-01]", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("smoke project", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Csproj_Scope_Misses_Manifest_Family()
    {
        var world = NewWorld();
        // Csproj only references sdl2-core; manifest declares sdl2-core + sdl2-image.
        world.WithTextFile("tests/smoke-tests/package-smoke/PackageConsumer.Smoke/PackageConsumer.Smoke.csproj", BuildSmokeCsproj("sdl2-core"));
        world.WithTextFile("tests/smoke-tests/package-smoke/Compile.NetStandard/Compile.NetStandard.csproj", BuildSmokeCsproj("sdl2-core"));
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("scope drift", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Forward_CancellationToken_To_DotNetRuntimeEnvironment()
    {
        using var cts = new CancellationTokenSource();
        var world = NewWorld().WithCancellationToken(cts.Token);
        SeedSmokeProjects(world);
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));

        var runtimeEnvironment = CreateDefaultRuntimeEnvironment();

        var result = await CreateHost(world, runtimeEnvironment).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await runtimeEnvironment.Received().ResolveAsync(
            Arg.Any<string>(),
            Arg.Any<IReadOnlyList<string>>(),
            Arg.Is<CancellationToken>(ct => ct == cts.Token));
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Required_Nupkg_Missing_From_Feed()
    {
        var world = NewWorld();
        SeedSmokeProjects(world);
        // Multi-family fixture: sdl2-core@2.32.0 + sdl2-image@2.8.0. Feed seeds only sdl2-core
        // pair; sdl2-image native nupkg is deliberately absent.
        world.WithBinaryFile("artifacts/packages/Janset.SDL2.Core.2.32.0.nupkg", []);
        world.WithBinaryFile("artifacts/packages/Janset.SDL2.Core.Native.2.32.0.nupkg", []);
        world.WithBinaryFile("artifacts/packages/Janset.SDL2.Image.2.8.0.nupkg", []);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Janset.SDL2.Image.Native.2.8.0.nupkg", StringComparison.Ordinal);
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private const string VersionsFilePath = "artifacts/resolve-versions/versions.json";

    private static FakeCakeWorld NewWorld(string rid = "win-x64", string? repoRoot = null)
    {
        return (rid.StartsWith("win", StringComparison.Ordinal) ? FakeCakeWorld.CreateWindows(repoRoot) : FakeCakeWorld.CreateLinux(repoRoot))
            .WithRid(rid)
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithVersionsFile(VersionsFilePath)
            .WithTextFile(VersionsFilePath, FixtureLoader.Load("Versions/versions-multi-family.json"))
            .WithProcessResult("dotnet", exitCode: 0, stdOut: "")
            .WithProcessResult("Publish.NativeAot", exitCode: 0, stdOut: "")
            .WithProcessResult("Publish.NativeAot.exe", exitCode: 0, stdOut: "")
            .WithProcessResult("Publish.NetFramework.exe", exitCode: 0, stdOut: "");
    }

    private static FakeCakeWorld NewSeededWorld(string rid = "win-x64")
    {
        var world = NewWorld(rid);
        SeedSmokeProjects(world);
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));
        return world;
    }

    private static void SeedSmokeProjects(FakeCakeWorld world)
    {
        var csproj = BuildSmokeCsproj("sdl2-core", "sdl2-image");
        world.WithTextFile("tests/smoke-tests/package-smoke/PackageConsumer.Smoke/PackageConsumer.Smoke.csproj", csproj);
        world.WithTextFile("tests/smoke-tests/package-smoke/Compile.NetStandard/Compile.NetStandard.csproj", csproj);
        world.WithTextFile("tests/smoke-tests/package-smoke/Publish.NativeAot/Publish.NativeAot.csproj", csproj);
        world.WithTextFile("tests/smoke-tests/package-smoke/Publish.NetFramework/Publish.NetFramework.csproj", csproj);
        world.WithTextFile("tests/smoke-tests/package-smoke/Consumer.csproj.in", csproj);
    }

    private static void SeedFeedNupkgs(FakeCakeWorld world, params (string Family, string Version)[] entries)
    {
        // Family-name-to-package-id mapping: sdl2-core → Janset.SDL2.Core; sdl2-image → Janset.SDL2.Image
        foreach (var (family, version) in entries)
        {
            var infix = ToPackageInfix(family);
            world.WithBinaryFile($"artifacts/packages/Janset.{infix}.{version}.nupkg", []);
            world.WithBinaryFile($"artifacts/packages/Janset.{infix}.Native.{version}.nupkg", []);
        }
    }

    private static string ToPackageInfix(string family) =>
        family switch
        {
            "sdl2-core" => "SDL2.Core",
            "sdl2-image" => "SDL2.Image",
            _ => family,
        };

    private static string BuildSmokeCsproj(params string[] managedPackageIdsByFamily)
    {
        var ids = managedPackageIdsByFamily.Select(f => $"Janset.{ToPackageInfix(f)}");
        var refs = string.Join(Environment.NewLine, ids.Select(id => $"    <PackageReference Include=\"{id}\" VersionOverride=\"1.0.0\" />"));
        return $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
            {refs}
              </ItemGroup>
            </Project>
            """;
    }

    private static TargetTestHost<PackageConsumerSmokeTask> CreateHost(
        FakeCakeWorld world, IDotNetRuntimeEnvironment? runtimeEnvironment = null, string framework = "net10.0")
    {
        var metadataReader = Substitute.For<IProjectMetadataReader>();
        metadataReader
            .Read(Arg.Any<FilePath>())
            .Returns(Result<EvaluatedProjectMetadata, ProjectMetadataError>.Success(
                new EvaluatedProjectMetadata([framework], framework, framework, "Authors", "LICENSE", "icon.png")));

        var rte = runtimeEnvironment ?? CreateDefaultRuntimeEnvironment();

        return new TargetTestHost<PackageConsumerSmokeTask>(world)
            .WithManifest(ManifestFixture.CreateTestManifestConfig())
            .WithServices(services =>
                {
                    services.AddData();
                    services.AddValidators();
                    services.AddPackageConsumerSmoke();
                    services.AddSingleton(Substitute.For<IPublishedConsumer>());

                    services.AddSingleton(metadataReader);
                    services.AddSingleton(rte);
                });
    }

    private static IDotNetRuntimeEnvironment CreateDefaultRuntimeEnvironment()
    {
        var runtimeEnvironment = Substitute.For<IDotNetRuntimeEnvironment>();
        runtimeEnvironment
            .ResolveAsync(Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
        return runtimeEnvironment;
    }
}
