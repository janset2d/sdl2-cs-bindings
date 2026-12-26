namespace Janset.SDL2.LayoutProof;

internal static class LayoutExpectations
{
    internal const string GuidSubstitution = "SDL2/SDL_GUID.alignment: native 1, managed 4";

    internal static string[] For(string stage, string rid, string assetFramework)
    {
        if (assetFramework is not ("net472" or "netstandard2.0" or "net10.0" or "net11.0") ||
            (!rid.StartsWith("win-", StringComparison.Ordinal) && assetFramework == "net472"))
        {
            throw new InvalidDataException($"Unsupported asset {assetFramework} for {rid}.");
        }

        if (stage is not ("characterize" or "audio-repaired" or "qualify"))
        {
            throw new InvalidDataException($"Unknown layout stage {stage}.");
        }

        var discrepancies = (rid, stage) switch
        {
            ("win-x64" or "win-arm64", _) or ("win-x86", "qualify") => [],
            ("win-x86", "characterize" or "audio-repaired") => WindowsX86Events,
            ("linux-x64" or "linux-arm64" or "osx-x64" or "osx-arm64", _) => [],
            _ => throw new InvalidDataException($"Unknown layout RID {rid}.")
        };

        return [.. discrepancies.Append(GuidSubstitution).OrderBy(value => value, StringComparer.Ordinal)];
    }

    private static readonly string[] WindowsX86Events =
    [
        "SDL2/SDL_ControllerSensorEvent.alignment: native 4, managed 8",
        "SDL2/SDL_ControllerSensorEvent.size: native 36, managed 40",
        "SDL2/SDL_ControllerSensorEvent.stride: native 36, managed 40",
        "SDL2/SDL_ControllerSensorEvent.timestamp_us.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_ControllerSensorEvent.timestamp_us.offset: native 28, managed 32",
        "SDL2/SDL_DollarGestureEvent.alignment: native 4, managed 8",
        "SDL2/SDL_DollarGestureEvent.gestureId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_DollarGestureEvent.touchId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.alignment: native 4, managed 8",
        "SDL2/SDL_Event.csensor.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.csensor.extent: native 36, managed 40",
        "SDL2/SDL_Event.csensor.naturalAlignment: native 4, managed 8",
        "SDL2/SDL_Event.csensor.timestamp_us.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.csensor.timestamp_us.offset: native 28, managed 32",
        "SDL2/SDL_Event.dgesture.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.dgesture.gestureId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.dgesture.naturalAlignment: native 4, managed 8",
        "SDL2/SDL_Event.dgesture.touchId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.mgesture.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.mgesture.extent: native 36, managed 40",
        "SDL2/SDL_Event.mgesture.naturalAlignment: native 4, managed 8",
        "SDL2/SDL_Event.mgesture.touchId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.sensor.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.sensor.extent: native 44, managed 48",
        "SDL2/SDL_Event.sensor.naturalAlignment: native 4, managed 8",
        "SDL2/SDL_Event.sensor.timestamp_us.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.sensor.timestamp_us.offset: native 36, managed 40",
        "SDL2/SDL_Event.tfinger.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.tfinger.fingerId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Event.tfinger.naturalAlignment: native 4, managed 8",
        "SDL2/SDL_Event.tfinger.touchId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Finger.alignment: native 4, managed 8",
        "SDL2/SDL_Finger.id.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_Finger.size: native 20, managed 24",
        "SDL2/SDL_Finger.stride: native 20, managed 24",
        "SDL2/SDL_MultiGestureEvent.alignment: native 4, managed 8",
        "SDL2/SDL_MultiGestureEvent.size: native 36, managed 40",
        "SDL2/SDL_MultiGestureEvent.stride: native 36, managed 40",
        "SDL2/SDL_MultiGestureEvent.touchId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_SensorEvent.alignment: native 4, managed 8",
        "SDL2/SDL_SensorEvent.size: native 44, managed 48",
        "SDL2/SDL_SensorEvent.stride: native 44, managed 48",
        "SDL2/SDL_SensorEvent.timestamp_us.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_SensorEvent.timestamp_us.offset: native 36, managed 40",
        "SDL2/SDL_TouchFingerEvent.alignment: native 4, managed 8",
        "SDL2/SDL_TouchFingerEvent.fingerId.effectiveAlignment: native 4, managed 8",
        "SDL2/SDL_TouchFingerEvent.touchId.effectiveAlignment: native 4, managed 8",
    ];
}
