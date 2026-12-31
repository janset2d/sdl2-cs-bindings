using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Janset.SDL2.ApiSnapshot;

public sealed class NamedGroupConsumerTests
{
    private const string Consumer = """
        using Janset.SDL2;
        using Janset.SDL2.Ttf;
        using static Janset.SDL2.SDL;
        using static Janset.SDL2.Ttf.SDL_ttf;

        public static class Consumer
        {
            public static bool Run(TTF_Font font)
            {
                SDL_Init(0);
                SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO);
                SDL_InitSubSystem(SDL_INIT_TIMER);
                SDL_QuitSubSystem(SDL_WasInit(SDL_INIT_EVERYTHING));
                var buttons = SDL_GetMouseState(out var x, out var y);
                var motion = new SDL_MouseMotionEvent { state = SDL_BUTTON(SDL_BUTTON_LEFT) };
                var direction = new SDL_HapticDirection { type = SDL_HAPTIC_CARTESIAN };
                TTF_SetFontStyle(font, TTF_STYLE_BOLD | TTF_STYLE_ITALIC);
                TTF_SetFontHinting(font, TTF_HINTING_LIGHT);
                TTF_SetFontWrappedAlign(font, TTF_WRAPPED_ALIGN_CENTER);
                return (buttons & SDL_BUTTON_LMASK) != 0 && motion.state == SDL_BUTTON_LMASK
                    && direction.type == SDL_HAPTIC_CARTESIAN && TTF_GetFontStyle(font) != 0
                    && TTF_GetFontHinting(font) == TTF_HINTING_LIGHT && TTF_GetFontWrappedAlign(font) == TTF_WRAPPED_ALIGN_CENTER;
            }
        }
        """;

    public static IEnumerable<string> Frameworks() => ApiSnapshotAssets.Embedded().Select(asset => asset.TargetFramework).Distinct(StringComparer.Ordinal);

    /// <summary>Outside modern .NET the SDK compiles a consumer as C# 7.3.</summary>
    [Test]
    [MethodDataSource(nameof(Frameworks))]
    public async Task NamedGroups_Should_Compile_Existing_Calls(string framework, CancellationToken ct)
    {
        var modern = ApiSnapshotAssets.FrameworkOf("Core", framework).StartsWith(".NETCoreApp", StringComparison.Ordinal);
        var language = modern ? LanguageVersion.Latest : LanguageVersion.CSharp7_3;

        await Assert.That(Errors([Consumer], language, OutputKind.DynamicallyLinkedLibrary, framework, ct)).IsEmpty();
    }

    /// <summary>Compiles the program of a user against the assemblies of all families.</summary>
    internal static IEnumerable<Diagnostic> Errors(IEnumerable<string> sources, LanguageVersion language, OutputKind kind, string framework, CancellationToken ct)
    {
        var trees = sources.Select(source => CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(language), cancellationToken: ct));
        var runtime = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        string[] references =
        [
            typeof(object).Assembly.Location, Path.Combine(runtime, "System.Runtime.dll"), Path.Combine(runtime, "netstandard.dll"),
            Path.Combine(runtime, "mscorlib.dll"), Path.Combine(runtime, "System.Console.dll"),
            .. ApiSnapshotAssets.Embedded().Where(asset => asset.TargetFramework == framework).Select(asset => ApiSnapshotAssets.PathOf(asset.Family, framework))
        ];
        var compilation = CSharpCompilation.Create("Consumer", trees, references.Select(path => MetadataReference.CreateFromFile(path)), new CSharpCompilationOptions(kind));

        return compilation.GetDiagnostics(ct).Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }
}
