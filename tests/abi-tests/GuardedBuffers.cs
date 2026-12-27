using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// Calls every function that takes a span, through its pointer form, with buffers that end or start at forbidden memory. The roster of the
/// generator says which functions those are. It runs in a process of its own, because a function that goes too far ends that process.
/// </summary>
internal static unsafe class GuardedBuffers
{
    public const string Argument = "guarded-buffers";

    /// <summary>Written once SDL is ready. What stands behind it is the function that runs.</summary>
    public const string Ready = "SDL has started for the guarded buffers.";

    /// <summary>A length that every function works with: past the vector widths, and whole triangles.</summary>
    private const int TypicalLength = 33;

    /// <summary>Nothing, and the lengths around the widths of vector code.</summary>
    private static readonly int[] Lengths = [0, 1, 2, 3, 4, 5, 7, 8, 9, 15, 16, 17, 31, 32, TypicalLength, 63, 64, 65, 256];

    private static readonly string Manifest = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "manifest.json"));

    /// <returns>For each function whether it did its work with the typical length at both ends of the memory.</returns>
    public static IReadOnlyDictionary<string, bool> Run()
    {
        using var videoDriver = new SdlDriverScope("SDL_VIDEODRIVER", "dummy");
        using var audioDriver = new SdlDriverScope("SDL_AUDIODRIVER", "dummy");
        using var renderDriver = new SdlHintScope("SDL_RENDER_DRIVER", "software");
        using var subsystems = new SdlSubsystemScope(SDL_INIT_VIDEO | SDL_INIT_AUDIO);
        var audio = new SDL_AudioSpec { freq = 22050, format = AUDIO_S16LSB, channels = 1, samples = 512 };

        var window = SDL_CreateWindow("guarded", 0, 0, 80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN);
        var surface = SDL_CreateRGBSurfaceWithFormat(0, 80, 60, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var palette = SDL_AllocPalette(Lengths[^1] * 2);

        if (SDL_OpenAudio(ref audio, out _) != 0 ||
            SDL_CreateWindowAndRenderer(80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN, out _, out var renderer) != 0 ||
            SDL_GetWindowSurface(window).IsNull || surface.IsNull || palette.IsNull)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        var handles = new Dictionary<Type, object>
        {
            [typeof(SDL_Renderer)] = renderer,
            [typeof(SDL_Window)] = window,
            [typeof(SDL_SurfacePtr)] = surface,
            [typeof(SDL_PalettePtr)] = palette,
        };
        var classes = new[] { typeof(SDL), typeof(SDL_image), typeof(SDL_mixer), typeof(SDL_ttf), typeof(SDL2_gfx) }.ToDictionary(type => type.Name, StringComparer.Ordinal);
        var report = new Dictionary<string, bool>(StringComparer.Ordinal);
        Console.Error.WriteLine(Ready);

        foreach (var function in SpanParameters())
        {
            Console.Error.WriteLine(function.Key);
            var name = function.Key.Split('.');
            var pointerForm = classes[name[0]]
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(method => (method.Name == name[1] || method.Name == name[1] + "Ptr") &&
                    method.GetParameters().Count(parameter => parameter.ParameterType.IsPointer && function.Value.ContainsKey(parameter.Name!)) == function.Value.Count);
            report[function.Key] = Run(pointerForm, function.Value, handles);
        }

        return report;
    }

    /// <summary>The functions of the roster that take a span, each with the kinds of its spans.</summary>
    private static SortedDictionary<string, Dictionary<string, string>> SpanParameters()
    {
        using var manifest = JsonDocument.Parse(Manifest);
        var functions = new SortedDictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

        foreach (var library in manifest.RootElement.GetProperty("library_manifests").EnumerateArray())
        {
            var generation = library.GetProperty("binding_generation");

            if (!generation.TryGetProperty("friendly_forms", out var forms))
            {
                continue;
            }

            foreach (var form in forms.EnumerateObject())
            {
                var spans = form.Value
                    .EnumerateObject()
                    .Where(slot => slot.Name != "return" && slot.Value.GetString()!.Contains("Span", StringComparison.Ordinal))
                    .ToDictionary(slot => slot.Name, slot => slot.Value.GetString()!, StringComparer.Ordinal);

                if (spans.Count > 0)
                {
                    functions.Add($"{generation.GetProperty("primary_class_name").GetString()}.{form.Name}", spans);
                }
            }
        }

        return functions;
    }

    private static bool Run(MethodInfo pointerForm, IReadOnlyDictionary<string, string> spans, Dictionary<Type, object> handles)
    {
        // Events go in first, so that there is something to read afterwards.
        var isCounted = pointerForm.Name == nameof(SDL_PeepEvents);
        SDL_eventaction[] actions = isCounted
            ? [SDL_eventaction.SDL_ADDEVENT, SDL_eventaction.SDL_PEEKEVENT, SDL_eventaction.SDL_GETEVENT]
            : [default];
        var kind = spans.Values.First();
        var hasFixedLength = int.TryParse(kind.TrimEnd(')').Split('(')[1], NumberStyles.None, CultureInfo.InvariantCulture, out var fixedLength);
        var (typical, lengths) = hasFixedLength ? (fixedLength, [fixedLength]) : (TypicalLength, Lengths);
        var works = true;

        foreach (var action in actions)
        {
            handles[typeof(SDL_eventaction)] = action;

            foreach (var length in lengths)
            {
                var worksAtEnd = Call(pointerForm, spans, length, atEnd: true, handles);
                var worksAtStart = Call(pointerForm, spans, length, atEnd: false, handles);
                works &= (worksAtEnd && worksAtStart) || (length != typical && !isCounted);
            }
        }

        return works;
    }

    private static bool Call(MethodInfo pointerForm, IReadOnlyDictionary<string, string> spans, int length, bool atEnd, Dictionary<Type, object> handles)
    {
        var parameters = pointerForm.GetParameters();
        var arguments = new object[parameters.Length];
        var buffers = new List<GuardedMemory>();
        var outputs = new List<Func<bool>>();

        for (var i = 0; i < parameters.Length; i++)
        {
            var (name, type) = (parameters[i].Name!, parameters[i].ParameterType);

            if (type.IsPointer)
            {
                var kind = spans.TryGetValue(name, out var span) ? span : string.Empty;
                var element = type.GetElementType()!;
                var size = checked((kind.Length > 0 ? length : 1) * Marshal.SizeOf(element));
                var buffer = new GuardedMemory(size);
                var address = atEnd ? buffer.Last(size) : buffer.First;
                buffers.Add(buffer);
                Fill(address, size, length, i, HoldsFloats(element));
                arguments[i] = Pointer.Box((void*)address, type);

                // The header of SDL2_gfx says of no array that it is only read, but calls those Src.
                if (kind.StartsWith("Span", StringComparison.Ordinal) && !name.StartsWith("Src", StringComparison.Ordinal))
                {
                    var before = new ReadOnlySpan<byte>((void*)address, size).ToArray();
                    outputs.Add(() => !new ReadOnlySpan<byte>((void*)address, size).SequenceEqual(before));
                }
            }
            else if (spans.Values.Any(kind => kind.EndsWith($"({name})", StringComparison.Ordinal)))
            {
                arguments[i] = Convert.ChangeType(length, type, CultureInfo.InvariantCulture);
            }
            else
            {
                arguments[i] = handles.TryGetValue(type, out var handle) ? handle : Value(name, type, i);
            }
        }

        var result = pointerForm.Invoke(null, arguments);

        // Only reading an array leaves no trace. What fills or changes one has to show it, and events are counted.
        var hasWritten = outputs.Count > 0 && outputs.TrueForAll(hasChanged => hasChanged());
        var isReading = handles[typeof(SDL_eventaction)] is SDL_eventaction.SDL_ADDEVENT;
        var hasWorked = result switch
        {
            int count when pointerForm.Name == nameof(SDL_PeepEvents) => count == length && (isReading || hasWritten || length != TypicalLength),
            int code => code >= 0 && (outputs.Count == 0 || hasWritten),
            SDL_bool found => found == SDL_bool.SDL_TRUE,
            _ => hasWritten,
        };
        buffers.ForEach(buffer => buffer.Dispose());
        return hasWorked;
    }

    /// <summary>Small numbers, so that points lie on the picture and indices stay below the number of vertices. Each array gets others.</summary>
    private static void Fill(nint address, int size, int length, int seed, bool asFloats)
    {
        for (var i = 0; i < size; i++)
        {
            ((byte*)address)[i] = (byte)(i % 4 == 0 ? ((i / 4) + seed) % Math.Max(length, 1) % 60 : 0);
        }

        for (var i = 0; asFloats && i < size / sizeof(float); i++)
        {
            ((float*)address)[i] = ((int*)address)[i];
        }
    }

    private static bool HoldsFloats(Type element) =>
        element == typeof(float) || (element.IsValueType && !element.IsPrimitive && element.GetFields().All(field => field.FieldType == typeof(float)));

    private static object Value(string name, Type type, int position) => name switch
    {
        "format" => (ushort)AUDIO_S16LSB,
        "volume" => SDL_MIX_MAXVOLUME,
        "minType" => 0u,
        "maxType" => (uint)SDL_EventType.SDL_LASTEVENT,
        _ when type.IsPrimitive => Convert.ChangeType(position + 1, type, CultureInfo.InvariantCulture),
        _ => Activator.CreateInstance(type)!,
    };
}
