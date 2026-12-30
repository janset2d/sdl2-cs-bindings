/*
 * Native Smoke Test — Hybrid Static Validation
 *
 * Validates that all SDL2 satellite libraries and their baked-in codecs
 * are functional at runtime. Runs in two modes:
 *
 *   Headless (default):  No display, no audio device. Uses SDL dummy drivers.
 *                        Decodes fixtures by path and stream, then checks pixels and samples.
 *                        Suitable for CI and automated validation.
 *
 *   Interactive:         Real display + audio. Opens a window and draws shapes and text.
 *                        Build with -DSMOKE_INTERACTIVE=ON or use the *-interactive preset.
 *                        Suitable for local debugging (F5 in IDE).
 *
 * Exit code 0 = all tests passed. Non-zero = failure count.
 */

#include <SDL.h>
#include <SDL2_gfxPrimitives.h>
#include <SDL2_imageFilter.h>
#include <SDL2_rotozoom.h>
#include <SDL_image.h>
#include <SDL_mixer.h>
#include <SDL_ttf.h>
#include <SDL_net.h>

#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#else
#include <unistd.h>
#endif

/* SDL's build only warns when the headers of a desktop library are missing, or when it finds no more than a static copy. */
#if defined(__linux__) \
    && !(defined(SDL_AUDIO_DRIVER_ALSA_DYNAMIC) && defined(SDL_AUDIO_DRIVER_PULSEAUDIO_DYNAMIC) \
        && defined(SDL_VIDEO_DRIVER_X11_DYNAMIC) && defined(SDL_VIDEO_DRIVER_WAYLAND_DYNAMIC) && defined(HAVE_DBUS_DBUS_H))
#error "SDL does not open ALSA, PulseAudio, X11, Wayland and D-Bus at run time. Are their development packages installed?"
#endif

/* ------------------------------------------------------------------ */
/* Test result tracking                                                */
/* ------------------------------------------------------------------ */

static int g_pass = 0;
static int g_fail = 0;

static void test_ok(const char *name)
{
    printf("  [PASS] %s\n", name);
    g_pass++;
}

static void test_fail(const char *name, const char *reason)
{
    printf("  [FAIL] %s — %s\n", name, reason);
    g_fail++;
}

#define CHECK(name, cond) \
    do { if (cond) test_ok(name); else test_fail(name, SDL_GetError()); } while(0)

#define CHECK_REASON(name, cond, reason) \
    do { if (cond) test_ok(name); else test_fail(name, reason); } while(0)

#define CHECK_FLAG(name, result, flag) \
    do { if ((result) & (flag)) test_ok(name); else test_fail(name, SDL_GetError()); } while(0)

static int contains_ignore_case(const char *text, const char *needle)
{
    size_t index = 0;
    size_t needle_length = 0;

    if (text == NULL || needle == NULL)
    {
        return 0;
    }

    needle_length = strlen(needle);
    if (needle_length == 0)
    {
        return 1;
    }

    for (; text[index] != '\0'; index++)
    {
        size_t offset = 0;
        while (offset < needle_length && text[index + offset] != '\0')
        {
            char left = text[index + offset];
            char right = needle[offset];

            if (left >= 'A' && left <= 'Z')
            {
                left = (char)(left - 'A' + 'a');
            }

            if (right >= 'A' && right <= 'Z')
            {
                right = (char)(right - 'A' + 'a');
            }

            if (left != right)
            {
                break;
            }

            offset++;
        }

        if (offset == needle_length)
        {
            return 1;
        }
    }

    return 0;
}

static int has_music_decoder(const char *expected_fragment)
{
    int decoder_index = 0;
    int decoder_count = Mix_GetNumMusicDecoders();

    for (decoder_index = 0; decoder_index < decoder_count; decoder_index++)
    {
        const char *decoder_name = Mix_GetMusicDecoder(decoder_index);
        if (contains_ignore_case(decoder_name, expected_fragment))
        {
            return 1;
        }
    }

    return 0;
}

/* ------------------------------------------------------------------ */
/* SDL2 Core                                                           */
/* ------------------------------------------------------------------ */

static void test_sdl2_core(void)
{
    printf("\n=== SDL2 Core ===\n");

#ifndef SMOKE_INTERACTIVE
    /* An environment variable wins over a hint of a lower priority. */
    SDL_SetHintWithPriority(SDL_HINT_VIDEODRIVER, "dummy", SDL_HINT_OVERRIDE);
    SDL_SetHintWithPriority(SDL_HINT_AUDIODRIVER, "dummy", SDL_HINT_OVERRIDE);
#endif

    int rc = SDL_Init(SDL_INIT_AUDIO | SDL_INIT_TIMER | SDL_INIT_VIDEO);
    CHECK("SDL_Init(AUDIO|TIMER|VIDEO)", rc == 0);

    SDL_version ver;
    SDL_GetVersion(&ver);
    printf("  SDL version: %d.%d.%d\n", ver.major, ver.minor, ver.patch);
}

/* ------------------------------------------------------------------ */
/* SDL2_image — codecs and pixels                                      */
/* ------------------------------------------------------------------ */

static char *base_path;

static const char *media_path(const char *file)
{
    static char path[2048];
    int length = SDL_snprintf(path, sizeof(path), "%smedia/%s", base_path, file);
    if (length < 0 || (size_t)length >= sizeof(path))
    {
        fprintf(stderr, "Media path too long: %smedia/%s\n", base_path, file);
        exit(EXIT_FAILURE);
    }
    return path;
}

static SDL_Surface *picture(const char *path, int stream)
{
    SDL_Surface *loaded = stream ? IMG_Load_RW(SDL_RWFromFile(path, "rb"), 1) : IMG_Load(path);
    if (!loaded) return NULL;

    SDL_Surface *surface = SDL_ConvertSurfaceFormat(loaded, SDL_PIXELFORMAT_RGBA8888, 0);
    SDL_FreeSurface(loaded);
    return surface;
}

/* Exercise a UTF-8 filename even when the checkout is entirely ASCII. */
static SDL_Surface *png_copy(int stream)
{
#ifdef _WIN32
    WCHAR dir[MAX_PATH + 1], name[MAX_PATH];
    char path[4 * MAX_PATH] = {0};
    DWORD length = GetTempPathW(SDL_arraysize(dir), dir);
    if (!length || length >= SDL_arraysize(dir) || !GetTempFileNameW(dir, L"\u0131\u015f\u0131", 0, name))
        return NULL;
    WideCharToMultiByte(CP_UTF8, 0, name, -1, path, sizeof(path), NULL, NULL);
#else
    char path[] = "/tmp/\xc4\xb1\xc5\x9f\xc4\xb1k-XXXXXX";
    int fd = mkstemp(path);
    if (fd == -1) return NULL;
    close(fd);
#endif
    size_t size;
    void *png = SDL_LoadFile(media_path("sdl/sample.png"), &size);
    SDL_RWops *out = png ? SDL_RWFromFile(path, "wb") : NULL;
    int ok = out && SDL_RWwrite(out, png, 1, size) == size;
    if (out && SDL_RWclose(out)) ok = 0;
    SDL_free(png);
    SDL_Surface *surface = ok ? picture(path, stream) : NULL;
#ifdef _WIN32
    DeleteFileW(name);
#else
    remove(path);
#endif
    return surface;
}

static Uint32 pixel(SDL_Surface *surface, int x, int y)
{
    return ((Uint32 *)((Uint8 *)surface->pixels + y * surface->pitch))[x];
}

static int matches(Uint32 actual, Uint32 expected, int tolerance)
{
    for (int shift = 0; shift < 32; shift += 8)
    {
        int delta = (int)((actual >> shift) & 255) - (int)((expected >> shift) & 255);
        if (SDL_abs(delta) > tolerance)
            return 0;
    }
    return 1;
}

typedef struct {
    const char *file;
    int tolerance, width, height, x, y;
    Uint32 first, center;
} Picture;

static int check_picture(SDL_Surface *surface, SDL_Surface *bmp, const Picture *item)
{
    if (item->width)
        return surface->w == item->width && surface->h == item->height &&
               matches(pixel(surface, item->x, item->y), item->first, item->tolerance) &&
               matches(pixel(surface, surface->w / 2, surface->h / 2), item->center, item->tolerance);

    if (surface->w != bmp->w || surface->h != bmp->h)
        return 0;
    for (int y = 0; y < bmp->h; ++y)
        for (int x = 0; x < bmp->w; ++x)
            if (!matches(pixel(surface, x, y), pixel(bmp, x, y), item->tolerance))
                return 0;
    return 1;
}

static void test_pictures(void)
{
    /* Peak errors against BMP were 7 (JPEG) and 10 (AVIF). Reference points
       differed by up to 4 between decoders. Tolerances are per RGBA channel. */
    static const Picture cases[] = {
        {"sdl/sample.tif", 0},
        {"sdl/sample.webp", 0},
        {"sdl/sample.jpg", 10},
        {"sdl/sample.avif", 14},
        {"png/basn3p04.png", 0, 32, 32, 10, 10, 0x77ff00ff, 0x00ffffff},
        {"png/ibasn6a08.png", 0, 32, 32, 10, 10, 0xc0ff0652, 0x04ff0083},
        {"png/basn2c16.png", 0, 32, 32, 21, 21, 0x52525aff, 0x7b7b08ff},
        {"go/video-001.q50.420.progressive.jpeg", 6, 150, 103, 50, 34, 0x953600ff, 0xa15001ff},
        {"go/video-005.gray.q50.jpeg", 6, 150, 103, 50, 34, 0x7f7f7fff, 0x3b3b3bff},
        {"go/blue-purple-pink.lossy.webp", 6, 150, 100, 50, 33, 0x344576ff, 0xada2adff},
        {"go/gopher-doc.with-alpha.lossless.webp", 0, 75, 100, 25, 33, 0x000000cf, 0x00000001},
        {"go/bw-deflate.tiff", 0, 153, 55, 121, 0, 0x000000ff, 0xffffffff},
        {"tiff/quad-tile.jpg.tiff", 6, 512, 384, 128, 96, 0xc32838ff, 0x7aeccaff},
        {"avif/abc_color_irot_alpha_irot.avif", 6, 512, 256, 128, 64, 0xffffff80, 0x000000ff},
        {"avif/colors-animated-12bpc-keyframes-0-2-3.avif", 6, 64, 64, 21, 21, 0xff78ffff, 0xff78ffff},
    };
    for (int stream = 0; stream <= 1; ++stream)
    {
        printf("  Pictures by %s\n", stream ? "stream" : "file");
        SDL_Surface *bmp = picture(media_path("sdl/sample.bmp"), stream);
        CHECK("BMP reference", bmp && bmp->w == 23 && bmp->h == 42 && pixel(bmp, 11, 21) == 0x964f1aff);
        if (!bmp)
            continue;
        SDL_Surface *png = png_copy(stream);
        const Picture lossless = {0};
        CHECK_REASON("PNG with UTF-8 name", png && check_picture(png, bmp, &lossless),
                     png ? "Unexpected dimensions or pixels" : IMG_GetError());
        SDL_FreeSurface(png);
        for (size_t i = 0; i < SDL_arraysize(cases); ++i)
        {
            SDL_Surface *surface = picture(media_path(cases[i].file), stream);
            CHECK_REASON(cases[i].file, surface && check_picture(surface, bmp, &cases[i]),
                         surface ? "Unexpected dimensions or pixels" : IMG_GetError());
            SDL_FreeSurface(surface);
        }
        SDL_FreeSurface(bmp);
    }
}

static void test_sdl2_image(void)
{
    printf("\n=== SDL2_image ===\n");

    int flags = IMG_INIT_PNG | IMG_INIT_JPG | IMG_INIT_WEBP | IMG_INIT_TIF | IMG_INIT_AVIF;
    int result = IMG_Init(flags);

    CHECK_FLAG("IMG_Init: PNG",  result, IMG_INIT_PNG);
    CHECK_FLAG("IMG_Init: JPEG", result, IMG_INIT_JPG);
    CHECK_FLAG("IMG_Init: WebP", result, IMG_INIT_WEBP);
    CHECK_FLAG("IMG_Init: TIFF", result, IMG_INIT_TIF);
    CHECK_FLAG("IMG_Init: AVIF", result, IMG_INIT_AVIF);

    const SDL_version *img_ver = IMG_Linked_Version();
    printf("  SDL_image version: %d.%d.%d\n", img_ver->major, img_ver->minor, img_ver->patch);

    test_pictures();
}

/* ------------------------------------------------------------------ */
/* SDL2_mixer — codecs and samples                                     */
/* ------------------------------------------------------------------ */

static int dummy_audio_driver_present(void)
{
    int driver_count = SDL_GetNumAudioDrivers();
    int index = 0;
    for (index = 0; index < driver_count; index++)
    {
        const char *name = SDL_GetAudioDriver(index);
        if (name != NULL && SDL_strcasecmp(name, "dummy") == 0)
        {
            return 1;
        }
    }

    return 0;
}

typedef struct {
    int hz, rms, amplitude;
} Tone;

typedef struct {
    const char *file;
    int rate, channels, frames;
    SDL_AudioFormat format;
    Uint32 checksum;
    int start;
    Tone tones[6];
    const char *instrument;
} Sound;

/* Measure the component at the expected frequency with the Goertzel recurrence. */
static int check_tone(const Sound *item, const Sint16 *samples, int channel)
{
    Tone tone = item->tones[channel];
    int count = item->rate / 10 * (item->instrument ? 3 : 1);
    if (item->start + count > item->frames) return 0;
    double k = 2 * SDL_cos(2 * M_PI * tone.hz / item->rate);
    double energy = 0, a = 0, b = 0;
    for (int i = 0; i < count; ++i)
    {
        double x = samples[(item->start + i) * item->channels + channel];
        double next = x + k * a - b;
        energy += x * x;
        b = a;
        a = next;
    }
    double rms = SDL_sqrt(energy / count);
    double amplitude = 2 * SDL_sqrt(a * a + b * b - k * a * b) / count;
    /* Windows x86/x64 and Linux x64 differed by <0.01. Independent Opus decodes
       differed by 7.5 RMS and 11.8 amplitude. Cap the margin for the weak LFE tone. */
    int tolerance = item->instrument ? 2 : SDL_min(16, tone.amplitude / 4);
    if (SDL_fabs(rms - tone.rms) <= tolerance && SDL_fabs(amplitude - tone.amplitude) <= tolerance)
        return 1;

    printf("  channel %d: RMS %.3f, %d Hz amplitude %.3f\n", channel, rms, tone.hz, amplitude);
    return 0;
}

static int check_sound(const Sound *item, const Mix_Chunk *chunk)
{
    Uint32 bytes = item->frames * item->channels * (SDL_AUDIO_BITSIZE(item->format) / 8);
    if (chunk->alen != bytes)
    {
        printf("  got %u bytes, expected %u\n", chunk->alen, bytes);
        return 0;
    }
    if (item->checksum)
    {
        /* FNV-1a over the complete little-endian PCM from an independent FFmpeg decode. */
        Uint32 hash = 2166136261u;
        for (Uint32 i = 0; i < bytes; ++i)
            hash = (hash ^ chunk->abuf[i]) * 16777619u;
        if (hash != item->checksum)
            printf("  PCM checksum %08x, expected %08x\n", hash, item->checksum);
        return hash == item->checksum;
    }
    if (item->channels > (int)SDL_arraysize(item->tones) || item->format != AUDIO_S16LSB)
        return 0;
    for (int c = 0; c < item->channels; ++c)
        if (!item->tones[c].hz || !check_tone(item, (const Sint16 *)chunk->abuf, c))
            return 0;
    return 1;
}

static void test_sounds(void)
{
    /* Exact frame counts include decoder padding. */
    static const Sound cases[] = {
        {"chrome/sfx_u8.wav", 44100, 1, 12719, AUDIO_U8, 0x578a5fe1},
        {"chrome/sfx_s16le.wav", 44100, 1, 12719, AUDIO_S16LSB, 0x38101d43},
        {"chrome/sfx_f32le.wav", 44100, 1, 12719, AUDIO_F32LSB, 0x8f3bcf87},
        /* dr_flac returns signed 16-bit samples for this 24-bit input. */
        {"chrome/sfx.flac", 44100, 1, 12719, AUDIO_S16LSB, 0x38101d43},
        {"wavpack/mono8.wv", 48000, 1, 24000, AUDIO_U8, 0x7e3461c9},
        {"wavpack/stereo16.wv", 48000, 2, 24000, AUDIO_S16LSB, 0x12984d36},
        {"chrome/sfx.mp3", 44100, 1, 11025, AUDIO_S16LSB, 0, 0, {{220,17348,24531}}},
        {"chrome/sfx.ogg", 44100, 1, 15435, AUDIO_S16LSB, 0, 0, {{220,17471,24706}}},
        {"ray/target.ogg", 22050, 2, 44100, AUDIO_S16LSB, 0, 13230, {{494,11528,13859},{494,11528,13859}}},
        {"chrome/sfx-opus.ogg", 48000, 1, 13844, AUDIO_S16LSB, 0, 0, {{220,17355,24536}}},
        /* The low-pass LFE channel has a weak residual peak at 352 Hz. */
        {"audiojs/surround.opus", 48000, 6, 9600, AUDIO_S16LSB, 0, 0,
            {{220,2294,3240},{330,2300,3250},{440,2301,3252},{352,70,38},{660,2326,3289},{770,2322,3282}}},
#ifdef __linux__
        /* Linux x64, middle 300 ms of the half-second note. */
        {"midi/a4.mid", 44100, 1, 22050, AUDIO_S16LSB, 0, 4410, {{442,2721,2923}}, "midi/Whistle.cfg"},
#endif
    };
    for (size_t i = 0; i < SDL_arraysize(cases); ++i)
    {
        const Sound *item = &cases[i];
        const char *label = item->instrument ? item->instrument : item->file;
        if (item->instrument && !Mix_SetTimidityCfg(media_path(item->instrument)))
        {
            test_fail(label, Mix_GetError());
            continue;
        }
        if (Mix_OpenAudioDevice(item->rate, item->format, item->channels, 1024, NULL, 0))
        {
            test_fail(label, Mix_GetError());
            continue;
        }
        const char *path = media_path(item->file);
        for (int stream = 0; stream <= 1; ++stream)
        {
            Mix_Chunk *chunk = stream ? Mix_LoadWAV_RW(SDL_RWFromFile(path, "rb"), 1) : Mix_LoadWAV(path);
            CHECK_REASON(label, chunk && check_sound(item, chunk),
                         !chunk ? Mix_GetError() : stream ? "Wrong stream samples" : "Wrong file samples");
            Mix_FreeChunk(chunk);
        }
        Mix_CloseAudio();
    }
}

/* ModPlug loops. Inspect a bounded prefix instead of decoding into an unbounded chunk. */
enum { TRACKER_BLOCKS = 24 };
typedef struct {
    SDL_sem *ready;
    int blocks, peak;
} Recording;

static void SDLCALL record_peak(void *data, Uint8 *bytes, int length)
{
    Recording *recording = data;
    if (recording->blocks >= TRACKER_BLOCKS) return;
    for (int i = 0; i < length / 2; ++i)
    {
        int value = SDL_abs(((Sint16 *)bytes)[i]);
        if (value > recording->peak)
            recording->peak = value;
    }
    if (++recording->blocks == TRACKER_BLOCKS)
        SDL_SemPost(recording->ready);
}

static int tracker_peak(Mix_Music *music, int peak)
{
    Recording recording = {SDL_CreateSemaphore(0), 0, 0};
    if (!recording.ready) return 0;
    Mix_PauseAudio(1);
    Mix_SetPostMix(record_peak, &recording);
    int ok = Mix_PlayMusic(music, 0) == 0;
    Mix_PauseAudio(0);
    ok = ok && SDL_SemWaitTimeout(recording.ready, 5000) == 0;
    Mix_SetPostMix(NULL, NULL);
    Mix_HaltMusic();
    SDL_DestroySemaphore(recording.ready);
    /* S3M peaks at 3445 on x86 and 3446 on x64. */
    int matches_peak = SDL_abs(recording.peak - peak) <= 2;
    if (!matches_peak)
        printf("  tracker peak %d, expected %d\n", recording.peak, peak);
    return ok && matches_peak;
}

static void test_music(void)
{
    static const struct {
        const char *file, *title;
        int seconds, peak;
    } cases[] = {
        /* ModPlug reports whole seconds. */
        {"mpt/test.mod", "MOD_Test___________X", 0, 11624},
        {"mpt/test.s3m", "S3M_Test__________________X", 2, 3446},
        /* OpenMPT's XM parser fixture is silent by design. */
        {"mpt/test.xm", "Test Module", 9, 0},
#ifndef __linux__
        {"midi/a4.mid", NULL, 0, 0},
#endif
    };
    if (Mix_OpenAudioDevice(MIX_DEFAULT_FREQUENCY, MIX_DEFAULT_FORMAT, MIX_DEFAULT_CHANNELS, 1024, NULL, 0))
    {
        test_fail("Open tracker audio", Mix_GetError());
        return;
    }
    for (size_t i = 0; i < SDL_arraysize(cases); ++i)
    {
        const char *path = media_path(cases[i].file);
        for (int stream = 0; stream <= 1; ++stream)
        {
            Mix_Music *music = stream ? Mix_LoadMUS_RW(SDL_RWFromFile(path, "rb"), 1) : Mix_LoadMUS(path);
            int valid = music && Mix_GetMusicType(music) == (cases[i].title ? MUS_MOD : MUS_MID);
            if (valid && cases[i].title)
                valid = !SDL_strcmp(Mix_GetMusicTitleTag(music), cases[i].title) &&
                        Mix_MusicDuration(music) == cases[i].seconds &&
                        (!cases[i].peak || tracker_peak(music, cases[i].peak));
            CHECK_REASON(cases[i].file, valid, music ? "Wrong music type, title, duration or peak" : Mix_GetError());
            Mix_FreeMusic(music);
        }
    }
    Mix_CloseAudio();
}

static void test_sdl2_mixer(void)
{
    printf("\n=== SDL2_mixer ===\n");

    int flags = MIX_INIT_FLAC | MIX_INIT_MOD | MIX_INIT_MP3 | MIX_INIT_OGG | MIX_INIT_MID | MIX_INIT_OPUS | MIX_INIT_WAVPACK;
    int result = Mix_Init(flags);

    CHECK_FLAG("Mix_Init: FLAC",       result, MIX_INIT_FLAC);
    CHECK_FLAG("Mix_Init: OGG Vorbis", result, MIX_INIT_OGG);
    CHECK_FLAG("Mix_Init: Opus",       result, MIX_INIT_OPUS);
    CHECK_FLAG("Mix_Init: MP3",        result, MIX_INIT_MP3);
    CHECK_FLAG("Mix_Init: MOD",        result, MIX_INIT_MOD);
    CHECK_FLAG("Mix_Init: MIDI",       result, MIX_INIT_MID);
    CHECK_FLAG("Mix_Init: WavPack",    result, MIX_INIT_WAVPACK);

    /* Mix_OpenAudio in headless mode relies on SDL's dummy audio driver.
       Some minimal Linux containers build SDL2 without any audio backend, in which case
       dummy is not registered and Mix_OpenAudio fails with an opaque
       "No such audio device" error. Assert the driver is present explicitly so the
       failure mode is diagnosable when it happens on a new triplet. */
    CHECK_REASON("SDL audio dummy driver registered",
                 dummy_audio_driver_present(),
                 "SDL2 was built without the dummy audio backend; Mix_OpenAudio will fail on this RID.");

    {
        int audio_rc = Mix_OpenAudio(MIX_DEFAULT_FREQUENCY, MIX_DEFAULT_FORMAT, MIX_DEFAULT_CHANNELS, 1024);
        CHECK("Mix_OpenAudio", audio_rc == 0);
    }

    const SDL_version *mix_ver = Mix_Linked_Version();
    printf("  SDL_mixer version: %d.%d.%d\n", mix_ver->major, mix_ver->minor, mix_ver->patch);

    {
        int decoder_index = 0;
        int decoder_count = Mix_GetNumMusicDecoders();

        printf("  Music decoders (%d):", decoder_count);
        for (decoder_index = 0; decoder_index < decoder_count; decoder_index++)
        {
            const char *decoder_name = Mix_GetMusicDecoder(decoder_index);
            printf(" %s", decoder_name != NULL ? decoder_name : "<null>");
        }
        printf("\n");

        CHECK_REASON("Mix music decoders discovered", decoder_count > 0, "No SDL_mixer music decoders reported");
        CHECK_REASON("Mix decoder: OGG", has_music_decoder("OGG"), "OGG decoder missing");
        CHECK_REASON("Mix decoder: Opus", has_music_decoder("OPUS"), "Opus decoder missing");
        CHECK_REASON("Mix decoder: MP3", has_music_decoder("MP3"), "MP3 decoder missing");
        CHECK_REASON("Mix decoder: MOD", has_music_decoder("MOD"), "MOD decoder missing");
        CHECK_REASON("Mix decoder: FLAC", has_music_decoder("FLAC"), "FLAC decoder missing");
        CHECK_REASON("Mix decoder: MIDI", has_music_decoder("MIDI") || has_music_decoder("MID"), "MIDI decoder missing");
        CHECK_REASON("Mix decoder: WavPack", has_music_decoder("WAVPACK"), "WavPack decoder missing");
    }

    Mix_CloseAudio();
#ifndef SMOKE_INTERACTIVE
    test_sounds();
    test_music();
#endif
}

/* ------------------------------------------------------------------ */
/* SDL2_ttf                                                            */
/* ------------------------------------------------------------------ */

static void test_joining(int stream)
{
    const char *path = media_path("hb/Amiri.ttf");
    TTF_Font *font = stream ? TTF_OpenFontRW(SDL_RWFromFile(path, "rb"), 1, 64) : TTF_OpenFont(path, 64);
    if (!font || TTF_SetFontScriptName(font, "Arab") || TTF_SetFontDirection(font, TTF_DIRECTION_RTL))
    {
        test_fail("Open Arabic font", TTF_GetError());
        if (font) TTF_CloseFont(font);
        return;
    }

    /* Three meems. The connecting stroke crosses two gaps on the same scanline. */
    const SDL_Color white = {255, 255, 255, 255};
    const char *texts[] = {"\xd9\x85\xd9\x85\xd9\x85", "\xd9\x85\xe2\x80\x8c\xd9\x85\xe2\x80\x8c\xd9\x85"};
    for (int separated = 0; separated <= 1; ++separated)
    {
        SDL_Surface *glyphs = TTF_RenderUTF8_Solid(font, texts[separated], white);
        int valid = glyphs && glyphs->w > 50 && glyphs->h > 68;
        if (valid)
        {
            Uint8 *row = (Uint8 *)glyphs->pixels + 68 * glyphs->pitch;
            valid = !row[0] && row[7] && row[35] && row[20] == !separated && row[50] == !separated;
        }
        CHECK_REASON(separated ? "Separate meems" : "Joined meems", valid,
                     glyphs ? "Unexpected ink or gap" : TTF_GetError());
        SDL_FreeSurface(glyphs);
    }
    TTF_CloseFont(font);
}

static void test_sdl2_ttf(void)
{
    printf("\n=== SDL2_ttf ===\n");

    int rc = TTF_Init();
    CHECK("TTF_Init (FreeType + HarfBuzz)", rc == 0);
    if (rc == 0)
    {
        test_joining(0);
        test_joining(1);
    }

    const SDL_version *ttf_ver = TTF_Linked_Version();
    printf("  SDL_ttf version: %d.%d.%d\n", ttf_ver->major, ttf_ver->minor, ttf_ver->patch);
}

/* ------------------------------------------------------------------ */
/* SDL2_gfx                                                            */
/* ------------------------------------------------------------------ */

static void check_gfx_circle(SDL_Renderer *renderer, Sint16 center_x, SDL_bool visible)
{
    const SDL_Rect area = { 0, 0, 64, 64 };
    Uint32 pixels[64][64] = { 0 };

    if (SDL_SetRenderDrawColor(renderer, 0x11, 0x22, 0x33, 255) != 0 || SDL_RenderClear(renderer) != 0)
    {
        test_fail("Clear gfx target", SDL_GetError());
        return;
    }

    if (filledCircleRGBA(renderer, center_x, 32, 12, 0xe0, 0x50, 0x20, 255) != 0)
    {
        test_fail("SDL2_gfx filledCircleRGBA", SDL_GetError());
        return;
    }

    if (SDL_RenderReadPixels(renderer, &area, SDL_PIXELFORMAT_ARGB8888, pixels, sizeof(pixels[0])) != 0)
    {
        test_fail("Read gfx target", SDL_GetError());
        return;
    }

    /* The window framebuffer may not store alpha. Sample away from the rasterized edge. */
    if (visible)
    {
        CHECK_REASON("SDL2_gfx filledCircleRGBA interior",
                     (pixels[32][32] & 0xffffff) == 0xe05020 && (pixels[36][38] & 0xffffff) == 0xe05020,
                     "Expected the fill color inside the circle");
        CHECK_REASON("SDL2_gfx filledCircleRGBA exterior",
                     (pixels[0][0] & 0xffffff) == 0x112233 && (pixels[43][43] & 0xffffff) == 0x112233,
                     "Expected the background outside the circle");
        return;
    }

    for (int y = 0; y < area.h; y++)
    {
        for (int x = 0; x < area.w; x++)
        {
            if ((pixels[y][x] & 0xffffff) != 0x112233)
            {
                test_fail("SDL2_gfx off-screen circle", "Expected an unchanged background");
                return;
            }
        }
    }
    test_ok("SDL2_gfx off-screen circle");
}

static void test_gfx_pixels(SDL_Renderer *renderer)
{
    const SDL_Rect area = {0, 0, 64, 64};
    SDL_Surface *surface = SDL_CreateRGBSurfaceWithFormat(0, area.w, area.h, 32, SDL_PIXELFORMAT_RGBA8888);
    if (!surface)
    {
        test_fail("Create gfx surface", SDL_GetError());
        return;
    }

    if (SDL_SetRenderDrawColor(renderer, 0x11, 0x22, 0x33, 255) || SDL_RenderClear(renderer) ||
        boxRGBA(renderer, 3, 20, 9, 36, 0x12, 0x45, 0x78, 255) ||
        lineRGBA(renderer, 13, 4, 23, 14, 0x23, 0x56, 0x89, 255) ||
        filledTrigonRGBA(renderer, 32, 8, 48, 8, 40, 24, 0x34, 0x67, 0x9a, 255) ||
        stringRGBA(renderer, 4, 45, "A", 0x45, 0x78, 0xab, 255) ||
        SDL_RenderReadPixels(renderer, &area, SDL_PIXELFORMAT_RGBA8888, surface->pixels, surface->pitch))
    {
        test_fail("Draw and read gfx pixels", SDL_GetError());
        SDL_FreeSurface(surface);
        return;
    }
    CHECK("Box", pixel(surface, 6, 25) == 0x124578ff && pixel(surface, 25, 6) == 0x112233ff);
    CHECK("Line", pixel(surface, 18, 9) == 0x235689ff && pixel(surface, 18, 10) == 0x112233ff);
    CHECK("Triangle", pixel(surface, 40, 15) == 0x34679aff && pixel(surface, 33, 20) == 0x112233ff);
    CHECK("Text", pixel(surface, 7, 45) == 0x4578abff && pixel(surface, 4, 45) == 0x112233ff);

    SDL_Surface *turned = rotateSurface90Degrees(surface, 1);
    CHECK("Clockwise rotation", turned && turned->w == area.h && turned->h == area.w &&
                                pixel(turned, 38, 6) == 0x124578ff && pixel(turned, 6, 25) == 0x112233ff);
    SDL_FreeSurface(turned);

    Uint32 inverted = 0;
    Uint32 source = pixel(surface, 6, 25);
    CHECK("Invert pixel", !SDL_imageFilterBitNegation((Uint8 *)&source, (Uint8 *)&inverted, sizeof(source)) &&
                          inverted == 0xedba8700);
    SDL_FreeSurface(surface);
}

static void test_sdl2_gfx(void)
{
    printf("\n=== SDL2_gfx ===\n");

    SDL_Window *window = SDL_CreateWindow(
        "native-smoke-gfx",
        SDL_WINDOWPOS_UNDEFINED,
        SDL_WINDOWPOS_UNDEFINED,
        64,
        64,
        SDL_WINDOW_HIDDEN);
    CHECK("SDL_CreateWindow (gfx headless)", window != NULL);

    if (window == NULL)
    {
        return;
    }

    SDL_Renderer *renderer = SDL_CreateRenderer(window, -1, SDL_RENDERER_SOFTWARE);
    CHECK("SDL_CreateRenderer (gfx headless)", renderer != NULL);

    if (renderer != NULL)
    {
        check_gfx_circle(renderer, 32, SDL_TRUE);
        check_gfx_circle(renderer, -32, SDL_FALSE);
        test_gfx_pixels(renderer);
        SDL_RenderPresent(renderer);
        SDL_DestroyRenderer(renderer);
    }

    SDL_DestroyWindow(window);
}

/* ------------------------------------------------------------------ */
/* SDL2_net                                                            */
/* ------------------------------------------------------------------ */

static int loopback(void)
{
    UDPsocket socket = SDLNet_UDP_Open(0);
    UDPpacket *packet = SDLNet_AllocPacket(4);
    SDLNet_SocketSet set = SDLNet_AllocSocketSet(1);
    int ok = 0;
    IPaddress *local = socket ? SDLNet_UDP_GetPeerAddress(socket, -1) : NULL;
    if (local && packet && set && SDLNet_UDP_AddSocket(set, socket) == 1 &&
        !SDLNet_ResolveHost(&packet->address, "127.0.0.1", 0))
    {
        packet->address.port = local->port;
        SDL_memcpy(packet->data, "Jnet", 4);
        packet->len = 4;
        if (SDLNet_UDP_Send(socket, -1, packet) == 1 && SDLNet_CheckSockets(set, 5000) == 1)
        {
            SDL_memset(packet->data, 0, 4);
            ok = SDLNet_UDP_Recv(socket, packet) == 1 && packet->len == 4 && !SDL_memcmp(packet->data, "Jnet", 4);
        }
    }
    if (set) SDLNet_FreeSocketSet(set);
    if (packet) SDLNet_FreePacket(packet);
    SDLNet_UDP_Close(socket);
    return ok;
}

static void test_sdl2_net(void)
{
    printf("\n=== SDL2_net ===\n");

    int rc = SDLNet_Init();
    CHECK("SDLNet_Init", rc == 0);
    if (rc == 0) CHECK("UDP loopback", loopback());

    const SDL_version *net_ver = SDLNet_Linked_Version();
    printf("  SDL_net version: %d.%d.%d\n", net_ver->major, net_ver->minor, net_ver->patch);
}

/* ------------------------------------------------------------------ */
/* Interactive mode — visual/audio test                                */
/* ------------------------------------------------------------------ */

#ifdef SMOKE_INTERACTIVE
static void test_interactive(void)
{
    printf("\n=== Interactive Mode ===\n");

    if (SDL_Init(SDL_INIT_VIDEO) != 0) {
        test_fail("SDL_Init(VIDEO)", SDL_GetError());
        return;
    }

    SDL_Window *win = SDL_CreateWindow(
        "Janset.SDL2 — Native Smoke Test",
        SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED,
        800, 600, SDL_WINDOW_SHOWN);
    CHECK("SDL_CreateWindow", win != NULL);

    if (!win) return;

    SDL_Renderer *renderer = SDL_CreateRenderer(win, -1, SDL_RENDERER_ACCELERATED);
    CHECK("SDL_CreateRenderer", renderer != NULL);

    if (renderer) {
        /* Draw something with SDL2_gfx to prove it works */
        SDL_SetRenderDrawColor(renderer, 30, 30, 46, 255);
        SDL_RenderClear(renderer);
        filledCircleRGBA(renderer, 400, 300, 100, 137, 180, 250, 255);
        stringRGBA(renderer, 300, 420, "Janset.SDL2 Hybrid Static - All satellites OK", 200, 200, 200, 255);
        SDL_RenderPresent(renderer);
    }

    printf("  Window open — press any key or wait 3 seconds...\n");
    SDL_Delay(3000);

    if (renderer) SDL_DestroyRenderer(renderer);
    SDL_DestroyWindow(win);
    test_ok("Interactive window lifecycle");
}
#endif

/* ------------------------------------------------------------------ */
/* Main                                                                */
/* ------------------------------------------------------------------ */

int write_binding_layout(const char *path);

int main(int argc, char *argv[])
{
    printf("Janset.SDL2 Native Smoke Test\n");
    printf("Mode: %s\n",
#ifdef SMOKE_INTERACTIVE
        "INTERACTIVE (real display + audio)"
#else
        "HEADLESS (dummy drivers, CI-safe)"
#endif
    );

#ifdef __linux__
    /* The environment takes precedence over Mix_SetTimidityCfg. */
    unsetenv("TIMIDITY_CFG");
#endif
    test_sdl2_core();
    base_path = SDL_GetBasePath();
    if (!base_path)
    {
        test_fail("Locate media", SDL_GetError());
        SDL_Quit();
        return 1;
    }
    test_sdl2_image();
    test_sdl2_mixer();
    test_sdl2_ttf();
    test_sdl2_gfx();
    test_sdl2_net();

#ifdef SMOKE_INTERACTIVE
    test_interactive();
#endif

    /* Cleanup */
    SDL_free(base_path);
    SDLNet_Quit();
    TTF_Quit();
    Mix_Quit();
    IMG_Quit();
    SDL_Quit();

    /* Summary */
    printf("\n=== Summary ===\n");
    printf("  Passed: %d\n", g_pass);
    printf("  Failed: %d\n", g_fail);
    printf("  Result: %s\n", g_fail == 0 ? "ALL PASS" : "SOME FAILURES");

    if (g_fail == 0 && argc == 2 && !write_binding_layout(argv[1])) {
        fprintf(stderr, "Could not write native layout measurements: %s\n", SDL_GetError());
        return 1;
    }
    return g_fail;
}
