using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.Benchmarks;

/// <summary>
/// Text into SDL and out of it. The raw calls take UTF-8 that is ready and ends with a zero, so the difference is all that a friendly form
/// adds: the conversion, or for a span the copy that puts the zero behind it.
/// </summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class TextBenchmarks
{
    private string _text = string.Empty;
    private byte[] _bytes = [];

    /// <summary>The same UTF-8 with its zero, in native memory from Setup to Cleanup.</summary>
    private nint _native;

    [Params("short", "medium", "long", "non-ASCII")]
    public string Text { get; set; } = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        _text = Text switch
        {
            "short" => new string('a', 10),
            "medium" => new string('a', 100),
            "long" => new string('a', 5000),
            _ => string.Concat(Enumerable.Repeat("ğüş € λ 🌍 ", 10)),
        };
        _bytes = Encoding.UTF8.GetBytes(_text);

        // The clipboard of a real video driver is the one of the user. A plain hint would lose against SDL_VIDEODRIVER in the environment.
        SDL_SetHintWithPriority(SDL_HINT_VIDEODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);

        if (SDL_InitSubSystem(SDL_INIT_VIDEO) != 0)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        if (!string.Equals(SDL_GetCurrentVideoDriver(), "dummy", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("SDL did not take its dummy video driver, and the cases would write to the clipboard of the user.");
        }

        var terminated = Encoding.UTF8.GetBytes(_text + '\0');
        _native = Marshal.AllocHGlobal(terminated.Length);
        Marshal.Copy(terminated, 0, _native, terminated.Length);

        // SDL keeps an error for each thread. BenchmarkDotNet runs this method and the case on the same one.
        SDL_SetClipboardText(_text);
        SDL_SetError(_text);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        SDL_QuitSubSystem(SDL_INIT_VIDEO);
        Marshal.FreeHGlobal(_native);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("in")]
    public nuint In_Raw()
    {
        unsafe
        {
            return SDL_utf8strlenPtr((byte*)_native);
        }
    }

    [Benchmark, BenchmarkCategory("in")]
    public nuint In_String() => SDL_utf8strlen(_text);

    [Benchmark, BenchmarkCategory("in")]
    public nuint In_Span() => SDL_utf8strlen(_bytes);

    [Benchmark(Baseline = true), BenchmarkCategory("optional in")]
    public int Optional_Raw()
    {
        unsafe
        {
            return SDL_SetClipboardTextPtr((byte*)_native);
        }
    }

    [Benchmark, BenchmarkCategory("optional in")]
    public int Optional_String() => SDL_SetClipboardText(_text);

    [Benchmark(Baseline = true), BenchmarkCategory("out")]
    public nint Out_Raw()
    {
        unsafe
        {
            return (nint)SDL_GetErrorPtr();
        }
    }

    [Benchmark, BenchmarkCategory("out")]
    public string Out_String() => SDL_GetError();

    [Benchmark(Baseline = true), BenchmarkCategory("out, freed")]
    public void Freed_Raw()
    {
        unsafe
        {
            SDL_free((nint)SDL_GetClipboardTextPtr());
        }
    }

    [Benchmark, BenchmarkCategory("out, freed")]
    public string Freed_String() => SDL_GetClipboardText();

    [Benchmark(Baseline = true), BenchmarkCategory("filtered log")]
    public void Log_Raw() => LogDebug(0, _native);

    [Benchmark, BenchmarkCategory("filtered log")]
    public void Log_String() => SDL_LogDebug(SDL_LogCategory.SDL_LOG_CATEGORY_APPLICATION, _text);

    /// <summary>The library keeps its own import of the log functions private.</summary>
    [DllImport("SDL2", EntryPoint = "SDL_LogDebug", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern void LogDebug(int category, nint format);
}
