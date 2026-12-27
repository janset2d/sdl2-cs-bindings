using System.Collections.Immutable;

namespace Build.Tests.Fixtures;

internal static class GenerationScenarioData
{
    public static readonly string[] RequiredFunctionNames = ["SDL_Init", "SDL_Quit", "SDL_WasInit"];
    public static readonly string[] RequiredConstantNames = ["SDL_INIT_TIMER", "SDL_INIT_VIDEO", "SDL_INIT_EVERYTHING"];
    public static readonly ImmutableHashSet<string> StartupExclusions =
        [with(StringComparer.Ordinal), "SDL_main", "SDL_WinRTRunApp", "SDL_UIKitRunApp", "SDL_GDKRunApp", "SDL_DYNAPI_entry"];

    /// <summary>A header that declares what the family excludes, because an exclusion of nothing stops the generation.</summary>
    public static readonly string StartupHeader = string.Join('\n', StartupExclusions.Select(name => $"extern DECLSPEC int SDLCALL {name}(int argc);"));

    public const string MacroWarning = "Warning (Line 86, Column 9): Function like macro definition records are not supported: 'SDL_MACRO'. Generated bindings may be incomplete.";
    public const string BuiltinWarning = "warning: undefining builtin macro [-Wbuiltin-macro-redefined]";
    public const string UnknownWarning = "warning: something else happened [-Wexample]";
    public const string Fatal = "fatal error: parse failed";
    public const string UnresolvedMacroWarning = "Warning (Line 692, Column 12 in <header>): Macro definition 'SDL_Colour' " +
        "could not be resolved to a supported expression. Generated bindings may be incomplete.";
    public const string DeprecatedOptionWarning = "Warning: Option '--methodClassName' is deprecated and will be removed in a future release. Use '--method-class-name' instead.";
    public const string FrameworkImport = """
        #if NETFRAMEWORK
        using System.Runtime.InteropServices;
        namespace SDL2;
        public static partial class SDL
        {
            [DllImport("SDL2", EntryPoint = "SDL_main")]
            private static extern int FrameworkAlias();
        }
        #endif
        """;
    public const string ConstantEntryPoint = """
        using System.Runtime.InteropServices;
        namespace SDL2;
        public static partial class SDL
        {
            private const string Startup = "SDL_main";
            [DllImport("SDL2", EntryPoint = Startup)]
            private static extern int ConstantAlias();
        }
        """;
    public const string AliasedDllImport = """
        using NativeImport = System.Runtime.InteropServices.DllImportAttribute;
        namespace SDL2;
        public static partial class SDL
        {
            [NativeImport("SDL2", EntryPoint = "SDL_main")]
            private static extern int CompatStartup();
        }
        """;
    public const string AliasedLibraryImport = """
        using NativeImport = System.Runtime.InteropServices.LibraryImportAttribute;
        namespace SDL2;
        public static partial class SDL
        {
            [NativeImport("SDL2", EntryPoint = "SDL_main")]
            private static partial int ModernStartup();
        }
        """;

    public static void SeedFrameworkSymbols(FakeCakeWorld world)
    {
        foreach (var library in ManifestFixture.RealManifest.LibraryManifests)
        {
            var project = world.RepoRoot.CombineWithFilePath(library.BindingGeneration.GenerationProject).FullPath;
            var command = $"msbuild {project} -nologo -p:Configuration=Release";
            world.WithProcessResult("dotnet", $"{command} -getProperty:TargetFrameworks", 0, "netstandard2.0;net472;net10.0;net11.0");
            const string target = "-t:AddImplicitDefineConstants -getProperty:DefineConstants -p:TargetFramework=";
            world.WithProcessResult("dotnet", $"{command} {target}netstandard2.0", 0, "NETSTANDARD;NETSTANDARD2_0");
            world.WithProcessResult("dotnet", $"{command} {target}net472", 0, "NETFRAMEWORK;NET472");
            world.WithProcessResult("dotnet", $"{command} {target}net10.0", 0, "NET;NET10_0;NET5_0_OR_GREATER");
            world.WithProcessResult("dotnet", $"{command} {target}net11.0", 0, "NET;NET11_0;NET5_0_OR_GREATER");
        }
    }
}
