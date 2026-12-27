using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    public enum SDL_WinRT_Path : int
    {
        SDL_WINRT_PATH_INSTALLED_LOCATION,
        SDL_WINRT_PATH_LOCAL_FOLDER,
        SDL_WINRT_PATH_ROAMING_FOLDER,
        SDL_WINRT_PATH_TEMP_FOLDER,
    }

    public enum SDL_WinRT_DeviceFamily : int
    {
        SDL_WINRT_DEVICEFAMILY_UNKNOWN,
        SDL_WINRT_DEVICEFAMILY_DESKTOP,
        SDL_WINRT_DEVICEFAMILY_MOBILE,
        SDL_WINRT_DEVICEFAMILY_XBOX,
    }

    #nullable enable
    public static partial class SDL
    {

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const wchar_t *")]
        public static safe partial nint SDL_WinRTGetFSPathUNICODE(SDL_WinRT_Path pathType);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2", EntryPoint = "SDL_WinRTGetFSPathUTF8")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_WinRTGetFSPathUTF8Ptr(SDL_WinRT_Path pathType);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        public static string? SDL_WinRTGetFSPathUTF8(SDL_WinRT_Path pathType)
        {
            unsafe
            {
                var result = (nint)SDL_WinRTGetFSPathUTF8Ptr(pathType);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_WinRT_DeviceFamily SDL_WinRTGetDeviceFamily();
    }
    #nullable restore
}
