using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.Benchmarks;

/// <summary>Spans, records and values by reference. The raw calls take addresses of memory that never moves.</summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public unsafe class CallBenchmarks
{
    private const int Samples = 64;

    private readonly byte[] _target = new byte[Samples];
    private readonly byte[] _source = new byte[Samples];
    private readonly SDL_Rect _area = new() { x = 10, y = 10, w = 10, h = 10 };
    private readonly SDL_Rect _other = new() { x = 15, y = 15, w = 10, h = 10 };
    private int _x1, _y1 = 15, _x2 = 100, _y2 = 15;

    private byte* _samples;
    private SDL_Rect* _rects;
    private int* _line;
    private SDL_SurfacePtr _surface;
    private SDL_Surface* _surfacePointer;

    [GlobalSetup]
    public void Setup()
    {
        _samples = (byte*)Marshal.AllocHGlobal(2 * Samples);
        new Span<byte>(_samples, 2 * Samples).Clear();
        _rects = (SDL_Rect*)Marshal.AllocHGlobal(3 * sizeof(SDL_Rect));
        (_rects[0], _rects[1]) = (_area, _other);
        _line = (int*)Marshal.AllocHGlobal(4 * sizeof(int));
        (_line[0], _line[1], _line[2], _line[3]) = (_x1, _y1, _x2, _y2);
        _surface = SDL_CreateRGBSurfaceWithFormat(0, 8, 8, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        _surfacePointer = _surface;
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        SDL_FreeSurface(_surface);
        Marshal.FreeHGlobal((nint)_line);
        Marshal.FreeHGlobal((nint)_rects);
        Marshal.FreeHGlobal((nint)_samples);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("spans in and out")]
    public void Spans_Raw() => SDL_MixAudioFormat(_samples, _samples + Samples, AUDIO_S16LSB, Samples, volume: 128);

    [Benchmark, BenchmarkCategory("spans in and out")]
    public void Spans_Friendly() => SDL_MixAudioFormat(_target, _source, AUDIO_S16LSB, volume: 128);

    [Benchmark(Baseline = true), BenchmarkCategory("records by in and out")]
    public SDL_bool InOut_Raw() => SDL_IntersectRect(_rects, _rects + 1, _rects + 2);

    [Benchmark, BenchmarkCategory("records by in and out")]
    public SDL_bool InOut_Friendly() => SDL_IntersectRect(_area, _other, out _);

    [Benchmark(Baseline = true), BenchmarkCategory("values by ref")]
    public SDL_bool Ref_Raw() => SDL_IntersectRectAndLine(_rects, _line, _line + 1, _line + 2, _line + 3);

    [Benchmark, BenchmarkCategory("values by ref")]
    public SDL_bool Ref_Friendly() => SDL_IntersectRectAndLine(_area, ref _x1, ref _y1, ref _x2, ref _y2);

    [Benchmark(Baseline = true), BenchmarkCategory("record behind a pointer")]
    public int Record_Raw() => _surfacePointer->w + _surfacePointer->format->BytesPerPixel;

    [Benchmark, BenchmarkCategory("record behind a pointer")]
    public int Record_Friendly() => _surface.w + _surface.format.BytesPerPixel;
}
