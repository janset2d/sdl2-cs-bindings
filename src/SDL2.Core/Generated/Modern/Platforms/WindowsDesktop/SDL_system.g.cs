using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_SetWindowsMessageHook([NativeTypeName("SDL_WindowsMessageHook")] delegate* unmanaged[Cdecl]<nint, nint, uint, ulong, long, void> callback, [NativeTypeName("void*")] nint userdata);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_Direct3D9GetAdapterIndex(int displayIndex);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("IDirect3DDevice9*")]
        public static safe partial nint SDL_RenderGetD3D9Device(SDL_Renderer renderer);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("ID3D11Device*")]
        public static safe partial nint SDL_RenderGetD3D11Device(SDL_Renderer renderer);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("ID3D12Device*")]
        public static safe partial nint SDL_RenderGetD3D12Device(SDL_Renderer renderer);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_DXGIGetOutputInfo(int displayIndex, int* adapterIndex, int* outputIndex);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static SDL_bool SDL_DXGIGetOutputInfo(int displayIndex, out int adapterIndex, out int outputIndex)
        {
            unsafe
            {
                int adapterIndexValue = default;
                int outputIndexValue = default;
                var result = SDL_DXGIGetOutputInfo(displayIndex, &adapterIndexValue, &outputIndexValue);
                adapterIndex = adapterIndexValue;
                outputIndex = outputIndexValue;
                return result;
            }
        }
    }
    #nullable restore
}
