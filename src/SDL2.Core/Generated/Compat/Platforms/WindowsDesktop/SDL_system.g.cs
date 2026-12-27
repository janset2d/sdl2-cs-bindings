using System;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{

    #nullable enable
    public delegate void SDL_WindowsMessageHook(nint hWnd, uint message, ulong wParam, long lParam);

    public static unsafe partial class SDL
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_SetWindowsMessageHook"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowsMessageHook([NativeTypeName("SDL_WindowsMessageHook")] delegate* unmanaged[Cdecl]<nint, nint, uint, ulong, long, void> callback, [NativeTypeName("void*")] nint userdata);
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_SetWindowsMessageHook(SDL_WindowsMessageHook?)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        public static void SDL_SetWindowsMessageHook(SDL_WindowsMessageHook? callback)
        {
            if (callback is null)
            {
                SDL_SetWindowsMessageHook(null, 0);
                SDL_SetWindowsMessageHookCallbacks.Current = null;
                return;
            }

            SDL_SetWindowsMessageHookCallbacks.Current = callback;
            SDL_SetWindowsMessageHook(SDL_SetWindowsMessageHookCallbacks.Pointer, 0);
        }
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        private static class SDL_SetWindowsMessageHookCallbacks
        {
            internal static volatile SDL_WindowsMessageHook? Current;
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(nint userdata, nint hWnd, uint message, ulong wParam, long lParam);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, nint, uint, ulong, long, void> Pointer => (delegate* unmanaged[Cdecl]<nint, nint, uint, ulong, long, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static void Run(nint userdata, nint hWnd, uint message, ulong wParam, long lParam)
            {
                try
                {
                    Current?.Invoke(hWnd, message, wParam, lParam);
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_SetWindowsMessageHook", error);
                    throw;
                }
            }
        }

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
