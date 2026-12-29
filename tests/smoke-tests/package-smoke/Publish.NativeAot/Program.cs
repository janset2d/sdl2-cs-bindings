using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;

namespace Publish.NativeAot;

/// <summary>
/// Calls each packaged family from a native executable, without a window or an audio device.
/// It ends with 0, or with 1 and the name of the first call that gave a wrong answer.
/// </summary>
internal static class Program
{
    private const string Text = "Grüße, 世界";

    private static int _seenByFilter;

    public static async Task<int> Main()
    {
        try
        {
            Expect(false, RuntimeFeature.IsDynamicCodeSupported);
            CallCore();
            CallSatellites();
            await NativeProof.VerifyAsync();
            CheckLibraries();
        }
        catch (InvalidOperationException wrongAnswer)
        {
            await Console.Error.WriteLineAsync(wrongAnswer.Message);
            return 1;
        }
        finally
        {
            SDL.SDL_Quit();
        }

        Console.WriteLine($"Every call gave the expected answer on {Environment.Version}.");
        return 0;
    }

    private static void CallCore()
    {
        // An environment variable wins over a hint of a lower priority and could open real hardware.
        SDL.SDL_SetHintWithPriority(SDL.SDL_HINT_VIDEODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
        SDL.SDL_SetHintWithPriority(SDL.SDL_HINT_AUDIODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
        Expect(0, SDL.SDL_Init(SDL.SDL_INIT_VIDEO | SDL.SDL_INIT_AUDIO));
        Expect("dummy", SDL.SDL_GetCurrentVideoDriver());
        Expect("dummy", SDL.SDL_GetCurrentAudioDriver());

        Expect(SDL_bool.SDL_TRUE, SDL.SDL_SetHint("JANSET_TEXT", Text));
        Expect(Text, SDL.SDL_GetHint("JANSET_TEXT"u8));

        ReadOnlySpan<SDL_Point> points = [new() { x = 3, y = 9 }, new() { x = 7, y = 4 }];
        Expect(SDL_bool.SDL_TRUE, SDL.SDL_EnclosePoints(points, clip: null, out var enclosing));
        Expect((3, 4, 5, 6), (enclosing.x, enclosing.y, enclosing.w, enclosing.h));

        Expect(42, PushThroughEventFilter(code: 2, userdata: 40));
    }

    /// <summary>SDL gives each event to the filter before it queues it.</summary>
    private static unsafe int PushThroughEventFilter(int code, nint userdata)
    {
        SDL.SDL_SetEventFilter(&OnEvent, userdata);
        var pushed = new SDL_Event { user = new SDL_UserEvent { type = SDL_EventType.SDL_USEREVENT, code = code } };
        Expect(1, SDL.SDL_PushEvent(ref pushed));
        return _seenByFilter;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int OnEvent(nint userdata, SDL_Event* pushed)
    {
        if (pushed->type == SDL_EventType.SDL_USEREVENT)
        {
            _seenByFilter = (int)userdata + pushed->user.code;
        }

        return 1;
    }

    private static void CallSatellites()
    {
        Expect(IMG_InitFlags.IMG_INIT_PNG, SDL_image.IMG_Init(IMG_InitFlags.IMG_INIT_PNG));
        SDL_image.IMG_Quit();

        Expect(0, SDL_mixer.Mix_OpenAudio(SDL_mixer.MIX_DEFAULT_FREQUENCY, SDL.AUDIO_S16LSB, SDL_mixer.MIX_DEFAULT_CHANNELS, 1024));
        Expect(1, SDL_mixer.Mix_QuerySpec(out var frequency, out _, out var channels));
        Expect((SDL_mixer.MIX_DEFAULT_FREQUENCY, SDL_mixer.MIX_DEFAULT_CHANNELS), (frequency, channels));
        SDL_mixer.Mix_CloseAudio();

        Expect(0, SDL_ttf.TTF_Init());
        SDL_ttf.TTF_Quit();

        Span<byte> sum = stackalloc byte[3];
        Expect(0, SDL2_gfx.SDL_imageFilterAdd([1, 2, 250], [10, 20, 30], sum));
        Expect("11, 22, 255", string.Join(", ", sum.ToArray()));

        Expect(0, SDL_net.SDLNet_Init());
        Expect(0, SDL_net.SDLNet_ResolveHost(out var address, "127.0.0.1", 0x1234));
        Expect((ushort)0x3412, address.port);
        SDL_net.SDLNet_Quit();
    }

    /// <summary>The loader also looks in the system, so an SDL there would hide a library that the publish left out.</summary>
    private static void CheckLibraries()
    {
        Expect(true, IsPublished("SDL2", typeof(SDL).Assembly));
        Expect(true, IsPublished("SDL2_image", typeof(SDL_image).Assembly));
        Expect(true, IsPublished("SDL2_mixer", typeof(SDL_mixer).Assembly));
        Expect(true, IsPublished("SDL2_ttf", typeof(SDL_ttf).Assembly));
        Expect(true, IsPublished("SDL2_gfx", typeof(SDL2_gfx).Assembly));
        Expect(true, IsPublished("SDL2_net", typeof(SDL_net).Assembly));
    }

    /// <summary>The import name must lead to the file beside the program: one loaded library has one handle.</summary>
    private static bool IsPublished(string library, Assembly importer)
    {
        var unixFile = OperatingSystem.IsMacOS() ? $"lib{library}.dylib" : $"lib{library}.so";
        var file = OperatingSystem.IsWindows() ? $"{library}.dll" : unixFile;
        return NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, file), out var published)
            && published == NativeLibrary.Load(library, importer, searchPath: null);
    }

    private static void Expect<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string call = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{call} gave '{actual}', not '{expected}'. The last error of SDL: '{SDL.SDL_GetError()}'.");
        }
    }
}
