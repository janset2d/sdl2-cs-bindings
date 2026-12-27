using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.Benchmarks;

/// <summary>Text into SDL and out of it. The raw calls take UTF-8 that is ready, so the difference is all that a friendly form adds.</summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public unsafe class TextBenchmarks
{
    private string _text = string.Empty;
    private byte[] _bytes = [];
    private byte* _pointer;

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
        _pointer = (byte*)Marshal.AllocHGlobal(_bytes.Length + 1);
        Marshal.Copy(_bytes, 0, (nint)_pointer, _bytes.Length);
        _pointer[_bytes.Length] = 0;

        // The clipboard belongs to the video driver, and the dummy one needs no screen.
        SDL_SetHint("SDL_VIDEODRIVER"u8, "dummy");

        if (SDL_InitSubSystem(SDL_INIT_VIDEO) != 0)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        SDL_SetClipboardText(_text);
        SDL_SetError(_text);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        SDL_QuitSubSystem(SDL_INIT_VIDEO);
        Marshal.FreeHGlobal((nint)_pointer);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("in")]
    public nuint In_Raw() => SDL_utf8strlenPtr(_pointer);

    [Benchmark, BenchmarkCategory("in")]
    public nuint In_String() => SDL_utf8strlen(_text);

    [Benchmark, BenchmarkCategory("in")]
    public nuint In_Span() => SDL_utf8strlen(_bytes);

    [Benchmark(Baseline = true), BenchmarkCategory("optional in")]
    public int Optional_Raw() => SDL_SetClipboardTextPtr(_pointer);

    [Benchmark, BenchmarkCategory("optional in")]
    public int Optional_String() => SDL_SetClipboardText(_text);

    [Benchmark(Baseline = true), BenchmarkCategory("out")]
    public nint Out_Raw() => (nint)SDL_GetErrorPtr();

    [Benchmark, BenchmarkCategory("out")]
    public string Out_String() => SDL_GetError();

    [Benchmark(Baseline = true), BenchmarkCategory("out, freed")]
    public void Freed_Raw() => SDL_free((nint)SDL_GetClipboardTextPtr());

    [Benchmark, BenchmarkCategory("out, freed")]
    public string Freed_String() => SDL_GetClipboardText();

    [Benchmark(Baseline = true), BenchmarkCategory("filtered log")]
    public void Log_Raw() => LogDebug(0, _pointer);

    [Benchmark, BenchmarkCategory("filtered log")]
    public void Log_String() => SDL_LogDebug(0, _text);

    /// <summary>The library keeps its own import of the log functions private.</summary>
    [DllImport("SDL2", EntryPoint = "SDL_LogDebug", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern void LogDebug(int category, byte* format);
}
