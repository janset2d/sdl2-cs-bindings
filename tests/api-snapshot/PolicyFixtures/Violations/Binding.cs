using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.Violations;

/// <summary>A family class with public C long members and host-frozen constants.</summary>
public static unsafe class Binding
{
    public const ushort AUDIO_S16SYS = 0x8010;

    public const int SDL_BYTEORDER = 1234;

    public static ushort MIX_DEFAULT_FORMAT => AUDIO_S16SYS;

    public static int SDL_FLOATWORDORDER { get; } = SDL_BYTEORDER;

    public static int AUDIO_U16SYS => AUDIO_HIDDENSYS;

    private static int AUDIO_HIDDENSYS => SDL_BYTEORDER;

    public static CLong ReturnLong() => default;

    public static void TakeUnsignedLongPointer(CULong* value) => *value = default;
}
