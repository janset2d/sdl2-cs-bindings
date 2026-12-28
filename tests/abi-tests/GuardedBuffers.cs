using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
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

    /// <summary>They say how much they have done, so each length has to give its own number.</summary>
    private static readonly string[] Counted =
        [nameof(SDL_PeepEvents), nameof(SDL_net.SDLNet_TCP_Send), nameof(SDL_net.SDLNet_TCP_Recv), nameof(SDL_net.SDLNet_UDP_SendV)];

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

        if (SDL_OpenAudio(ref audio, out _) != 0 ||
            SDL_CreateWindowAndRenderer(80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN, out _, out var renderer) != 0 ||
            SDL_GetWindowSurface(window).IsNull || surface.IsNull)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        const uint playback = 1; // What SDL_OpenAudio opens has this number.
        var capture = OpenCapture();
        using var connection = new NetLoopback();
        byte[] received = [.. Enumerable.Repeat((byte)1, 1 << 12)];
        NetLoopback.Check(SDL_net.SDLNet_TCP_Send(connection.Client, received) == received.Length && NetLoopback.HasData(connection.Accepted));
        var (datagrams, packet) = (SDL_net.SDLNet_UDP_Open(0), SDL_net.SDLNet_AllocPacket(1));
        NetLoopback.Check(datagrams.IsNotNull && packet.IsNotNull);
        (packet.channel, packet.len, packet.address) = (-1, 1, NetLoopback.AddressOf(datagrams));
        var handles = new Dictionary<object, object>
        {
            [typeof(SDL_AudioStream)] = OpenStream(),
            [typeof(SDL_RWops)] = OpenMemory(),
            [typeof(SDL_Renderer)] = renderer,
            [typeof(SDL_Window)] = window,
            [typeof(SDL_SurfacePtr)] = surface,
            [typeof(UDPsocket)] = datagrams,
            [typeof(UDPpacketPtr)] = packet,
        };
        var classes = new[] { typeof(SDL), typeof(SDL_image), typeof(SDL_mixer), typeof(SDL_ttf), typeof(SDL2_gfx), typeof(SDL_net) }
            .ToDictionary(type => type.Name, StringComparer.Ordinal);
        var report = new Dictionary<string, bool>(StringComparer.Ordinal);
        Console.Error.WriteLine(Ready);

        foreach (var function in Parameters("pitch").Keys)
        {
            Console.Error.WriteLine(function);
            report[function] = GuardedPixels.Run(function.Split('.')[1], renderer);
        }

        foreach (var function in Parameters("Span"))
        {
            Console.Error.WriteLine(function.Key);
            var name = function.Key.Split('.');
            var pointerForm = classes[name[0]]
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(method => (method.Name == name[1] || method.Name == name[1] + "Ptr") &&
                    method.GetParameters().Count(parameter => IsAddress(parameter.ParameterType) && function.Value.ContainsKey(parameter.Name!)) == function.Value.Count);
            handles["dev"] = name[1] == nameof(SDL_DequeueAudio) ? capture : playback;
            handles[typeof(TCPsocket)] = name[1] == nameof(SDL_net.SDLNet_TCP_Recv) ? connection.Accepted : connection.Client;
            report[function.Key] = Run(pointerForm, function.Value, handles);
        }

        return report;
    }

    /// <summary>The functions of the roster that have a parameter whose kind contains the text, each with those kinds.</summary>
    private static SortedDictionary<string, Dictionary<string, string>> Parameters(string text)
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
                    .Where(slot => slot.Name != "return" && slot.Value.GetString()!.Contains(text, StringComparison.Ordinal))
                    .ToDictionary(slot => slot.Name, slot => slot.Value.GetString()!, StringComparer.Ordinal);

                if (spans.Count > 0)
                {
                    functions.Add($"{generation.GetProperty("primary_class_name").GetString()}.{form.Name}", spans);
                }
            }
        }

        return functions;
    }

    private static bool Run(MethodInfo pointerForm, IReadOnlyDictionary<string, string> spans, Dictionary<object, object> handles)
    {
        // Events go in first, so that there is something to read afterwards.
        var isCounted = Counted.Contains(pointerForm.Name, StringComparer.Ordinal);
        SDL_eventaction[] actions = pointerForm.Name == nameof(SDL_PeepEvents)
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

    private static bool Call(MethodInfo pointerForm, IReadOnlyDictionary<string, string> spans, int length, bool atEnd, Dictionary<object, object> handles)
    {
        var parameters = pointerForm.GetParameters();
        var arguments = new object[parameters.Length];
        var buffers = new List<GuardedMemory>();
        var outputs = new List<Func<bool>>();

        for (var i = 0; i < parameters.Length; i++)
        {
            var (name, type) = (parameters[i].Name!, parameters[i].ParameterType);

            var kind = spans.TryGetValue(name, out var span) ? span : string.Empty;

            if (type.IsPointer || kind.Length > 0)
            {
                var element = type.GetElementType() ?? typeof(byte);
                var size = checked((kind.Length > 0 ? length : 1) * Marshal.SizeOf(element));
                var buffer = new GuardedMemory(size);
                var address = atEnd ? buffer.Last(size) : buffer.First;
                buffers.Add(buffer);
                Fill(address, size, length, i, element, handles);
                arguments[i] = type.IsPointer ? Pointer.Box((void*)address, type) : address;

                if (IsWritten(kind, name, element))
                {
                    var before = new ReadOnlySpan<byte>((void*)address, size).ToArray();
                    outputs.Add(() => !new ReadOnlySpan<byte>((void*)address, size).SequenceEqual(before));
                }
            }
            else if (spans.Values.Any(other => Counts(other).Contains(name, StringComparer.Ordinal)))
            {
                // Of two counts the first one is the length, and the other one says how many bytes each element has.
                var count = spans.Values.Any(other => Counts(other)[0] == name) ? length : 1;
                arguments[i] = type == typeof(nuint) ? (nuint)count : Convert.ChangeType(count, type, CultureInfo.InvariantCulture);
            }
            else
            {
                arguments[i] = handles.TryGetValue(name, out var handle) || handles.TryGetValue(type, out handle) ? handle : Value(name, type, i);
            }
        }

        var result = pointerForm.Invoke(null, arguments);

        // Only reading an array leaves no trace. What fills or changes one has to show it, and events are counted.
        var hasWritten = outputs.Count > 0 && outputs.TrueForAll(hasChanged => hasChanged());
        var isReading = outputs.Count == 0 || (pointerForm.Name == nameof(SDL_PeepEvents) && handles[typeof(SDL_eventaction)] is SDL_eventaction.SDL_ADDEVENT);
        var hasWorked = result switch
        {
            int count when Counted.Contains(pointerForm.Name, StringComparer.Ordinal) => count == length && (isReading || hasWritten || length != TypicalLength),
            int code => code >= 0 && (outputs.Count == 0 || hasWritten),
            SDL_bool found => found == SDL_bool.SDL_TRUE,
            nuint count => count == (nuint)length && (outputs.Count == 0 || hasWritten),
            uint or ushort when outputs.Count == 0 => Convert.ToUInt32(result, CultureInfo.InvariantCulture) != 0,
            _ => hasWritten,
        };
        buffers.ForEach(buffer => buffer.Dispose());
        return hasWorked;
    }

    /// <summary>The header of SDL2_gfx says of no array that it is only read, but calls those Src. SDL_net only reads the array of packets.</summary>
    private static bool IsWritten(string kind, string name, Type element) =>
        kind.StartsWith("Span", StringComparison.Ordinal) && !name.StartsWith("Src", StringComparison.Ordinal) && element != typeof(UDPpacketPtr);

    private static bool IsAddress(Type type) => type.IsPointer || type == typeof(nint);

    private static string[] Counts(string kind) => kind.TrimEnd(')').Split('(')[1].Split('*');

    /// <summary>Every byte is a frame, so that every length fits, and the conversion has something to do.</summary>
    private static SDL_AudioStream OpenStream()
    {
        var stream = SDL_NewAudioStream(AUDIO_U8, 1, 22050, AUDIO_U8, 1, 44100);
        return SDL_AudioStreamPut(stream, new byte[1 << 16]) == 0 ? stream : throw new InvalidOperationException(SDL_GetError());
    }

    private static SDL_RWops OpenMemory()
    {
        const int size = 1 << 16;
        var memory = Marshal.AllocHGlobal(size);
        new Span<byte>((void*)memory, size).Fill(1);
        return SDL_RWFromMem(memory, size);
    }

    /// <summary>It has no callback, so that SDL puts what it records into a queue.</summary>
    private static uint OpenCapture()
    {
        const uint enough = 1 << 14;
        var device = SDL_OpenAudioDevice(null, 1, new SDL_AudioSpec { freq = 48000, format = AUDIO_S16LSB, channels = 2, samples = 512 }, out _, 0);

        if (device == 0)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        SDL_PauseAudioDevice(device, 0);
        var isReady = Enumerable.Range(0, 500).Any(_ =>
        {
            SDL_Delay(10);
            return SDL_GetQueuedAudioSize(device) >= enough;
        });
        return isReady ? device : throw new InvalidOperationException("The device records nothing.");
    }

    /// <summary>Small numbers, so that points lie on the picture and indices stay below the number of vertices. Each array gets others.</summary>
    private static void Fill(nint address, int size, int length, int seed, Type element, Dictionary<object, object> handles)
    {
        if (element == typeof(UDPpacketPtr))
        {
            new Span<UDPpacketPtr>((void*)address, length).Fill((UDPpacketPtr)handles[element]);
            return;
        }

        for (var i = 0; i < size; i++)
        {
            ((byte*)address)[i] = (byte)(i % 4 == 0 ? ((i / 4) + seed) % Math.Max(length, 1) % 60 : 0);
        }

        for (var i = 0; HoldsFloats(element) && i < size / sizeof(float); i++)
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
        "minType" => SDL_EventType.SDL_FIRSTEVENT,
        "maxType" => SDL_EventType.SDL_LASTEVENT,
        _ when type.IsPrimitive => Convert.ChangeType(position + 1, type, CultureInfo.InvariantCulture),
        _ => Activator.CreateInstance(type)!,
    };
}
