using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

/// <summary>Discover byte ranges through the compiled accessors, independently of the C compiler receipt.</summary>
internal static unsafe class AudioCvtProbe
{
    private delegate void Write<in T>(SDL_AudioCVT view, T value);
    private delegate T Read<out T>(SDL_AudioCVT view);

    internal static (string Name, Type Type, int Offset, int Extent)[] Measure()
    {
        if (sizeof(SDL_AudioCVTStorage) != 136 || SDL_AudioCVT.NativeSize is <= 0 or > 136)
        {
            throw new InvalidDataException("Invalid SDL_AudioCVT storage capacity or record size.");
        }

        List<(string, Type, int, int)> fields =
        [
            Probe<int>("needed", (v, x) => v.needed = x, v => v.needed),
            Probe<ushort>("src_format", (v, x) => v.src_format = x, v => v.src_format),
            Probe<ushort>("dst_format", (v, x) => v.dst_format = x, v => v.dst_format),
            Probe<double>("rate_incr", (v, x) => v.rate_incr = x, v => v.rate_incr),
            Probe<nint>("buf", (v, x) => v.buf = (byte*)x, v => (nint)v.buf),
            Probe<int>("len", (v, x) => v.len = x, v => v.len),
            Probe<int>("len_cvt", (v, x) => v.len_cvt = x, v => v.len_cvt),
            Probe<int>("len_mult", (v, x) => v.len_mult = x, v => v.len_mult),
            Probe<double>("len_ratio", (v, x) => v.len_ratio = x, v => v.len_ratio),
            Probe<int>("filter_index", (v, x) => v.filter_index = x, v => v.filter_index),
        ];

        for (var i = 0; i < SDL_AudioCVT.FilterCount; i++)
        {
            var slot = i;
            fields.Add(Probe<SDL_AudioFilter>("filters", (v, x) => v[slot] = x, v => v[slot]));
        }

        return [.. fields];
    }

    private static (string, Type, int, int) Probe<T>(string name, Write<T> write, Read<T> read) where T : unmanaged
    {
        SDL_AudioCVTStorage* pair = stackalloc SDL_AudioCVTStorage[2];
        var bytes = new Span<byte>(pair, 2 * sizeof(SDL_AudioCVTStorage));
        var first = SDL_AudioCVT.FromStorage(pair);
        var next = (SDL_AudioCVTNative*)((byte*)pair + SDL_AudioCVT.NativeSize);
        var second = new SDL_AudioCVT(next);

        if (first.Pointer != (SDL_AudioCVTNative*)pair || second.Pointer != next)
        {
            throw new InvalidDataException("SDL_AudioCVT changed the borrowed address.");
        }

        bytes.Clear();
        T value;
        var pattern = new Span<byte>(&value, sizeof(T));
        pattern.Fill(0x51);
        pattern[sizeof(T) - 1] = 0x38;
        write(first, value);
        var offset = bytes.IndexOf((byte)0x51);

        if (offset < 0 || offset + sizeof(T) > SDL_AudioCVT.NativeSize || !bytes.Slice(offset, sizeof(T)).SequenceEqual(pattern))
        {
            throw new InvalidDataException($"Unexpected SDL_AudioCVT.{name} write extent.");
        }

        bytes.Slice(offset, sizeof(T)).Clear();

        foreach (var b in bytes)
        {
            if (b != 0)
            {
                throw new InvalidDataException($"Unexpected SDL_AudioCVT.{name} adjacent write.");
            }
        }

        // Read the same field from an adjacent native record with a different pattern.
        var field = bytes.Slice(SDL_AudioCVT.NativeSize + offset, sizeof(T));
        field.Fill(0x23);
        field[0] = 0x41;
        var actual = read(second);

        if (!new ReadOnlySpan<byte>(&actual, sizeof(T)).SequenceEqual(field))
        {
            throw new InvalidDataException($"Unexpected SDL_AudioCVT.{name} read.");
        }

        return (name, typeof(T), offset, sizeof(T));
    }
}
