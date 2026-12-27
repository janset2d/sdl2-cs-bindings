using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.Benchmarks;

/// <summary>
/// Spans, records and values by reference. The raw calls take native memory. The friendly ones take memory of the garbage collector and pin
/// it, so the pin belongs to what they cost.
/// </summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class CallBenchmarks
{
    private const int Samples = 64;
    private const int Surfaces = 256;

    private readonly byte[] _target = new byte[Samples];
    private readonly byte[] _source = new byte[Samples];
    private readonly SDL_Rect _area = new() { x = 10, y = 10, w = 10, h = 10 };
    private readonly SDL_Rect _other = new() { x = 15, y = 15, w = 10, h = 10 };
    private readonly SDL_SurfacePtr[] _surfaces = new SDL_SurfacePtr[Surfaces];
    private readonly nint[] _surfaceAddresses = new nint[Surfaces];

    /// <summary>The line lies inside the area, so SDL leaves it alone and every call does the same.</summary>
    private int _x1 = 10, _y1 = 15, _x2 = 19, _y2 = 15;

    /// <summary>Native memory from Setup to Cleanup: the target samples and then the source, two rectangles and room for the result, the line.</summary>
    private nint _nativeSamples, _nativeRects, _nativeLine;

    [GlobalSetup]
    public void Setup()
    {
        _nativeSamples = Marshal.AllocHGlobal(2 * Samples);
        Marshal.Copy(new byte[2 * Samples], 0, _nativeSamples, 2 * Samples);
        _nativeLine = Marshal.AllocHGlobal(4 * sizeof(int));
        Marshal.Copy([_x1, _y1, _x2, _y2], 0, _nativeLine, 4);

        unsafe
        {
            _nativeRects = Marshal.AllocHGlobal(3 * sizeof(SDL_Rect));
            var rects = (SDL_Rect*)_nativeRects;
            (rects[0], rects[1]) = (_area, _other);
        }

        for (var i = 0; i < Surfaces; i++)
        {
            _surfaces[i] = SDL_CreateRGBSurfaceWithFormat(0, 8, 8, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
            _surfaceAddresses[i] = _surfaces[i].IsNull ? throw new InvalidOperationException(SDL_GetError()) : (nint)_surfaces[i];
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        Array.ForEach(_surfaces, SDL_FreeSurface);
        Marshal.FreeHGlobal(_nativeRects);
        Marshal.FreeHGlobal(_nativeLine);
        Marshal.FreeHGlobal(_nativeSamples);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("spans in and out")]
    public void Spans_Raw()
    {
        unsafe
        {
            var samples = (byte*)_nativeSamples;
            SDL_MixAudioFormat(samples, samples + Samples, AUDIO_S16LSB, Samples, volume: 128);
        }
    }

    [Benchmark, BenchmarkCategory("spans in and out")]
    public void Spans_Friendly() => SDL_MixAudioFormat(_target, _source, AUDIO_S16LSB, volume: 128);

    [Benchmark(Baseline = true), BenchmarkCategory("records by in and out")]
    public SDL_bool InOut_Raw()
    {
        unsafe
        {
            var rects = (SDL_Rect*)_nativeRects;
            return SDL_IntersectRect(rects, rects + 1, rects + 2);
        }
    }

    [Benchmark, BenchmarkCategory("records by in and out")]
    public SDL_bool InOut_Friendly() => SDL_IntersectRect(_area, _other, out _);

    [Benchmark(Baseline = true), BenchmarkCategory("values by ref")]
    public SDL_bool Ref_Raw()
    {
        unsafe
        {
            var line = (int*)_nativeLine;
            return SDL_IntersectRectAndLine((SDL_Rect*)_nativeRects, line, line + 1, line + 2, line + 3);
        }
    }

    [Benchmark, BenchmarkCategory("values by ref")]
    public SDL_bool Ref_Friendly() => SDL_IntersectRectAndLine(_area, ref _x1, ref _y1, ref _x2, ref _y2);

    /// <summary>One surface alone takes less time than the loop around the case, so a case reads many.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory("256 records behind pointers")]
    public int Records_Raw()
    {
        var sum = 0;

        foreach (var address in _surfaceAddresses)
        {
            unsafe
            {
                var surface = (SDL_Surface*)address;
                sum += surface->w + surface->format->BytesPerPixel;
            }
        }

        return sum;
    }

    [Benchmark, BenchmarkCategory("256 records behind pointers")]
    public int Records_Friendly()
    {
        var sum = 0;

        foreach (var surface in _surfaces)
        {
            sum += surface.w + surface.format.BytesPerPixel;
        }

        return sum;
    }
}
