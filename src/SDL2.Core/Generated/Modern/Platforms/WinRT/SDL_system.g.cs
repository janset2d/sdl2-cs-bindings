using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_Path"]/*'/>
    public enum SDL_WinRT_Path : int
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_Path.SDL_WINRT_PATH_INSTALLED_LOCATION"]/*'/>
        SDL_WINRT_PATH_INSTALLED_LOCATION,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_Path.SDL_WINRT_PATH_LOCAL_FOLDER"]/*'/>
        SDL_WINRT_PATH_LOCAL_FOLDER,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_Path.SDL_WINRT_PATH_ROAMING_FOLDER"]/*'/>
        SDL_WINRT_PATH_ROAMING_FOLDER,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_Path.SDL_WINRT_PATH_TEMP_FOLDER"]/*'/>
        SDL_WINRT_PATH_TEMP_FOLDER,
    }

    /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_DeviceFamily"]/*'/>
    public enum SDL_WinRT_DeviceFamily : int
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_DeviceFamily.SDL_WINRT_DEVICEFAMILY_UNKNOWN"]/*'/>
        SDL_WINRT_DEVICEFAMILY_UNKNOWN,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_DeviceFamily.SDL_WINRT_DEVICEFAMILY_DESKTOP"]/*'/>
        SDL_WINRT_DEVICEFAMILY_DESKTOP,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_DeviceFamily.SDL_WINRT_DEVICEFAMILY_MOBILE"]/*'/>
        SDL_WINRT_DEVICEFAMILY_MOBILE,
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRT_DeviceFamily.SDL_WINRT_DEVICEFAMILY_XBOX"]/*'/>
        SDL_WINRT_DEVICEFAMILY_XBOX,
    }

    #nullable enable
    public static unsafe partial class SDL
    {

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRTGetFSPathUNICODE"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const wchar_t *")]
        public static partial nint SDL_WinRTGetFSPathUNICODE(SDL_WinRT_Path pathType);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRTGetFSPathUTF8"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2", EntryPoint = "SDL_WinRTGetFSPathUTF8")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_WinRTGetFSPathUTF8Ptr(SDL_WinRT_Path pathType);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRTGetFSPathUTF8(SDL_WinRT_Path)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        public static string? SDL_WinRTGetFSPathUTF8(SDL_WinRT_Path pathType)
        {
            var result = (nint)SDL_WinRTGetFSPathUTF8Ptr(pathType);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_WinRTGetDeviceFamily"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows10.0.10240.0")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_WinRT_DeviceFamily SDL_WinRTGetDeviceFamily();
    }
    #nullable restore
}
