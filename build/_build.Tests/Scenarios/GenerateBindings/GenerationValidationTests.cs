using Build.Targets.GenerateBindings.Oracle;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class GenerationValidationTests
{
    private const string CoreGenerated = "spikes/binding-generators/clangsharp/src/Janset.SDL2.Core/Generated";
    private const string IgnoredExclusions = """
        using System.Runtime.InteropServices;
        namespace SDL2;
        public static partial class SDL
        {
        #if NET5_0_OR_GREATER
            [DllImport("SDL2", EntryPoint = "SDL_main")]
            private static extern int Alias();
            public static int SDL_GDKRunApp() => Alias();
        #else
            [DllImport("SDL2", EntryPoint = "SDL_SetMainReady")]
            private static extern void SDL_main(int argc);
            [DllImport("SDL2")]
            public static extern int SDL_main();
        #endif
        }
        """;
    private static readonly string[] ExclusionDiagnostics =
    [
        "Excluded function: sdl2-core Compat SDL_main.g.cs; native: SDL_SetMainReady; managed: SDL_main",
        "Excluded function: sdl2-core Compat SDL_main.g.cs; native: SDL_main; managed: SDL_main",
        "Excluded function: sdl2-core Modern SDL_main.g.cs; native: SDL_GDKRunApp; managed: SDL_GDKRunApp",
        "Excluded function: sdl2-core Modern SDL_main.g.cs; native: SDL_main; managed: Alias",
    ];
    private static readonly string[] StartupImports =
    [
        "Compat/Platforms/GDK/SDL_main.g.cs|SDL_GDKSuspendComplete",
        "Compat/Platforms/WindowsDesktop/SDL_main.g.cs|SDL_RegisterApp",
        "Compat/Platforms/WindowsDesktop/SDL_main.g.cs|SDL_UnregisterApp",
        "Compat/SDL_main.g.cs|SDL_SetMainReady",
        "Modern/Platforms/GDK/SDL_main.g.cs|SDL_GDKSuspendComplete",
        "Modern/Platforms/WindowsDesktop/SDL_main.g.cs|SDL_RegisterApp",
        "Modern/Platforms/WindowsDesktop/SDL_main.g.cs|SDL_UnregisterApp",
        "Modern/SDL_main.g.cs|SDL_SetMainReady",
    ];

    [Test]
    public async Task ExcludedFunctions_Should_Refuse_Emitted_Native_Symbols()
    {
        var world = StartupWorld((output, _) => output.Contains("/Platforms/", StringComparison.Ordinal) ? "" : IgnoredExclusions);
        var result = await GenerationExecutionTests.CreateHost(world).RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md").Split('\n');
        await Assert.That(report.Where(line => line.StartsWith("Excluded function:", StringComparison.Ordinal)))
            .IsEquivalentTo(ExclusionDiagnostics, CollectionOrdering.Matching);
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(1);
        var files = StampCheckTests.Snapshot(world).Where(file => file.StartsWith("/repo/" + CoreGenerated + "/", StringComparison.Ordinal));
        await Assert.That(files).IsEquivalentTo(
            ["/repo/" + CoreGenerated + "/.generated-stamp|previous stamp", "/repo/" + CoreGenerated + "/Compat/old.g.cs|previous source"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("Compat", GenerationScenarioData.FrameworkImport,
        "Excluded function: sdl2-core Compat Platforms/GDK/SDL_main.g.cs; native: SDL_main; managed: FrameworkAlias")]
    [Arguments("Compat", GenerationScenarioData.ConstantEntryPoint,
        "Unreadable entry point: sdl2-core Compat Platforms/GDK/SDL_main.g.cs; managed: ConstantAlias; expression: Startup")]
    [Arguments("Compat", GenerationScenarioData.AliasedDllImport,
        "Unclassified native declaration: sdl2-core Compat Platforms/GDK/SDL_main.g.cs; managed: CompatStartup")]
    [Arguments("Modern", GenerationScenarioData.AliasedLibraryImport,
        "Unclassified native declaration: sdl2-core Modern Platforms/GDK/SDL_main.g.cs; managed: ModernStartup")]
    public async Task ExcludedFunctions_Should_Refuse_Unchecked_Imports_In_A_Platform_View(string backend, string source, string diagnostic)
    {
        var world = StartupWorld((output, _) => output.Contains($"/{backend}/Platforms/GDK/", StringComparison.Ordinal) ? source : "");
        var before = StampCheckTests.Snapshot(world).Where(file => file.StartsWith("/repo/" + CoreGenerated + "/", StringComparison.Ordinal)).ToArray();
        var result = await GenerationExecutionTests.CreateHost(world).RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md").Split('\n');
        var errors = report.Where(line => line.StartsWith("Excluded function:", StringComparison.Ordinal)
            || line.StartsWith("Unreadable entry point:", StringComparison.Ordinal)
            || line.StartsWith("Unclassified native declaration:", StringComparison.Ordinal));
        await Assert.That(errors).IsEquivalentTo([diagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(1);
        var after = StampCheckTests.Snapshot(world).Where(file => file.StartsWith("/repo/" + CoreGenerated + "/", StringComparison.Ordinal));
        await Assert.That(after).IsEquivalentTo(before, CollectionOrdering.Matching);
    }

    [Test]
    public async Task GenerateBindings_Should_Emit_Only_Approved_Startup_Imports()
    {
        var world = StartupWorld((output, arguments) =>
        {
            string[] names = output.Split('/')[^2] switch
            {
                "Compat" or "Modern" => ["SDL_main", "SDL_SetMainReady", "SDL_DYNAPI_entry"],
                "WindowsDesktop" => ["SDL_RegisterApp", "SDL_UnregisterApp"],
                "GDK" => ["SDL_RegisterApp", "SDL_UnregisterApp", "SDL_GDKRunApp", "SDL_GDKSuspendComplete"],
                "IOS" => ["SDL_UIKitRunApp"],
                "WinRT" => ["SDL_WinRTRunApp"],
                _ => [],
            };
            var declarations = names
                .Except(arguments.Skip(Array.IndexOf(arguments, "--exclude") + 1), StringComparer.Ordinal)
                .Select(name => $"[DllImport(\"SDL2\")] public static extern int {name}();");
            return "using System.Runtime.InteropServices;\nnamespace SDL2; public static partial class SDL { " + string.Join(' ', declarations) + " }";
        });
        var result = await GenerationExecutionTests.CreateHost(world).RunAsync();
        await Assert.That(result.Exception).IsNull().Because(world.ReadAllText("artifacts/binding-generation/generation-run.md"));

        var source = await CSharpEvidenceLoader.LoadPathAsync(world.CakeContext, world.RepoRoot, CoreGenerated);
        var imports = source.Evidence.Functions
            .Where(function => function.IsNativeImportDeclaration)
            .Select(function => function.SourcePath[("/repo/" + CoreGenerated + "/").Length..] + "|" + function.NativeEntryPoint);
        await Assert.That(imports).IsEquivalentTo(StartupImports, CollectionOrdering.Matching);
    }

    [Test]
    public async Task GenerateBindings_Should_Refuse_Required_And_Excluded_Functions_Before_Parsing()
    {
        var world = StartupWorld((_, _) => "", overlappingRequiredFunctions: true);
        var result = await GenerationExecutionTests.CreateHost(world).RunAsync();
        await Assert.That(result.Exception?.Message).IsEqualTo(
            "library_manifests[SDL2].binding_generation lists 'SDL_GDKRunApp' as both required and excluded.\n" +
            "library_manifests[SDL2].binding_generation lists 'SDL_main' as both required and excluded.");
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    private static FakeCakeWorld StartupWorld(Func<string, string[], string> emit, bool overlappingRequiredFunctions = false)
    {
        var manifest = ManifestFixture.RealManifest;
        var profile = manifest.CoreLibrary.BindingGeneration;
        var startup = profile with
        {
            HeaderSet = profile.HeaderSet! with { Headers = [.. profile.HeaderSet.Headers.Where(header => header.Name == "SDL_main.h")] },
            ExcludedFunctions = GenerationScenarioData.StartupExclusions,
            RequiredSurfaceHeader = null,
            RequiredFunctions = overlappingRequiredFunctions
                ? [BindingGenerationFixture.RequiredFunction("SDL_main"), BindingGenerationFixture.RequiredFunction("SDL_GDKRunApp")] : [],
            Dynapi = null,
            PreformattedFunctions = [],
        };
        var world = FakeCakeWorld.CreateLinux()
            .WithGeneration(platformHeaderShims: true)
            .WithScope("sdl2-core")
            .WithManifestObject(manifest with { LibraryManifests = manifest.LibraryManifests.SetItem(0, manifest.CoreLibrary with { BindingGeneration = startup }) })
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_main.h", "")
            .WithTextFile(CoreGenerated + "/Compat/old.g.cs", "previous source")
            .WithTextFile(CoreGenerated + "/.generated-stamp", "previous stamp")
            .WithToolPath("/usr/bin/dotnet")
            .WithProcessResult("dotnet", 0, "");
        world.CakeContext.ProcessRunner.When(runner => runner.Start(Arg.Any<FilePath>(), Arg.Any<ProcessSettings>())).Do(call =>
        {
            var args = call.Arg<ProcessSettings>().Arguments.Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), false).Single()).ToArray();
            var output = args[Array.IndexOf(args, "--output") + 1];
            world.WithTextFile(output, emit(output, args));
        });
        GeneratedStampWorld.SeedInputs(world);
        return world;
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RunAsync_Should_Emit_Required_Surface_And_Validate_Dynapi_Before_Publication(bool extraImport)
    {
        var manifest = ManifestFixture.RealManifest;
        manifest = manifest with
        {
            LibraryManifests = [.. manifest.LibraryManifests.Select(library => library.Name == "SDL2" ? library with
            {
                BindingGeneration = library.BindingGeneration with
                {
                    HeaderSet = library.BindingGeneration.HeaderSet! with
                    {
                        Headers = [.. library.BindingGeneration.HeaderSet.Headers.Where(header => header.Name == "SDL_main.h")],
                    },
                    PlatformSensitiveHeaders = [],
                    PreformattedFunctions = [],
                },
            } : library)],
        };
        var root = "spikes/binding-generators/clangsharp/src/Janset.SDL2.Core/Generated";
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(manifest)
            .WithGeneration()
            .WithScope("sdl2-core")
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_main.h", "")
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL.h", FixtureLoader.Load("BindingGeneration/Generation/coherence-header.txt"))
            .WithTextFile("vcpkg_installed/vcpkg/blds/sdl2/src/version/src/dynapi/SDL2.exports", FixtureLoader.Load("BindingGeneration/Oracle/coherence.exports"))
            .WithTextFile(root + "/sentinel.g.cs", "previous bytes")
            .WithToolPath("/usr/bin/dotnet")
            .WithProcessResult("dotnet", 0, "");
        world.CakeContext.ProcessRunner.When(runner => runner.Start(Arg.Any<FilePath>(), Arg.Any<ProcessSettings>())).Do(call =>
        {
            var settings = call.Arg<ProcessSettings>();
            var args = settings.Arguments
                .Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), false).Single())
                .ToArray();
            world.WithTextFile(args[Array.IndexOf(args, "--output") + 1], extraImport ? FixtureLoader.Load("BindingGeneration/Oracle/coherence.cs.txt") : "");
        });
        GeneratedStampWorld.SeedInputs(world);
        var result = await GenerationExecutionTests.CreateHost(world).RunAsync();

        if (extraImport)
        {
            await Assert.That(result.Success).IsFalse();
            await Assert.That(result.Exception).IsTypeOf<CakeException>();
            await Assert.That(result.Exception!.Message).IsEqualTo("Binding generation failed; see artifacts/binding-generation/generation-run.md.");
            await Assert.That(world.ReadAllText(root + "/sentinel.g.cs")).IsEqualTo("previous bytes");
            await Assert.That(world.FileExists(root + "/Compat/SDL_required.g.cs")).IsFalse();
        }
        else
        {
            await Assert.That(result.Exception).IsNull();
            await Assert.That(world.ReadAllText(root + "/Compat/SDL_required.g.cs"))
                .Contains("public static extern int SDL_Init([NativeTypeName(\"Uint32\")] uint flags);");
            await Assert.That(world.ReadAllText(root + "/Modern/SDL_required.g.cs")).Contains("[LibraryImport(\"SDL2\"");
            await Assert.That(world.FileExists(root + "/Public/SDL.g.cs")).IsFalse();
        }

        await Assert.That(world.ReadAllText("artifacts/binding-generation/generation-run.md"))
            .Contains(extraImport ? "Validator dynapi-coherence: sdl2-core; errors: 1; warnings: 0" : "Validator dynapi-coherence: sdl2-core; errors: 0; warnings: 0");
        await Assert.That(world.ProcessInvocations.Count).IsEqualTo(2);
    }
}
