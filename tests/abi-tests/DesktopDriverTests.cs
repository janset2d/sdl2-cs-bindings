using System.Diagnostics;
using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Needs the servers, the programs and the two pipes of the job linux-desktop in release.yml. An ordinary run leaves these tests out.</summary>
[Explicit]
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class DesktopDriverTests
{
    private const int Width = 200;
    private const int Height = 120;
    private const int SampleRate = 48_000;

    /// <summary>A pipe that gets nothing in this time gets nothing at all: the sound went somewhere else.</summary>
    private static readonly TimeSpan PipeLimit = TimeSpan.FromSeconds(10);

    [Test]
    [Arguments("x11", "software")]
    [Arguments("x11", "opengl")]
    [Arguments("wayland", "software")]
    [Arguments("wayland", "opengl")]
    [Category(AbiCategories.SdlRender)]
    public async Task SdlRenderPresent_Should_Show_The_Picture_On_The_Screen(string videoDriver, string renderDriver)
    {
        using CancellationTokenSource seen = new();
        var window = Task.Factory.StartNew(() => ShowWindow(videoDriver, renderDriver, seen.Token), default, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        var pixels = 0;
        (string? VideoDriver, string RenderDriver) used;

        try
        {
            // The screen shows a picture some time after the program gave it away. The number of looks only ends a wait for nothing.
            for (var look = 0; look < 500 && pixels != Width * Height && !window.IsCompleted; look++)
            {
                pixels = await CountPixelsOnScreenAsync(videoDriver);
            }
        }
        finally
        {
            // SDL belongs to the next test only when the window is gone. What went wrong in the window comes before what the camera says.
            await seen.CancelAsync();
            used = await window;
        }

        await Assert.That(used).IsEqualTo((videoDriver, renderDriver));
        await Assert.That(pixels).IsEqualTo(Width * Height).Because("the whole window has the color on the screen, and nothing else has it");
    }

    /// <summary>No sample of the tone is zero. So silence that a busy machine puts in between is no loss, and a lost sample is still one.</summary>
    [Test]
    [Arguments("pulseaudio")]
    [Arguments("alsa")]
    [Category(AbiCategories.SdlAudio)]
    public async Task SdlQueueAudio_Should_Bring_Every_Sample_Out_Of_The_Driver(string audioDriver)
    {
        var tone = Enumerable.Range(0, SampleRate).SelectMany(index => new[] { (short)(1_000 + (index % 20_000)), (short)(-1_000 - (index % 20_000)) }).ToArray();
        using SdlDriverScope driver = new("SDL_AUDIODRIVER", audioDriver);
        using SdlSubsystemScope subsystem = new(SDL_INIT_AUDIO);

        var heard = await PlayAsync(tone, Path.Combine(Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR")!, $"{audioDriver}.pcm"));

        await Assert.That(SDL_GetCurrentAudioDriver()).IsEqualTo(audioDriver);
        await Assert.That(heard).IsEquivalentTo(tone, CollectionOrdering.Matching);
    }

    /// <summary>The Korean engine of ibus makes one syllable of three keys and gives it away with the fourth. Without ibus the letter g arrives.</summary>
    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task SdlTextInput_Should_Come_From_The_Input_Method()
    {
        using SdlDriverScope driver = new("SDL_VIDEODRIVER", "x11");
        using SdlSubsystemScope subsystem = new(SDL_INIT_VIDEO);
        var window = SDL_CreateWindow("Janset text", 0, 0, Width, Height, default);

        try
        {
            SDL_StartTextInput();
            _ = WaitFor(SDL_EventType.SDL_WINDOWEVENT, static e => e.window.@event == SDL_WindowEventID.SDL_WINDOWEVENT_FOCUS_GAINED);
            using var keyboard = Process.Start("/usr/bin/xdotool", "key g k s r");
            await keyboard.WaitForExitAsync();
            var text = WaitFor(SDL_EventType.SDL_TEXTINPUT, static _ => true).text;

            await Assert.That(text.GetText()).IsEqualTo("\uD55C");
        }
        finally
        {
            SDL_DestroyWindow(window);
        }
    }

    /// <summary>These cases run in a child process, which takes the driver from the environment.</summary>
    [Test]
    [Arguments("x11", nameof(GraphicsHandleAbiTests.GlContext_Should_Make_Current_And_Detach))]
    [Arguments("x11", nameof(GraphicsHandleAbiTests.VulkanSurface_Should_Write_Within_The_Guarded_Output))]
    [Arguments("x11", nameof(GraphicsHandleAbiTests.WindowInfo_Should_Give_The_Handle_Of_The_Window))]
    [Arguments("wayland", nameof(GraphicsHandleAbiTests.GlContext_Should_Make_Current_And_Detach))]
    [Arguments("wayland", nameof(GraphicsHandleAbiTests.VulkanSurface_Should_Write_Within_The_Guarded_Output))]
    [Category(AbiCategories.SdlVideo)]
    public async Task GraphicsCase_Should_Pass_On_A_Real_Screen(string videoDriver, string name)
    {
        Environment.SetEnvironmentVariable("SDL_VIDEODRIVER", videoDriver);
        GraphicsHandleAbiTests cases = new();
        await (name switch
        {
            nameof(cases.GlContext_Should_Make_Current_And_Detach) => cases.GlContext_Should_Make_Current_And_Detach(),
            nameof(cases.VulkanSurface_Should_Write_Within_The_Guarded_Output) => cases.VulkanSurface_Should_Write_Within_The_Guarded_Output(),
            _ => cases.WindowInfo_Should_Give_The_Handle_Of_The_Window(),
        });
    }

    private static SDL_Event WaitFor(SDL_EventType type, Func<SDL_Event, bool> isWanted)
    {
        while (SDL_WaitEventTimeout(out var received, 10_000) != 0)
        {
            if (received.type == type && isWanted(received))
            {
                return received;
            }
        }

        throw new InvalidOperationException($"{type} did not arrive.");
    }

    /// <summary>OpenGL belongs to the thread that made the window, so one thread does everything until the picture was seen.</summary>
    private static (string? VideoDriver, string RenderDriver) ShowWindow(string videoDriver, string renderDriver, CancellationToken seen)
    {
        using SdlDriverScope video = new("SDL_VIDEODRIVER", videoDriver);
        using SdlDriverScope render = new("SDL_RENDER_DRIVER", renderDriver);
        using SdlSubsystemScope subsystem = new(SDL_INIT_VIDEO);
        var window = SDL_CreateWindow("Janset picture", 0, 0, Width, Height, default);
        var renderer = SDL_CreateRenderer(window, -1, default);

        try
        {
            Check(SDL_GetRendererInfo(renderer, out var info) == 0);

            while (!seen.IsCancellationRequested)
            {
                Check(SDL_SetRenderDrawColor(renderer, 200, 30, 90, SDL_ALPHA_OPAQUE) == 0 && SDL_RenderClear(renderer) == 0);
                SDL_RenderPresent(renderer);
                SDL_PumpEvents();
                SDL_Delay(10);
            }

            return (SDL_GetCurrentVideoDriver(), NameOf(info));
        }
        finally
        {
            SDL_DestroyRenderer(renderer);
            SDL_DestroyWindow(window);
        }
    }

    private static unsafe string NameOf(SDL_RendererInfo info) => SdlUtf8.FromNullTerminated(info.name);

    /// <summary>Another program takes the picture, so it comes from the display server and not from SDL: a header, then three bytes for each pixel.</summary>
    private static async Task<int> CountPixelsOnScreenAsync(string videoDriver)
    {
        var (program, arguments) = videoDriver == "x11" ? ("/usr/bin/import", "-window root -depth 8 ppm:-") : ("/usr/bin/grim", "-t ppm -");
        using var camera = Process.Start(new ProcessStartInfo(program, arguments) { UseShellExecute = false, RedirectStandardOutput = true })!;
        using MemoryStream output = new();
        await camera.StandardOutput.BaseStream.CopyToAsync(output);
        await camera.WaitForExitAsync();

        if (camera.ExitCode != 0)
        {
            throw new InvalidOperationException($"{program} took no picture of the screen.");
        }

        var picture = output.ToArray();
        var first = picture.AsSpan().IndexOf("\n255\n"u8) + 5;
        return Enumerable.Range(0, (picture.Length - first) / 3).Count(pixel => picture.AsSpan(first + (pixel * 3)) is [200, 30, 90, ..]);
    }

    /// <summary>What the driver plays comes out of a pipe. It is open for writing too, so that no end waits for the other one.</summary>
    private static async Task<short[]> PlayAsync(short[] tone, string path)
    {
        using FileStream pipe = new(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite, bufferSize: 0);
        var device = SDL_OpenAudioDevice(null, 0, new SDL_AudioSpec { freq = SampleRate, format = AUDIO_S16LSB, channels = 2, samples = 1024 }, out _, 0);
        Check(device != 0);
        Check(SDL_QueueAudio(device, MemoryMarshal.AsBytes(tone.AsSpan())) == 0);
        SDL_PauseAudioDevice(device, 0);
        List<short> heard = [];
        var block = new byte[4096];
        var silentBlocks = 0;

        // Ten seconds of silence after SDL gave the last sample away: the rest is lost.
        while (heard.Count < tone.Length && silentBlocks < 10 * SampleRate * 2 * sizeof(short) / block.Length)
        {
            await FillAsync(block, pipe).WaitAsync(PipeLimit);
            var before = heard.Count;
            heard.AddRange(MemoryMarshal.Cast<byte, short>(block).ToArray().Where(sample => sample != 0));
            silentBlocks = heard.Count == before && SDL_GetQueuedAudioSize(device) == 0 ? silentBlocks + 1 : 0;
        }

        // A driver closes only while somebody reads, and PulseAudio writes nothing after that. So a frame of our own, louder than the tone, marks the end.
        var closing = Task.Run(async () =>
        {
            SDL_CloseAudioDevice(device);
            await pipe.WriteAsync((byte[])[0xFF, 0x7F, 0xFF, 0x7F]);
        });
        int count;

        do
        {
            count = await pipe.ReadAsync(block).AsTask().WaitAsync(PipeLimit);
        }
        while (!MemoryMarshal.Cast<byte, short>(block.AsSpan(0, count)).Contains(short.MaxValue));

        await closing;
        return [.. heard];
    }

    private static async Task FillAsync(byte[] block, FileStream pipe) => await pipe.ReadExactlyAsync(block);

    private static void Check(bool succeeded)
    {
        if (!succeeded)
        {
            throw new InvalidOperationException(SdlError.Current);
        }
    }
}
