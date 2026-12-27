using System.Runtime.InteropServices;

namespace Janset.SDL2;

/// <summary>An array of bytes that SDL allocated for the caller.</summary>
internal static class NativeBytes
{
    /// <summary>Gives the memory back also when .NET has no array of that length.</summary>
    public static byte[] CopyAndFree(nint memory, uint length)
    {
        try
        {
            var bytes = new byte[length];

            if (length > 0)
            {
                Marshal.Copy(memory, bytes, 0, bytes.Length);
            }

            return bytes;
        }
        finally
        {
            SDL.SDL_free(memory);
        }
    }
}
