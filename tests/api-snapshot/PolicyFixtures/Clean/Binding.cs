using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.Clean;

/// <summary>A family class the binding policy accepts: a public import, a private C long demotion and a byte-order constant.</summary>
public static class Binding
{
    public const int SDL_LIL_ENDIAN = 1234;

    [DllImport("policy-fixture", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    public static extern nint Open(nint userdata);

    public static long Count(long value) => CountNative(new CLong((nint)value)).Value;

    [DllImport("policy-fixture", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern CLong CountNative(CLong value);
}
