using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SYSWM_TYPE"]/*'/>
    public enum SDL_SYSWM_TYPE : int
    {
        SDL_SYSWM_UNKNOWN,
        SDL_SYSWM_WINDOWS,
        SDL_SYSWM_X11,
        SDL_SYSWM_DIRECTFB,
        SDL_SYSWM_COCOA,
        SDL_SYSWM_UIKIT,
        SDL_SYSWM_WAYLAND,
        SDL_SYSWM_MIR,
        SDL_SYSWM_WINRT,
        SDL_SYSWM_ANDROID,
        SDL_SYSWM_VIVANTE,
        SDL_SYSWM_OS2,
        SDL_SYSWM_HAIKU,
        SDL_SYSWM_KMSDRM,
        SDL_SYSWM_RISCOS,
    }

    /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_SysWMinfo
    {
        public SDL_version version;

        public SDL_SYSWM_TYPE subsystem;

        [NativeTypeName("__AnonymousRecord_SDL_syswm_L230_C5")]
        public _info_e__Union info;

        [StructLayout(LayoutKind.Explicit)]
        public unsafe partial struct _info_e__Union
        {
            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L233_C9")]
            public _win_e__Struct win;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L241_C9")]
            public _winrt_e__Struct winrt;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L247_C9")]
            public _x11_e__Struct x11;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L262_C9")]
            public _cocoa_e__Struct cocoa;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L276_C9")]
            public _uikit_e__Struct uikit;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L293_C9")]
            public _wl_e__Struct wl;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L314_C9")]
            public _android_e__Struct android;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_syswm_L338_C9")]
            public _kmsdrm_e__Struct kmsdrm;

            [FieldOffset(0)]
            [NativeTypeName("Uint8[64]")]
            public fixed byte dummy[64];

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _win_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.win.window"]/*'/>
                [NativeTypeName("HWND")]
                public nint window;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.win.hdc"]/*'/>
                [NativeTypeName("HDC")]
                public nint hdc;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.win.hinstance"]/*'/>
                [NativeTypeName("HINSTANCE")]
                public nint hinstance;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _winrt_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.winrt.window"]/*'/>
                [NativeTypeName("IInspectable*")]
                public nint window;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _x11_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.x11.display"]/*'/>
                [NativeTypeName("Display *")]
                public nint display;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.x11.window"]/*'/>
                [NativeTypeName("Window")]
                public nuint window;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _cocoa_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.cocoa.window"]/*'/>
                [NativeTypeName("NSWindow *")]
                public nint window;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _uikit_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.uikit.window"]/*'/>
                [NativeTypeName("UIWindow *")]
                public nint window;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.uikit.framebuffer"]/*'/>
                [NativeTypeName("GLuint")]
                public uint framebuffer;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.uikit.colorbuffer"]/*'/>
                [NativeTypeName("GLuint")]
                public uint colorbuffer;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.uikit.resolveFramebuffer"]/*'/>
                [NativeTypeName("GLuint")]
                public uint resolveFramebuffer;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _wl_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.display"]/*'/>
                [NativeTypeName("struct wl_display *")]
                public nint display;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.surface"]/*'/>
                [NativeTypeName("struct wl_surface *")]
                public nint surface;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.shell_surface"]/*'/>
                [NativeTypeName("void*")]
                public nint shell_surface;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.egl_window"]/*'/>
                [NativeTypeName("struct wl_egl_window *")]
                public nint egl_window;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.xdg_surface"]/*'/>
                [NativeTypeName("struct xdg_surface *")]
                public nint xdg_surface;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.xdg_toplevel"]/*'/>
                [NativeTypeName("struct xdg_toplevel *")]
                public nint xdg_toplevel;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.xdg_popup"]/*'/>
                [NativeTypeName("struct xdg_popup *")]
                public nint xdg_popup;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.wl.xdg_positioner"]/*'/>
                [NativeTypeName("struct xdg_positioner *")]
                public nint xdg_positioner;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _android_e__Struct
            {
                [NativeTypeName("ANativeWindow*")]
                public nint window;

                [NativeTypeName("EGLSurface")]
                public nint surface;
            }

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _kmsdrm_e__Struct
            {
                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.kmsdrm.dev_index"]/*'/>
                public int dev_index;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.kmsdrm.drm_fd"]/*'/>
                public int drm_fd;

                /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_SysWMinfo.info.kmsdrm.gbm_dev"]/*'/>
                [NativeTypeName("struct gbm_device *")]
                public nint gbm_dev;
            }
        }
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_GetWindowWMInfo"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GetWindowWMInfo(SDL_Window window, SDL_SysWMinfo* info);

        /// <include file='../Documentation/SDL_syswm.xml' path='doc/member[@name="SDL_GetWindowWMInfo(SDL_Window, out SDL_SysWMinfo)"]/*'/>
        public static SDL_bool SDL_GetWindowWMInfo(SDL_Window window, out SDL_SysWMinfo info)
        {
            SDL_SysWMinfo infoValue = default;
            SDL_VERSION(out infoValue.version);
            var result = SDL_GetWindowWMInfo(window, &infoValue);
            info = infoValue;
            return result;
        }

        [NativeTypeName("#define SDL_METALVIEW_TAG 255")]
        public const int SDL_METALVIEW_TAG = 255;
    }
    #nullable restore
}
