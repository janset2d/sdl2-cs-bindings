using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;
using TUnit.Assertions.Enums;

namespace PackageConsumer.Smoke;

/// <summary>Checks native assets, loading and SDL behavior through the installed packages.</summary>
[NotInParallel]
public sealed class PackageSmokeTests
{
    private const int GfxSize = 64;

    private static readonly int[] EventCodes = [7, 8, 9];

    [Before(Assembly)]
    public static void LoadFirstLibrary(AssemblyHookContext assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        if (TestContext.Parameters.TryGetValue("first", out var first))
        {
            var order = first.Single();
            var test = assembly.AllTests.Single(test => test.Metadata.TestName == nameof(Satellites_Use_The_Same_Core_And_Load_The_Packaged_Files));
            Console.WriteLine($"Process: {RuntimeInformation.ProcessArchitecture}, first import: {order}");
            test.StateBag["first"] = order switch
            {
                "core" => CoreVersion(),
                "satellite" => SDL_image.IMG_Linked_Version(),
                _ => throw new InvalidOperationException($"Unknown first import: {order}"),
            };
        }
    }

    private static SDL_version CoreVersion()
    {
        SDL.SDL_GetVersion(out var version);
        return version;
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Core_Asset_Lands_In_Output()
    {
        var matches = EnumerateOutputFileNames();
        await Assert.That(matches.Any(IsCoreNativeAsset)).IsTrue();
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Image_Asset_Lands_In_Output()
    {
        var matches = EnumerateOutputFileNames();
        await Assert.That(matches.Any(IsImageNativeAsset)).IsTrue();
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Mixer_Asset_Lands_In_Output()
    {
        var matches = EnumerateOutputFileNames();
        await Assert.That(matches.Any(IsMixerNativeAsset)).IsTrue();
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Ttf_Asset_Lands_In_Output()
    {
        var matches = EnumerateOutputFileNames();
        await Assert.That(matches.Any(IsTtfNativeAsset)).IsTrue();
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Gfx_Asset_Lands_In_Output()
    {
        var matches = EnumerateOutputFileNames();
        await Assert.That(matches.Any(IsGfxNativeAsset)).IsTrue();
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Net_Asset_Lands_In_Output()
    {
        await Assert.That(EnumerateOutputFileNames()).Contains(name => IsSatelliteNativeAsset(name, "SDL2_net.dll", "libSDL2_net"));
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task SDL_Init_Cycle_Succeeds()
    {
        var initResult = SDL.SDL_Init(default);

        try
        {
            await Assert.That(initResult).IsEqualTo(0);
        }
        finally
        {
            SDL.SDL_Quit();
        }
    }

    [Test]
    [Category("PackageSmoke")]
    [Arguments("sample.png", IMG_InitFlags.IMG_INIT_PNG)]
    [Arguments("sample.tif", IMG_InitFlags.IMG_INIT_TIF)]
    [Arguments("sample.webp", IMG_InitFlags.IMG_INIT_WEBP)]
    [Arguments("sample.avif", IMG_InitFlags.IMG_INIT_AVIF)]
    public async Task Image_Decodes_The_Center_Pixel(string file, IMG_InitFlags codec)
    {
        using var directory = codec == IMG_InitFlags.IMG_INIT_PNG ? new AbiTempDirectory() : null;
        var path = directory?.GetFilePath("ışık.png") ?? MediaPath(file);

        if (directory is not null)
        {
            File.Copy(MediaPath(file), path);
        }

        var tolerance = codec == IMG_InitFlags.IMG_INIT_AVIF ? 14 : 0;
        var imageResult = SDL_image.IMG_Init(codec);

        try
        {
            await Assert.That(imageResult & codec).IsEqualTo(codec);
            await CheckPictureAsync(SDL_image.IMG_Load(path), tolerance);
            await CheckPictureAsync(SDL_image.IMG_Load_RW(SDL.SDL_RWFromFile(path, "rb"), 1), tolerance);
        }
        finally
        {
            SDL_image.IMG_Quit();
        }
    }

    private static async Task CheckPictureAsync(SDL_SurfacePtr image, int tolerance)
    {
        const int width = 23, height = 42;
        const uint expected = 0x964F1AFF;
        SDL_SurfacePtr converted = default;

        try
        {
            await Assert.That(image.IsNotNull).IsTrue();
            converted = SDL.SDL_ConvertSurfaceFormat(image, SDL_PixelFormatEnum.SDL_PIXELFORMAT_RGBA8888, 0);
            await Assert.That(converted.IsNotNull).IsTrue();
            await Assert.That(converted.w).IsEqualTo(width);
            await Assert.That(converted.h).IsEqualTo(height);
            var center = (height / 2 * converted.pitch) + (width / 2 * sizeof(uint));
            var pixel = Marshal.ReadInt32(converted.pixels, center);

            for (var shift = 0; shift < 32; shift += 8)
            {
                await Assert.That((pixel >> shift) & 255).IsEqualTo((int)((expected >> shift) & 255)).Within(tolerance);
            }
        }
        finally
        {
            SDL.SDL_FreeSurface(converted);
            SDL.SDL_FreeSurface(image);
        }
    }

    [Test]
    [Category("PackageSmoke")]
    [Arguments("sfx_s16le.wav")]
    [Arguments("sfx.flac")]
    public async Task Mixer_Decodes_The_Same_Signed_Samples(string file)
    {
        ConfigureHeadlessDrivers();
        var path = MediaPath(file);

        try
        {
            await Assert.That(SDL_mixer.Mix_OpenAudioDevice(44100, SDL.AUDIO_S16LSB, 1, 1024, null, 0)).IsEqualTo(0);
            await CheckSoundAsync(SDL_mixer.Mix_LoadWAV(path));
            await CheckSoundAsync(SDL_mixer.Mix_LoadWAV_RW(SDL.SDL_RWFromFile(path, "rb"), 1));
        }
        finally
        {
            SDL_mixer.Mix_CloseAudio();
            SDL_mixer.Mix_Quit();
            SDL.SDL_Quit();
        }
    }

    private static async Task CheckSoundAsync(Mix_ChunkPtr sound)
    {
        try
        {
            await Assert.That(sound.IsNotNull).IsTrue();
            await Assert.That(sound.alen).IsEqualTo(12719u * sizeof(short));
            await Assert.That(Sample(sound, 0)).IsEqualTo((short)3544);
            await Assert.That(Sample(sound, 1000)).IsEqualTo((short)-1762);
            await Assert.That(Sample(sound, 9999)).IsEqualTo((short)-16645);
        }
        finally
        {
            SDL_mixer.Mix_FreeChunk(sound);
        }

        static short Sample(Mix_ChunkPtr chunk, int index) => MemoryMarshal.Cast<byte, short>(chunk.abuf)[index];
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Mixer_Init_Reports_Expected_Decoder_Surface()
    {
        ConfigureHeadlessDrivers();

        // Core load is enough here; Mix_OpenAudio below exercises the packaged audio path.
        var initResult = SDL.SDL_Init(default);

        try
        {
            await Assert.That(initResult).IsEqualTo(0);

            // Mix_OpenAudio in headless mode relies on SDL's dummy audio driver. Some
            // minimal Linux container images build SDL2 without any audio backend, in
            // which case dummy is not registered and Mix_OpenAudio fails with an opaque
            // "No such audio device". Assert the driver is present so the failure mode is
            // diagnosable per-RID instead of surfacing as a generic Mix_OpenAudio != 0.
            await Assert.That(IsDummyAudioDriverRegistered()).IsTrue();

            const MIX_InitFlags codecs = MIX_InitFlags.MIX_INIT_FLAC | MIX_InitFlags.MIX_INIT_MID | MIX_InitFlags.MIX_INIT_OGG
                | MIX_InitFlags.MIX_INIT_OPUS | MIX_InitFlags.MIX_INIT_MP3 | MIX_InitFlags.MIX_INIT_MOD | MIX_InitFlags.MIX_INIT_WAVPACK;
            await Assert.That(SDL_mixer.Mix_Init(codecs) & codecs).IsEqualTo(codecs);

            var openAudioResult = SDL_mixer.Mix_OpenAudio(
                SDL_mixer.MIX_DEFAULT_FREQUENCY,
                SDL.AUDIO_S16LSB,
                SDL_mixer.MIX_DEFAULT_CHANNELS,
                1024);
            await Assert.That(openAudioResult).IsEqualTo(0);

            var decoders = EnumerateMusicDecoders();
            await Assert.That(decoders.Count > 0).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "OGG")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "OPUS")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "MP3")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "MOD")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "MIDI") || ContainsDecoder(decoders, "MID")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "FLAC")).IsTrue();
            await Assert.That(ContainsDecoder(decoders, "WAVPACK")).IsTrue();
        }
        finally
        {
            SDL_mixer.Mix_CloseAudio();
            SDL_mixer.Mix_Quit();
            SDL.SDL_Quit();
        }
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Ttf_Joins_Arabic_Letters()
    {
        var initResult = SDL_ttf.TTF_Init();

        try
        {
            await Assert.That(initResult).IsEqualTo(0);
            var path = MediaPath("Amiri.ttf");
            await CheckFontAsync(SDL_ttf.TTF_OpenFont(path, 64));
            await CheckFontAsync(SDL_ttf.TTF_OpenFontRW(SDL.SDL_RWFromFile(path, "rb"), 1, 64));
        }
        finally
        {
            SDL_ttf.TTF_Quit();
        }
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Gfx_Fills_The_Circle_And_Clips_Offscreen_Drawing()
    {
        ConfigureHeadlessDrivers();

        SDL_SurfacePtr surface = default;
        SDL_Renderer renderer = default;

        var initResult = SDL.SDL_Init(SDL.SDL_INIT_VIDEO);

        try
        {
            await Assert.That(initResult).IsEqualTo(0);

            surface = SDL.SDL_CreateRGBSurfaceWithFormat(0, GfxSize, GfxSize, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
            await Assert.That(surface.IsNotNull).IsTrue();

            renderer = SDL.SDL_CreateSoftwareRenderer(surface);
            await Assert.That(renderer).IsNotEqualTo(default);

            // Sample away from the rasterized edge, including a point inside the bounding box but outside the circle.
            var visible = await DrawCircleAsync(renderer, 32);
            await Assert.That(visible[(32 * GfxSize) + 32]).IsEqualTo(0xFFE05020u);
            await Assert.That(visible[(36 * GfxSize) + 38]).IsEqualTo(0xFFE05020u);
            await Assert.That(visible[0]).IsEqualTo(0xFF112233u);
            await Assert.That(visible[(43 * GfxSize) + 43]).IsEqualTo(0xFF112233u);

            var clipped = await DrawCircleAsync(renderer, -32);
            await Assert.That(Array.FindIndex(clipped, pixel => pixel != 0xFF112233u)).IsEqualTo(-1);
        }
        finally
        {
            Destroy(surface, renderer);
            SDL.SDL_Quit();
        }
    }

    /// <summary>Through the packaged assembly into the packaged library, and without unsafe code.</summary>
    [Test]
    [Category("PackageSmoke")]
    public async Task Net_Carries_Bytes_Over_A_Loopback_Connection()
    {
        using var connection = new NetLoopback();
        await Assert.That(SDL_net.SDLNet_TCP_Send(connection.Client, [7, 8, 9])).IsEqualTo(3);
        await Assert.That(NetLoopback.Receive(connection.Accepted, 3)).IsEquivalentTo(new byte[] { 7, 8, 9 }, CollectionOrdering.Matching);
    }

    private static async Task<uint[]> DrawCircleAsync(SDL_Renderer renderer, short centerX)
    {
        await Assert.That(SDL.SDL_SetRenderDrawColor(renderer, 0x11, 0x22, 0x33, 255)).IsEqualTo(0);
        await Assert.That(SDL.SDL_RenderClear(renderer)).IsEqualTo(0);
        await Assert.That(SDL2_gfx.filledCircleRGBA(renderer, centerX, 32, 12, 0xE0, 0x50, 0x20, 255)).IsEqualTo(0);

        var pixels = new uint[GfxSize * GfxSize];
        await Assert.That(ReadPixels(renderer, pixels)).IsEqualTo(0);
        return pixels;
    }

    private static void Destroy(SDL_SurfacePtr surface, SDL_Renderer renderer)
    {
        if (renderer != default)
        {
            SDL.SDL_DestroyRenderer(renderer);
        }

        SDL.SDL_FreeSurface(surface);
    }

    private static unsafe int ReadPixels(SDL_Renderer renderer, uint[] pixels)
    {
        var area = new SDL_Rect { w = GfxSize, h = GfxSize };

        fixed (uint* buffer = pixels)
        {
            return SDL.SDL_RenderReadPixels(renderer, area, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888, (nint)buffer, GfxSize * sizeof(uint));
        }
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Linked_Versions_Report_The_Expected_Major()
    {
        // SDL2 family always reports major=2. Specific minor/patch is tracked by
        // the upstream library version plane (manifest.json library_manifests[].vcpkg_version)
        // and validated by PreFlight G14/G15 — we just assert we linked against SDL2, not SDL3.
        await Assert.That(LinkedMajors()).IsEquivalentTo(new byte[] { 2, 2, 2, 2, 2 }, CollectionOrdering.Matching);
    }

    /// <summary>Text, the error path and a callback, each through the packaged assembly into the packaged library.</summary>
    [Test]
    [Category("PackageSmoke")]
    public async Task Core_Carries_Text_An_Error_And_A_Callback()
    {
        ConfigureHeadlessDrivers();
        await Assert.That(SDL.SDL_Init(SDL.SDL_INIT_EVENTS)).IsEqualTo(0);

        try
        {
            await Assert.That(SDL.SDL_VideoInit("no-such-driver")).IsEqualTo(-1);
            await Assert.That(SDL.SDL_GetError()).IsEqualTo("no-such-driver not available");

            // The filter sees each event with its code before SDL queues it; 1 says that SDL did queue it.
            var (seen, queued) = PushThroughFilter(EventCodes);
            await Assert.That(seen).IsEquivalentTo(EventCodes, CollectionOrdering.Matching);
            await Assert.That(queued).IsEquivalentTo(EventCodes.Select(_ => 1), CollectionOrdering.Matching);
        }
        finally
        {
            SDL.SDL_Quit();
        }
    }

    private static byte[] LinkedMajors()
    {
        SDL.SDL_GetVersion(out var core);
        return
        [
            core.major, SDL_image.IMG_Linked_Version().major, SDL_mixer.Mix_Linked_Version().major, SDL_ttf.TTF_Linked_Version().major,
            SDL_net.SDLNet_Linked_Version().major,
        ];
    }

    private static unsafe (List<int> Seen, List<int> Queued) PushThroughFilter(int[] codes)
    {
        List<int> seen = [];
        List<int> queued = [];
        EventFilter filter = (_, sdlEvent) =>
        {
            if (sdlEvent->type == SDL_EventType.SDL_USEREVENT)
            {
                seen.Add(sdlEvent->user.code);
            }

            return 1;
        };
        SDL.SDL_SetEventFilter((delegate* unmanaged[Cdecl]<nint, SDL_Event*, int>)Marshal.GetFunctionPointerForDelegate(filter), 0);

        try
        {
            foreach (var code in codes)
            {
                SDL_Event pushed = default;
                pushed.user.type = SDL_EventType.SDL_USEREVENT;
                pushed.user.code = code;
                queued.Add(SDL.SDL_PushEvent(&pushed));
            }
        }
        finally
        {
            SDL.SDL_SetEventFilter(null, 0);
            GC.KeepAlive(filter);
        }

        return (seen, queued);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate int EventFilter(nint userdata, SDL_Event* sdlEvent);

    [Test]
    [Category("PackageSmoke")]
    public async Task Satellites_Use_The_Same_Core_And_Load_The_Packaged_Files()
    {
        var parameters = TestContext.Parameters;

        if (!parameters.Keys.Any(key => key is "feed" or "first" or "expected-architecture"))
        {
            await Assert.That(await NativeProof.VerifyAsync()).IsNotEmpty();
            return;
        }

        var feed = parameters["feed"].Single();
        await Assert.That(feed).StartsWith("/", StringComparison.Ordinal);
        await Assert.That(RuntimeInformation.ProcessArchitecture.ToString()).IsEqualTo(parameters["expected-architecture"].Single()).IgnoringCase();
        var expected = parameters["first"].Single() == "core" ? CoreVersion() : SDL_image.IMG_Linked_Version();
        await Assert.That(TestContext.GetRequiredCurrent().StateBag["first"]).IsEqualTo(expected);
        var loaded = await NativeProof.VerifyAsync(feed);
        await Assert.That(loaded).IsNotEmpty();
        var outside = loaded.Where(path => !path.StartsWith(AppContext.BaseDirectory, StringComparison.Ordinal));
        await Assert.That(outside).IsEmpty();
    }

    private static string[] EnumerateOutputFileNames()
    {
        var baseDirectory = AppContext.BaseDirectory;
        return [.. Directory
            .EnumerateFiles(baseDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetFileName(path) ?? string.Empty)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private static bool IsCoreNativeAsset(string fileName)
    {
        if (IsWindowsPlatform())
        {
            return string.Equals(fileName, "SDL2.dll", StringComparison.OrdinalIgnoreCase);
        }

        // Unix: libSDL2-<version>.so.* or libSDL2-<version>.dylib.
        // Guard against the `libSDL2_image`/`libSDL2_mixer`/... prefix collision by
        // requiring the character after `libSDL2` to be `-` or `.`, not `_`.
        if (!HasPrefixFollowedBy(fileName, "libSDL2", '-', '.'))
        {
            return false;
        }

        return IsMacOsPlatform()
            ? fileName.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase)
            : ContainsSharedObjectMarker(fileName);
    }

    private static bool IsImageNativeAsset(string fileName)
    {
        if (IsWindowsPlatform())
        {
            return string.Equals(fileName, "SDL2_image.dll", StringComparison.OrdinalIgnoreCase);
        }

        if (!fileName.StartsWith("libSDL2_image", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return IsMacOsPlatform()
            ? fileName.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase)
            : ContainsSharedObjectMarker(fileName);
    }

    private static bool IsMixerNativeAsset(string fileName)
    {
        return IsSatelliteNativeAsset(fileName, "SDL2_mixer.dll", "libSDL2_mixer");
    }

    private static bool IsTtfNativeAsset(string fileName)
    {
        return IsSatelliteNativeAsset(fileName, "SDL2_ttf.dll", "libSDL2_ttf");
    }

    private static bool IsGfxNativeAsset(string fileName)
    {
        return IsSatelliteNativeAsset(fileName, "SDL2_gfx.dll", "libSDL2_gfx");
    }

    private static bool IsSatelliteNativeAsset(string fileName, string windowsFileName, string unixPrefix)
    {
        if (IsWindowsPlatform())
        {
            return string.Equals(fileName, windowsFileName, StringComparison.OrdinalIgnoreCase);
        }

        if (!fileName.StartsWith(unixPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return IsMacOsPlatform()
            ? fileName.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase)
            : ContainsSharedObjectMarker(fileName);
    }

    private static string MediaPath(string file) => Path.Combine(AppContext.BaseDirectory, "media", file);

    private static async Task CheckFontAsync(TTF_Font font)
    {
        try
        {
            await Assert.That(font.IsNotNull).IsTrue();
            await Assert.That(SDL_ttf.TTF_SetFontScriptName(font, "Arab")).IsEqualTo(0);
            await Assert.That(SDL_ttf.TTF_SetFontDirection(font, TTF_Direction.TTF_DIRECTION_RTL)).IsEqualTo(0);
            await Assert.That(Scanline(font, "ممم")).IsEquivalentTo(new byte[] { 0, 1, 1, 1, 1 }, CollectionOrdering.Matching);
            await Assert.That(Scanline(font, "م\u200Cم\u200Cم")).IsEquivalentTo(new byte[] { 0, 1, 0, 1, 0 }, CollectionOrdering.Matching);
        }
        finally
        {
            SDL_ttf.TTF_CloseFont(font);
        }
    }

    private static byte[] Scanline(TTF_Font font, string text)
    {
        var glyphs = SDL_ttf.TTF_RenderUTF8_Solid(font, text, new SDL_Color { r = 255, a = 255 });

        try
        {
            if (glyphs.IsNull || glyphs.w <= 50 || glyphs.h <= 68)
            {
                throw new InvalidOperationException($"Missing Arabic text. {SDL.SDL_GetError()}");
            }

            var row = glyphs.pixels + (68 * glyphs.pitch);
            return [Marshal.ReadByte(row), Marshal.ReadByte(row, 7), Marshal.ReadByte(row, 20), Marshal.ReadByte(row, 35), Marshal.ReadByte(row, 50)];
        }
        finally
        {
            SDL.SDL_FreeSurface(glyphs);
        }
    }

    private static List<string> EnumerateMusicDecoders()
    {
        return [.. Enumerable
            .Range(0, SDL_mixer.Mix_GetNumMusicDecoders())
            .Select(SDL_mixer.Mix_GetMusicDecoder)
            .OfType<string>()];
    }

    private static bool ContainsDecoder(IEnumerable<string> decoders, string expectedFragment)
    {
        return decoders.Any(decoder => ContainsIgnoreCase(decoder, expectedFragment));
    }

    private static bool ContainsIgnoreCase(string value, string expectedFragment)
    {
#if NETFRAMEWORK
        return value.IndexOf(expectedFragment, StringComparison.OrdinalIgnoreCase) >= 0;
#else
        return value.Contains(expectedFragment, StringComparison.OrdinalIgnoreCase);
#endif
    }

    private static void ConfigureHeadlessDrivers()
    {
        // An environment variable wins over a hint of a lower priority.
        SDL.SDL_SetHintWithPriority(SDL.SDL_HINT_VIDEODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
        SDL.SDL_SetHintWithPriority(SDL.SDL_HINT_AUDIODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
    }

    private static bool IsDummyAudioDriverRegistered()
    {
        var count = SDL.SDL_GetNumAudioDrivers();

        for (var i = 0; i < count; i++)
        {
            if (string.Equals(SDL.SDL_GetAudioDriver(i), "dummy", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasPrefixFollowedBy(string value, string prefix, params char[] allowedNextChars)
    {
        if (!value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (value.Length == prefix.Length)
        {
            return false;
        }

        var nextChar = value[prefix.Length];
        return allowedNextChars.Contains(nextChar);
    }

    private static bool IsWindowsPlatform()
    {
#if NET5_0_OR_GREATER
        return OperatingSystem.IsWindows();
#else
        return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
#endif
    }

    private static bool IsMacOsPlatform()
    {
#if NET5_0_OR_GREATER
        return OperatingSystem.IsMacOS();
#else
        return RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
#endif
    }

    private static bool ContainsSharedObjectMarker(string value)
    {
#if NET5_0_OR_GREATER
        return value.Contains(".so", StringComparison.OrdinalIgnoreCase);
#else
        return value.IndexOf(".so", StringComparison.OrdinalIgnoreCase) >= 0;
#endif
    }
}
