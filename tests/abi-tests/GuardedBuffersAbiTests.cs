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
        ["SDL_GameControllerGetSensorData"] = "SDL_gamecontroller.c:2634 takes the smaller of num_values and its own array",
        ["SDL_GameControllerGetSensorDataWithTimestamp"] = "SDL_gamecontroller.c:2634 takes the smaller of num_values and its own array",
        ["SDL_SensorGetData"] = "SDL_sensor.c:375 takes the smaller of num_values and its own array",
        ["SDL_SensorGetDataWithTimestamp"] = "SDL_sensor.c:375 takes the smaller of num_values and its own array",
        ["SDL_SetWindowGammaRamp"] = "SDL_video.c:2939 copies 256 values of each table",
        ["SDL_UpdateWindowSurfaceRects"] = "SDL_windowsframebuffer.c:106 and SDL_x11framebuffer.c:158 count to numrects, the dummy driver reads nothing",
    };

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Functions_With_A_Span_Should_Stay_Within_It()
    {
        var (output, error, exitCode) = await ChildProcess.RunAsync(GuardedBuffers.Argument);
        await Assert.That(exitCode).IsEqualTo(0).Because($"SDL left the buffer of the last function named here:\n{error}");

        using var report = JsonDocument.Parse(output);
        var succeeded = Names(report, nameof(GuardedBuffers.Report.Succeeded));
        var failed = Names(report, nameof(GuardedBuffers.Report.Failed));

        await Assert.That(failed.Except(ReadInSource.Keys, StringComparer.Ordinal))
            .IsEmpty()
            .Because("the call never got as far as the buffer. Give it what it needs in GuardedBuffers, or name the line of SDL that keeps to the length");
        await Assert.That(ReadInSource.Keys.Except(succeeded.Concat(failed), StringComparer.Ordinal))
            .IsEmpty()
            .Because("no such function takes a span any more");
    }

    private static List<string> Names(JsonDocument report, string list) =>
        report.RootElement.GetProperty(list).Deserialize<List<string>>() ?? [];
}
