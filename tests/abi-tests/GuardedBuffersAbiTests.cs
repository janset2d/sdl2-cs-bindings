using System.Text.Json;
using Janset.SDL2.AbiTests.Infrastructure;
using Janset.SDL2.AbiTests.Infrastructure.Classification;

namespace Janset.SDL2.AbiTests;

public sealed class GuardedBuffersAbiTests
{
    /// <summary>
    /// They need a device or a real screen, so the line of SDL 2.32.10 that keeps to the length stands here in place of a run.
    /// </summary>
    private static readonly Dictionary<string, string> ReadInSource = new(StringComparer.Ordinal)
    {
        ["SDL.SDL_GameControllerGetSensorData"] = "SDL_gamecontroller.c:2634 takes the smaller of num_values and its own array",
        ["SDL.SDL_GameControllerGetSensorDataWithTimestamp"] = "SDL_gamecontroller.c:2634 takes the smaller of num_values and its own array",
        ["SDL.SDL_GameControllerSendEffect"] = "SDL_hidapi_ps3.c:298, SDL_hidapi_ps4.c:866 and SDL_hidapi_ps5.c:1002 copy the smaller of size and their own report",
        ["SDL.SDL_JoystickSendEffect"] = "SDL_hidapi_ps3.c:298, SDL_hidapi_ps4.c:866 and SDL_hidapi_ps5.c:1002 copy the smaller of size and their own report",
        ["SDL.SDL_SensorGetData"] = "SDL_sensor.c:375 takes the smaller of num_values and its own array",
        ["SDL.SDL_SensorGetDataWithTimestamp"] = "SDL_sensor.c:375 takes the smaller of num_values and its own array",
        ["SDL.SDL_SetWindowGammaRamp"] = "SDL_video.c:2939 copies 256 values of each table",
        ["SDL.SDL_UpdateWindowSurfaceRects"] = "SDL_windowsframebuffer.c:106, SDL_x11framebuffer.c:158 and 189, and SDL_video.c:377 for Cocoa and Wayland " +
            "count to numrects. The dummy driver succeeds without reading one",
    };

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Functions_With_A_Span_Should_Stay_Within_It()
    {
        var (output, error, exitCode) = await ChildProcess.RunAsync(GuardedBuffers.Argument);
        await Assert.That(error).Contains(GuardedBuffers.Ready).Because("SDL did not start, so no function ran");
        await Assert.That(exitCode).IsEqualTo(0).Because($"the last function named here left its buffer, or the case failed with the exception behind it:\n{error}");

        var report = JsonSerializer.Deserialize<Dictionary<string, bool>>(output)!;

        await Assert.That(report.Where(function => !function.Value).Select(function => function.Key).Except(ReadInSource.Keys, StringComparer.Ordinal))
            .IsEmpty()
            .Because("the call never got as far as the buffer. Give it what it needs in GuardedBuffers, or name the line of SDL that keeps to the length");
        await Assert.That(ReadInSource.Keys.Except(report.Keys, StringComparer.Ordinal))
            .IsEmpty()
            .Because("no such function takes a span any more");
    }
}
