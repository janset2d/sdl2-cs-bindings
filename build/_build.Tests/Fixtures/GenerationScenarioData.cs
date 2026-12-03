using System.Collections.Immutable;

namespace Build.Tests.Fixtures;

internal static class GenerationScenarioData
{
    public static readonly string[] RequiredFunctionNames = ["SDL_Init", "SDL_Quit", "SDL_WasInit"];
    public static readonly string[] RequiredConstantNames = ["SDL_INIT_TIMER", "SDL_INIT_VIDEO", "SDL_INIT_EVERYTHING"];
    public static readonly ImmutableHashSet<string> StartupExclusions =
        [with(StringComparer.Ordinal), "SDL_main", "SDL_WinRTRunApp", "SDL_UIKitRunApp", "SDL_GDKRunApp", "SDL_DYNAPI_entry"];
    public const string MacroWarning = "Warning (Line 86, Column 9): Function like macro definition records are not supported: 'SDL_MACRO'. Generated bindings may be incomplete.";
    public const string BuiltinWarning = "warning: undefining builtin macro [-Wbuiltin-macro-redefined]";
    public const string UnknownWarning = "warning: something else happened [-Wexample]";
    public const string Fatal = "fatal error: parse failed";
    public const string UnresolvedMacroWarning = "Warning (Line 692, Column 12 in <header>): Macro definition 'SDL_Colour' " +
        "could not be resolved to a supported expression. Generated bindings may be incomplete.";
    public const string DeprecatedOptionWarning = "Warning: Option '--methodClassName' is deprecated and will be removed in a future release. Use '--method-class-name' instead.";
}
