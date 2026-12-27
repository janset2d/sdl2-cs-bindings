using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// Calls every function that has a form with a span, through its pointer form, with buffers that end or start at forbidden memory. It
/// runs in a process of its own, because a function that goes too far ends that process. The last name it wrote is the culprit.
/// </summary>
internal static unsafe class GuardedBuffers
{
    public const string Argument = "guarded-buffers";

    /// <summary>The lengths around the widths of vector code, and one that fills a table of a fixed size.</summary>
    private static readonly int[] Lengths = [1, 2, 3, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 256];

    public static Report Run()
    {
        _ = SDL_SetHint("SDL_VIDEODRIVER", "dummy");
        _ = SDL_SetHint("SDL_RENDER_DRIVER", "software");
        _ = SDL_SetHint("SDL_AUDIODRIVER", "dummy");
        var audio = new SDL_AudioSpec { freq = 22050, format = AUDIO_S16LSB, channels = 1, samples = 512 };

        var isReady = SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO) == 0 && SDL_OpenAudio(ref audio, out _) == 0;

        if (SDL_CreateWindowAndRenderer(80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN, out _, out var renderer) != 0 || !isReady)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        var window = SDL_CreateWindow("guarded", 0, 0, 80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN);
        _ = SDL_GetWindowSurface(window);
        var handles = new Dictionary<Type, object> { [typeof(SDL_Renderer)] = renderer, [typeof(SDL_Window)] = window };
        var succeeded = new SortedSet<string>(StringComparer.Ordinal);
        var failed = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var (pointerForm, spanForm) in SpanForms())
        {
            var name = spanForm.Name;
            Console.Error.WriteLine(name);

            foreach (var length in Lengths)
            {
                foreach (var atEnd in new[] { true, false })
                {
                    var works = Call(pointerForm, spanForm, length, atEnd, handles);
                    _ = (works ? succeeded : failed).Add(name);
                }
            }
        }

        failed.ExceptWith(succeeded);
        return new Report(succeeded, failed);
    }

    private static IEnumerable<(MethodInfo PointerForm, MethodInfo SpanForm)> SpanForms()
    {
        Type[] families = [typeof(SDL), typeof(SDL_image), typeof(SDL_mixer), typeof(SDL_ttf), typeof(SDL2_gfx)];

        foreach (var family in families)
        {
            var functions = family
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .ToLookup(method => method.Name, StringComparer.Ordinal);

            foreach (var spanForm in functions.SelectMany(overloads => overloads).Where(method => method.GetParameters().Any(IsSpan)))
            {
                // A text is read up to its zero, and other tests cover that.
                if (functions[spanForm.Name].Any(method => method.GetParameters().Any(parameter => parameter.ParameterType == typeof(string))))
                {
                    continue;
                }

                var spans = spanForm.GetParameters().Where(IsSpan).Select(parameter => parameter.Name).ToArray();
                var candidates = functions[spanForm.Name].Concat(functions[spanForm.Name + "Ptr"]);
                var pointerForm = candidates.Single(method =>
                    spans.All(span => method.GetParameters().Any(parameter => parameter.Name == span && parameter.ParameterType.IsPointer)));
                yield return (pointerForm, spanForm);
            }
        }
    }

    private static bool Call(MethodInfo pointerForm, MethodInfo spanForm, int length, bool atEnd, Dictionary<Type, object> handles)
    {
        var parameters = pointerForm.GetParameters();
        var kept = spanForm.GetParameters().ToDictionary(parameter => parameter.Name!, StringComparer.Ordinal);
        var hasFixedLength = parameters.All(parameter => kept.ContainsKey(parameter.Name!));

        if (hasFixedLength && length != Lengths[^1])
        {
            return false;
        }

        var arguments = new object?[parameters.Length];
        var buffers = new List<GuardedMemory>();
        var outputs = new List<UnmanagedBytes>();

        for (var i = 0; i < parameters.Length; i++)
        {
            var type = parameters[i].ParameterType;

            if (type.IsPointer)
            {
                var element = type.GetElementType()!;
                var size = checked((IsSpan(kept[parameters[i].Name!]) ? length : 1) * Marshal.SizeOf(element.IsEnum ? Enum.GetUnderlyingType(element) : element));
                var buffer = new GuardedMemory(size);
                buffers.Add(buffer);
                var address = atEnd ? buffer.Last(size) : buffer.First;
                Fill(address, size, length, HoldsFloats(element));
                arguments[i] = Pointer.Box((void*)address, type);
                outputs.Add(new UnmanagedBytes(address, size));
            }
            else if (!kept.ContainsKey(parameters[i].Name!))
            {
                arguments[i] = Convert.ChangeType(length, type, CultureInfo.InvariantCulture);
            }
            else
            {
                arguments[i] = handles.TryGetValue(type, out var handle) ? handle : Value(parameters[i], atEnd);
            }
        }

        var before = outputs.ConvertAll(output => output.ToArray());
        var result = pointerForm.Invoke(null, arguments);
        var hasWritten = outputs.Where((output, i) => !output.ToArray().SequenceEqual(before[i])).Any();
        buffers.ForEach(buffer => buffer.Dispose());
        return result switch
        {
            int code => code >= 0,
            SDL_bool found => found,
            _ => hasWritten,
        };
    }

    /// <summary>Small numbers, so that points lie on the picture and indices stay below the number of vertices.</summary>
    private static void Fill(nint address, int size, int length, bool asFloats)
    {
        for (var i = 0; i < size; i++)
        {
            ((byte*)address)[i] = (byte)(i % 4 == 0 ? i / 4 % length % 60 : 0);
        }

        for (var i = 0; asFloats && i < size / sizeof(float); i++)
        {
            ((float*)address)[i] = ((int*)address)[i];
        }
    }

    private static bool HoldsFloats(Type element) =>
        element == typeof(float) || (element.IsValueType && !element.IsPrimitive && element.GetFields().All(field => field.FieldType == typeof(float)));

    private static object Value(ParameterInfo parameter, bool atEnd) => parameter switch
    {
        { ParameterType: var type } when type == typeof(SDL_eventaction) => atEnd ? SDL_eventaction.SDL_ADDEVENT : SDL_eventaction.SDL_PEEKEVENT,
        { ParameterType: var type } when type == typeof(Guid) => Guid.Empty,
        { Name: "format" } => (ushort)AUDIO_S16LSB,
        { ParameterType: var type } when type.IsPrimitive => Convert.ChangeType(parameter.Position + 1, type, CultureInfo.InvariantCulture),
        _ => Activator.CreateInstance(parameter.ParameterType)!,
    };

    /// <param name="Succeeded">Functions that worked with at least one length.</param>
    /// <param name="Failed">Functions that refused every call, so nothing says how they treat the buffer.</param>
    public sealed record Report(IReadOnlyCollection<string> Succeeded, IReadOnlyCollection<string> Failed);

    private sealed record UnmanagedBytes(nint Address, int Size)
    {
        public byte[] ToArray() => new ReadOnlySpan<byte>((void*)Address, Size).ToArray();
    }

    private static bool IsSpan(ParameterInfo parameter) => parameter.ParameterType is { IsGenericType: true } type
        && (type.GetGenericTypeDefinition() == typeof(Span<>) || type.GetGenericTypeDefinition() == typeof(ReadOnlySpan<>));
}
