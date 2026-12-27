using Build.Targets.GenerateBindings.Oracle;
using Build.Tests.Fixtures;
using Build.Tools.ClangSharp;
using Cake.Core;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class GenerationValidationTests
{
    private const string CoreGenerated = "src/SDL2.Core/Generated";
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
    public async Task GenerateBindings_Should_Report_One_Tool_Failure_Before_Reading_Headers()
    {
        var world = StartupWorld((_, _) => "", familyViews: true);
        var reader = Substitute.For<IClangSharpNativeReader>();
        reader
            .VerifyAsync("/repo", Arg.Any<ICollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidDataException("Invalid installation.")));
        var result = await GenerationExecutionTests.CreateHost(world).WithServices(services => services.AddSingleton(reader)).RunAsync();
        var refusals = world
            .ReadAllText("artifacts/binding-generation/generation-run.md")
            .Split('\n')
            .Where(line => line.StartsWith("Native declaration ", StringComparison.Ordinal));
        await Assert.That(refusals).IsEquivalentTo(["Native declaration tool verification failed: Invalid installation."], CollectionOrdering.Matching);
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(1);
        await reader.DidNotReceive().ReadAsync(Arg.Any<ClangSharpSettings>(), Arg.Any<ICollection<string>>(), Arg.Any<CancellationToken>());
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    public async Task GenerateBindings_Should_Refuse_Incompatible_Family_View_Signatures()
    {
        var world = FamilyWorld(shadow: true);
        var before = StampCheckTests.Snapshot(world).Where(file => file.StartsWith("/repo/" + CoreGenerated + "/", StringComparison.Ordinal)).ToArray();
        var result = await GenerationExecutionTests.CreateHost(world, invocation => FamilyDeclarations(invocation, conflict: true)).RunAsync();
        var errors = world
            .ReadAllText("artifacts/binding-generation/generation-run.md")
            .Split('\n')
            .Where(line => line.StartsWith("Incompatible native signature:", StringComparison.Ordinal));
        var published = world.FileExists(CoreGenerated + "/Compat/SDL_main.g.cs");
        await Assert
            .That(errors)
            .IsEquivalentTo(FamilyConflicts, CollectionOrdering.Matching)
            .Because($"generation success: {result.Success}; new neutral source published: {published}");
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(1);
        await Assert.That(StampCheckTests.Snapshot(world).Where(file => file.StartsWith("/repo/" + CoreGenerated + "/", StringComparison.Ordinal)))
            .IsEquivalentTo(before, CollectionOrdering.Matching);
    }

    [Test]
    public async Task GenerateBindings_Should_Fold_Identical_Family_View_Signatures()
    {
        var world = FamilyWorld(shadow: false);
        var result = await GenerationExecutionTests.CreateHost(world, invocation => FamilyDeclarations(invocation, conflict: false)).RunAsync();
        await Assert.That(result.Exception).IsNull();
        var source = await CSharpEvidenceLoader.LoadPathAsync(world.CakeContext, world.RepoRoot, CoreGenerated + "/Compat");
        var imports = source.Evidence.Functions
            .Where(function => function.IsNativeImportDeclaration)
            .Select(function => new FilePath(function.SourcePath).GetFilename().FullPath + "|" + function.NativeEntryPoint);
        await Assert.That(imports).IsEquivalentTo(["SDL_main.g.cs|by_value", "SDL_main.g.cs|conv", "SDL_main.g.cs|depth", "SDL_main.g.cs|dtype",
            "SDL_main.g.cs|ptype"], CollectionOrdering.Matching);
        await Assert.That(world.ReadAllText(CoreGenerated + "/Compat/SDL_main.g.cs"))
            .IsEqualTo(Imports(["by_value", "conv", "depth", "dtype", "ptype"]));
    }

    [Test]
    [Arguments("Clang parse failed: invalid syntax")]
    [Arguments("Clang declaration visit interrupted.")]
    [Arguments("")]
    public async Task GenerateBindings_Should_Refuse_When_View_Evidence_Is_Incomplete(string failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        var world = StartupWorld((output, _) => output.Contains("/Platforms/", StringComparison.Ordinal) ? null : "");
        var host = GenerationExecutionTests.CreateHost(world, invocation =>
            failure.Length != 0 && IsDesktop(invocation) ? throw new InvalidDataException(failure) : []);
        var result = await host.RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md");
        var refusals = report.Split('\n').Where(line => line.StartsWith("Native declaration read failed:", StringComparison.Ordinal));
        const string header = "SDL_main.h";
        string[] expected = failure.Length == 0 ? [] : [$"Native declaration read failed: sdl2-core Compat WindowsDesktop {header}: {failure}",
            $"Native declaration read failed: sdl2-core Modern WindowsDesktop {header}: {failure}"];
        await Assert.That(refusals).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(result.Success).IsEqualTo(failure.Length == 0);

        if (failure.Length == 0)
        {
            await Assert.That(report).Contains("Native declarations: sdl2-core Compat WindowsDesktop SDL_main.h; read 0; emitted 0");
        }
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GenerateBindings_Should_Refuse_When_Reader_And_Raw_View_Disagree(bool droppedLinkage)
    {
        const string symbol = "SDL_ViewOnly";
        var world = StartupWorld((output, _) =>
        {
            var emitted = droppedLinkage && output.Contains("/WindowsDesktop/", StringComparison.Ordinal) ? Imports([symbol]) : null;
            return output.Contains("/Platforms/", StringComparison.Ordinal) ? emitted : "";
        });
        var host = GenerationExecutionTests.CreateHost(world, invocation =>
            !droppedLinkage && IsDesktop(invocation) ? [new NativeDeclaration(symbol, symbol, "SDL_main.h", 1, [])] : []);
        var result = await host.RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md");
        var refusals = report.Split('\n').Where(line => line.StartsWith("Unreconciled native declaration:", StringComparison.Ordinal));
        await Assert.That(refusals).IsEquivalentTo([
            "Unreconciled native declaration: sdl2-core Compat WindowsDesktop SDL_main.h: SDL_ViewOnly / SDL_ViewOnly",
            "Unreconciled native declaration: sdl2-core Modern WindowsDesktop SDL_main.h: SDL_ViewOnly / SDL_ViewOnly",
        ], CollectionOrdering.Matching);
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(droppedLinkage ? 1 : 4);
        await Assert.That(world.ReadAllText(CoreGenerated + "/.generated-stamp")).IsEqualTo("previous stamp");
    }

    [Test]
    [Arguments("return type", "Long", "Int vs Long")]
    [Arguments("return pointer depth", "1", "Int vs return pointer depth: 1")]
    public async Task GenerateBindings_Should_Compare_Earlier_And_Later_Platform_Views(string laterComponent, string laterValue, string detail)
    {
        var world = StartupWorld((output, _) => output.Contains("/WindowsDesktop/", StringComparison.Ordinal)
            || output.Contains("/WinRT/", StringComparison.Ordinal) ? Imports(["SDL_ViewOnly"]) : "");
        var host = GenerationExecutionTests.CreateHost(world, invocation =>
        {
            var winrt = invocation.Defines.Contains("__WINRT__=1", StringComparer.Ordinal);
            var type = winrt ? laterValue : "Int";
            var component = winrt ? laterComponent : "return type";
            return winrt || IsDesktop(invocation)
                ? [new NativeDeclaration("SDL_ViewOnly", "SDL_ViewOnly", "SDL_main.h", 1, [new NativeSignaturePart(component, type)])]
                : [];
        });
        var result = await host.RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md");
        var errors = report.Split('\n').Where(line => line.StartsWith("Incompatible native signature:", StringComparison.Ordinal));
        await Assert.That(errors).IsEquivalentTo([
            $"Incompatible native signature: sdl2-core SDL_ViewOnly Compat: SDL_main.h:1 (WindowsDesktop) vs SDL_main.h:1 (WinRT); return type: {detail}",
            $"Incompatible native signature: sdl2-core SDL_ViewOnly Modern: SDL_main.h:1 (WindowsDesktop) vs SDL_main.h:1 (WinRT); return type: {detail}",
        ], CollectionOrdering.Matching);
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0).IsEqualTo(1);
        await Assert.That(world.ReadAllText(CoreGenerated + "/.generated-stamp")).IsEqualTo("previous stamp");
    }

    private static FakeCakeWorld FamilyWorld(bool shadow) => StartupWorld((output, _) => Imports(output.Split('/')[^2] switch
    {
        "Compat" or "Modern" when output.EndsWith("SDL_main.g.cs", StringComparison.Ordinal) => ["by_value", "conv", "depth", "dtype", "ptype"],
        "Compat" or "Modern" when shadow => ["SDL_ByValue"],
        "WindowsDesktop" when output.EndsWith("SDL_system.g.cs", StringComparison.Ordinal) && shadow => ["conv", "depth", "dtype", "ptype"],
        "WindowsDesktop" when output.EndsWith("SDL_system.g.cs", StringComparison.Ordinal) => ["by_value", "conv", "depth", "dtype", "ptype"],
        _ => [],
    }), familyViews: true);

    private static string Imports(string[] names) =>
        "using System.Runtime.InteropServices;\nnamespace SDL2;\npublic static partial class SDL\n{\n" +
        string.Concat(names.Select(name => name == "SDL_ByValue"
            ? "    [DllImport(\"SDL2\", EntryPoint = \"by_value\")] public static extern int SDL_ByValue();\n"
            : $"    [DllImport(\"SDL2\")] public static extern int {name}();\n")) + "}\n";

    private static bool IsDesktop(ClangSharpSettings invocation) => invocation.Defines.Contains("__WINDOWS__=1", StringComparer.Ordinal)
        && invocation.Defines.Contains("SDL_VIDEO_DRIVER_WINDOWS=1", StringComparer.Ordinal)
        && !invocation.Defines.Contains("__GDK__=1", StringComparer.Ordinal);

    private static IReadOnlyList<NativeDeclaration> FamilyDeclarations(ClangSharpSettings invocation, bool conflict)
    {
        var header = invocation.File.GetFilename().FullPath;
        var other = header == "SDL_system.h";

        if (invocation.Defines.Count > 0 && (!other || !IsDesktop(invocation)))
        {
            return [];
        }

        var different = conflict && invocation.Defines.Count > 0;
        NativeDeclaration Row(string name, uint line, string component, string first, string second) =>
            new(name == "SDL_ByValue" ? "by_value" : name, name, header, line, [new NativeSignaturePart(component, different ? second : first)]);

        var payload = Row(other && conflict ? "SDL_ByValue" : "by_value", 1, "parameter 1 field 1 type", "Int", "Float");

        if (other && invocation.Defines.Count == 0)
        {
            return conflict ? [payload] : [];
        }

        return [payload,
            Row("conv", 2, "parameter 1 callback convention", "C", "X86StdCall"), Row("depth", 3, "parameter 1 pointer depth", "1", "2"),
            Row("dtype", 4, "return type", "Int", "Long"), Row("ptype", 5, "parameter 1 type", "Int", "Long")];
    }

    private static readonly string[] FamilyConflicts =
    [
        "Incompatible native signature: sdl2-core by_value Compat: SDL_main.h:1 (neutral) vs SDL_system.h:1 (WindowsDesktop); parameter 1 field 1 type: Int vs Float",
        "Incompatible native signature: sdl2-core by_value Modern: SDL_main.h:1 (neutral) vs SDL_system.h:1 (WindowsDesktop); parameter 1 field 1 type: Int vs Float",
        "Incompatible native signature: sdl2-core conv Compat: SDL_main.h:2 (neutral) vs SDL_system.h:2 (WindowsDesktop); parameter 1 callback convention: C vs X86StdCall",
        "Incompatible native signature: sdl2-core conv Modern: SDL_main.h:2 (neutral) vs SDL_system.h:2 (WindowsDesktop); parameter 1 callback convention: C vs X86StdCall",
        "Incompatible native signature: sdl2-core depth Compat: SDL_main.h:3 (neutral) vs SDL_system.h:3 (WindowsDesktop); parameter 1 pointer depth: 1 vs 2",
        "Incompatible native signature: sdl2-core depth Modern: SDL_main.h:3 (neutral) vs SDL_system.h:3 (WindowsDesktop); parameter 1 pointer depth: 1 vs 2",
        "Incompatible native signature: sdl2-core dtype Compat: SDL_main.h:4 (neutral) vs SDL_system.h:4 (WindowsDesktop); return type: Int vs Long",
        "Incompatible native signature: sdl2-core dtype Modern: SDL_main.h:4 (neutral) vs SDL_system.h:4 (WindowsDesktop); return type: Int vs Long",
        "Incompatible native signature: sdl2-core ptype Compat: SDL_main.h:5 (neutral) vs SDL_system.h:5 (WindowsDesktop); parameter 1 type: Int vs Long",
        "Incompatible native signature: sdl2-core ptype Modern: SDL_main.h:5 (neutral) vs SDL_system.h:5 (WindowsDesktop); parameter 1 type: Int vs Long",
    ];

    [Test]
    public async Task ExcludedFunctions_Should_Refuse_Emitted_Native_Symbols()
    {
        var world = StartupWorld((output, _) => output.Contains("/Platforms/", StringComparison.Ordinal) ? "" : IgnoredExclusions);
        var host = GenerationExecutionTests.CreateHost(world, invocation => invocation.Output.GetDirectory().GetDirectoryName() switch
        {
            "Compat" => [new("SDL_SetMainReady", "SDL_main", "SDL_main.h", 1, []), new("SDL_main", "SDL_main", "SDL_main.h", 2, [])],
            "Modern" => [new("SDL_main", "Alias", "SDL_main.h", 1, [])],
            _ => [],
        });
        var result = await host.RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md").Split('\n');
        await Assert.That(report.Where(line => line.StartsWith("Excluded function:", StringComparison.Ordinal)))
            .IsEquivalentTo(ExclusionDiagnostics, CollectionOrdering.Matching);
        await Assert.That(report.Where(line => line.StartsWith("Unreconciled native declaration:", StringComparison.Ordinal))).IsEmpty();
        await Assert.That(result.Exception is CakeException cake ? cake.ExitCode : 0)
            .IsEqualTo(1)
            .Because($"new source published: {world.FileExists(CoreGenerated + "/Compat/SDL_main.g.cs")}");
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
            var names = StartupNames(output.Split('/')[^2]);
            var declarations = names
                .Except(arguments.Skip(Array.IndexOf(arguments, "--exclude") + 1), StringComparer.Ordinal)
                .Select(name => $"[DllImport(\"SDL2\")] public static extern int {name}();");
            return "using System.Runtime.InteropServices;\nnamespace SDL2; public static partial class SDL { " + string.Join(' ', declarations) + " }";
        });
        var host = GenerationExecutionTests.CreateHost(world, invocation => [.. StartupNames(invocation.Output.GetDirectory().GetDirectoryName())
            .Except(invocation.Exclusions, StringComparer.Ordinal)
            .Select(name => new NativeDeclaration(name, name, "SDL_main.h", 1, []))]);
        var result = await host.RunAsync();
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

    private static string[] StartupNames(string view) => view switch
    {
        "Compat" or "Modern" => ["SDL_main", "SDL_SetMainReady", "SDL_DYNAPI_entry"],
        "WindowsDesktop" => ["SDL_RegisterApp", "SDL_UnregisterApp"],
        "GDK" => ["SDL_RegisterApp", "SDL_UnregisterApp", "SDL_GDKRunApp", "SDL_GDKSuspendComplete"],
        "IOS" => ["SDL_UIKitRunApp"],
        "WinRT" => ["SDL_WinRTRunApp"],
        _ => [],
    };

    private static FakeCakeWorld StartupWorld(Func<string, string[], string?> emit, bool overlappingRequiredFunctions = false, bool familyViews = false)
    {
        var manifest = ManifestFixture.RealManifest;
        var profile = manifest.CoreLibrary.BindingGeneration;
        var startup = profile with
        {
            HeaderSet = profile.HeaderSet! with
            {
                Headers = [.. profile.HeaderSet.Headers.Where(header => header.Name == "SDL_main.h" || (familyViews && header.Name == "SDL_system.h"))],
            },
            ExcludedFunctions = GenerationScenarioData.StartupExclusions,
            RequiredSurfaceHeader = null,
            RequiredFunctions = overlappingRequiredFunctions
                ? [BindingGenerationFixture.RequiredFunction("SDL_main"), BindingGenerationFixture.RequiredFunction("SDL_GDKRunApp")] : [],
            Dynapi = null,
            PreformattedFunctions = [],
        };
        var world = FakeCakeWorld.CreateLinux()
            .WithGeneration()
            .WithScope("sdl2-core")
            .WithManifestObject(manifest with { LibraryManifests = manifest.LibraryManifests.SetItem(0, manifest.CoreLibrary with { BindingGeneration = startup }) })
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_main.h", GenerationScenarioData.StartupHeader)
            .WithTextFile(CoreGenerated + "/Compat/old.g.cs", "previous source")
            .WithTextFile(CoreGenerated + "/.generated-stamp", "previous stamp")
            .WithToolPath("/usr/bin/dotnet")
            .WithProcessResult("dotnet", 0, "");

        if (familyViews)
        {
            world.WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_system.h", "");
        }

        world.CakeContext.ProcessRunner.When(runner => runner.Start(Arg.Any<FilePath>(), Arg.Any<ProcessSettings>())).Do(call =>
        {
            var args = call.Arg<ProcessSettings>().Arguments.Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), false).Single()).ToArray();
            var output = args[Array.IndexOf(args, "--output") + 1];

            if (emit(output, args) is { } source)
            {
                world.WithTextFile(output, source);
            }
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
        var root = "src/SDL2.Core/Generated";
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(manifest)
            .WithGeneration()
            .WithScope("sdl2-core")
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
        world.WithTextFile(
            "vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_main.h",
            "extern DECLSPEC int SDLCALL SDL_main(int argc);\nextern DECLSPEC int SDLCALL SDL_DYNAPI_entry(int version);");
        var host = GenerationExecutionTests.CreateHost(world, _ => extraImport
            ? [new("SDL_Init", "SDL_Init", "SDL_main.h", 1, []), new("SDL_Extra", "SDL_Extra", "SDL_main.h", 2, [])]
            : []);
        var result = await host.RunAsync();
        var report = world.ReadAllText("artifacts/binding-generation/generation-run.md");
        await Assert.That(report.Split('\n').Where(line => line.StartsWith("Unreconciled native declaration:", StringComparison.Ordinal))).IsEmpty();

        if (extraImport)
        {
            await Assert.That(result.Success).IsFalse().Because($"required surface published: {world.FileExists(root + "/Compat/SDL_required.g.cs")}");
            await Assert.That(result.Exception).IsTypeOf<CakeException>();
            await Assert.That(result.Exception!.Message).IsEqualTo("Binding generation failed; see artifacts/binding-generation/generation-run.md.");
            await Assert.That(world.ReadAllText(root + "/sentinel.g.cs")).IsEqualTo("previous bytes");
            await Assert.That(world.FileExists(root + "/Compat/SDL_required.g.cs")).IsFalse();
        }
        else
        {
            await Assert.That(result.Exception).IsNull().Because(report);
            await Assert.That(world.ReadAllText(root + "/Compat/SDL_required.g.cs"))
                .Contains("public static extern int SDL_Init([NativeTypeName(\"Uint32\")] uint flags);");
            await Assert.That(world.ReadAllText(root + "/Modern/SDL_required.g.cs")).Contains("[LibraryImport(\"SDL2\"");
            await Assert.That(world.FileExists(root + "/Public/SDL.g.cs")).IsFalse();
        }

        await Assert.That(report)
            .Contains(extraImport ? "Validator dynapi-coherence: sdl2-core; errors: 1; warnings: 0" : "Validator dynapi-coherence: sdl2-core; errors: 0; warnings: 0");
        await Assert.That(world.ProcessInvocations.Count).IsEqualTo(2);
    }
}
