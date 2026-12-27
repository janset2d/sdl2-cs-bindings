using System;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_SetWindowsMessageHook"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowsMessageHook([NativeTypeName("SDL_WindowsMessageHook")] delegate* unmanaged[Cdecl]<nint, nint, uint, ulong, long, void> callback, [NativeTypeName("void*")] nint userdata);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_Direct3D9GetAdapterIndex"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Direct3D9GetAdapterIndex(int displayIndex);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_RenderGetD3D9Device"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("IDirect3DDevice9*")]
        public static extern nint SDL_RenderGetD3D9Device(SDL_Renderer renderer);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_RenderGetD3D11Device"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("ID3D11Device*")]
        public static extern nint SDL_RenderGetD3D11Device(SDL_Renderer renderer);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_RenderGetD3D12Device"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("ID3D12Device*")]
        public static extern nint SDL_RenderGetD3D12Device(SDL_Renderer renderer);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_DXGIGetOutputInfo"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_DXGIGetOutputInfo(int displayIndex, int* adapterIndex, int* outputIndex);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_DXGIGetOutputInfo(int, out int, out int)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static SDL_bool SDL_DXGIGetOutputInfo(int displayIndex, out int adapterIndex, out int outputIndex)
        {
            int adapterIndexValue = default;
            int outputIndexValue = default;
            var result = SDL_DXGIGetOutputInfo(displayIndex, &adapterIndexValue, &outputIndexValue);
            adapterIndex = adapterIndexValue;
            outputIndex = outputIndexValue;
            return result;
        }
    }
    #nullable restore
}
