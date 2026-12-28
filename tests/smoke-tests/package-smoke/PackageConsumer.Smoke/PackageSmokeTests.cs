using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;
using TUnit.Assertions.Enums;

namespace PackageConsumer.Smoke;

/// <summary>
/// Shipping-graph smoke. Each test asserts one step of the package validation
/// integration spine:
///
/// 1. Native assets land in the consumer's output directory.
/// 2. SDL_Init / SDL_Quit cycle succeeds (loader finds the native binary).
/// 3. Linked versions report expected upstream values.
///
/// Runs per TFM via TUnit + Microsoft Testing Platform. Invoke via Cake
/// (per-TFM <c>dotnet test --filter Category=PackageSmoke -f &lt;tfm&gt;</c>), not directly.
/// </summary>
[NotInParallel]
public sealed class PackageSmokeTests
{
    private const int GfxSize = 64;

    private static readonly int[] EventCodes = [7, 8, 9];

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
        var initResult = SDL.SDL_Init(0);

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
    public async Task Image_Png_Fixture_Loads_Successfully()
    {
        var imageResult = SDL_image.IMG_Init(IMG_InitFlags.IMG_INIT_PNG);

        try
        {
            await Assert.That(imageResult & IMG_InitFlags.IMG_INIT_PNG).IsEqualTo(IMG_InitFlags.IMG_INIT_PNG);
            await Assert.That(LoadsImage(GetPngFixturePath())).IsTrue();
        }
        finally
        {
            SDL_image.IMG_Quit();
        }
    }

    [Test]
    [Category("PackageSmoke")]
    public async Task Mixer_Init_Reports_Expected_Decoder_Surface()
    {
        ConfigureHeadlessDrivers();

        // Core load is enough here; Mix_OpenAudio below exercises the packaged audio path.
        var initResult = SDL.SDL_Init(0);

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
    public async Task Ttf_Init_Succeeds()
    {
        var initResult = SDL_ttf.TTF_Init();

        try
        {
            await Assert.That(initResult).IsEqualTo(0);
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

    /// <summary>
    /// Linux / macOS: the harvest pipeline ships symlink chains (e.g.
    /// <c>libSDL2.so → libSDL2-2.0.so.0 → libSDL2-2.0.so.0.&lt;patch&gt;</c>) via
    /// via native.tar.gz because NuGet cannot represent symlinks directly
    /// (NuGet/Home#12136). The
    /// consumer-side extraction target in <c>buildTransitive/Janset.SDL2.Native.Common.targets</c>
    /// uses shell <c>tar -xzf</c>, which preserves symlinks on POSIX by default.
    ///
    /// Asserting the short-name loader alias (libSDL2.so / libSDL2.dylib) exists AND is
    /// a symlink pins the whole chain: if the archive extracted as plain files (or the
    /// target did not fire at all) the alias would either be missing or be a regular
    /// file with identical content to the real library — both scenarios would break
    /// dlopen's SONAME-based resolution on Linux and leave the test red.
    ///
    /// Windows has no equivalent expectation — the payload ships as plain *.dll files
    /// through the standard runtimes/&lt;rid&gt;/native/ auto-copy, so the test short-circuits
    /// to success.
    /// </summary>
#if NET6_0_OR_GREATER
    [Test]
    [Category("PackageSmoke")]
    public async Task Native_Symlink_Chain_Preserved_On_Unix()
    {
        if (IsWindowsPlatform())
        {
            return;
        }

        var baseDirectory = AppContext.BaseDirectory;
        var aliasName = IsMacOsPlatform() ? "libSDL2.dylib" : "libSDL2.so";
        var candidates = Directory
            .EnumerateFiles(baseDirectory, aliasName, SearchOption.AllDirectories)
            .ToList();

        await Assert.That(candidates.Count > 0).IsTrue();

        var aliasPath = candidates[0];
        var info = new FileInfo(aliasPath);

        // If the alias is a regular file (not a symlink), the archive was extracted
        // without symlink preservation — the whole point of native.tar.gz is lost.
        // File.ResolveLinkTarget returns non-null only for actual symlinks; both
        // relative and absolute targets are accepted.
        var linkTarget = info.ResolveLinkTarget(returnFinalTarget: false);
        await Assert.That(linkTarget).IsNotNull();

        // Walk to the final file. Must be a regular file, non-zero length, co-located
        // with the alias (or a compatible SONAME file in the same directory) — this
        // pins the extraction actually populated the real binary, not just the chain.
        var finalTarget = info.ResolveLinkTarget(returnFinalTarget: true);
        await Assert.That(finalTarget).IsNotNull();
        await Assert.That(finalTarget!.Exists).IsTrue();
        await Assert.That(((FileInfo)finalTarget).Length > 0).IsTrue();
    }
#endif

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

    private static string GetPngFixturePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "TestAssets", "janset2d-sdl-min.png");
    }

    private static bool LoadsImage(string path)
    {
        var surface = SDL_image.IMG_Load(path);
        var loaded = surface.IsNotNull;
        SDL.SDL_FreeSurface(surface);
        return loaded;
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
