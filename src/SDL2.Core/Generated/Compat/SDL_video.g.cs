using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_DisplayMode
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode.format"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_PixelFormatEnum format;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode.w"]/*'/>
        public int w;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode.h"]/*'/>
        public int h;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode.refresh_rate"]/*'/>
        public int refresh_rate;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayMode.driverdata"]/*'/>
        [NativeTypeName("void*")]
        public nint driverdata;
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags"]/*'/>
    [System.Flags]
    public enum SDL_WindowFlags : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_FULLSCREEN"]/*'/>
        SDL_WINDOW_FULLSCREEN = 0x00000001,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_OPENGL"]/*'/>
        SDL_WINDOW_OPENGL = 0x00000002,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_SHOWN"]/*'/>
        SDL_WINDOW_SHOWN = 0x00000004,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_HIDDEN"]/*'/>
        SDL_WINDOW_HIDDEN = 0x00000008,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_BORDERLESS"]/*'/>
        SDL_WINDOW_BORDERLESS = 0x00000010,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_RESIZABLE"]/*'/>
        SDL_WINDOW_RESIZABLE = 0x00000020,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_MINIMIZED"]/*'/>
        SDL_WINDOW_MINIMIZED = 0x00000040,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_MAXIMIZED"]/*'/>
        SDL_WINDOW_MAXIMIZED = 0x00000080,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_MOUSE_GRABBED"]/*'/>
        SDL_WINDOW_MOUSE_GRABBED = 0x00000100,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_INPUT_FOCUS"]/*'/>
        SDL_WINDOW_INPUT_FOCUS = 0x00000200,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_MOUSE_FOCUS"]/*'/>
        SDL_WINDOW_MOUSE_FOCUS = 0x00000400,
        SDL_WINDOW_FULLSCREEN_DESKTOP = (SDL_WINDOW_FULLSCREEN | 0x00001000),
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_FOREIGN"]/*'/>
        SDL_WINDOW_FOREIGN = 0x00000800,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_ALLOW_HIGHDPI"]/*'/>
        SDL_WINDOW_ALLOW_HIGHDPI = 0x00002000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_MOUSE_CAPTURE"]/*'/>
        SDL_WINDOW_MOUSE_CAPTURE = 0x00004000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_ALWAYS_ON_TOP"]/*'/>
        SDL_WINDOW_ALWAYS_ON_TOP = 0x00008000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_SKIP_TASKBAR"]/*'/>
        SDL_WINDOW_SKIP_TASKBAR = 0x00010000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_UTILITY"]/*'/>
        SDL_WINDOW_UTILITY = 0x00020000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_TOOLTIP"]/*'/>
        SDL_WINDOW_TOOLTIP = 0x00040000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_POPUP_MENU"]/*'/>
        SDL_WINDOW_POPUP_MENU = 0x00080000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_KEYBOARD_GRABBED"]/*'/>
        SDL_WINDOW_KEYBOARD_GRABBED = 0x00100000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_VULKAN"]/*'/>
        SDL_WINDOW_VULKAN = 0x10000000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_METAL"]/*'/>
        SDL_WINDOW_METAL = 0x20000000,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowFlags.SDL_WINDOW_INPUT_GRABBED"]/*'/>
        SDL_WINDOW_INPUT_GRABBED = SDL_WINDOW_MOUSE_GRABBED,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID"]/*'/>
    public enum SDL_WindowEventID : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_NONE"]/*'/>
        SDL_WINDOWEVENT_NONE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_SHOWN"]/*'/>
        SDL_WINDOWEVENT_SHOWN,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_HIDDEN"]/*'/>
        SDL_WINDOWEVENT_HIDDEN,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_EXPOSED"]/*'/>
        SDL_WINDOWEVENT_EXPOSED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_MOVED"]/*'/>
        SDL_WINDOWEVENT_MOVED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_RESIZED"]/*'/>
        SDL_WINDOWEVENT_RESIZED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_SIZE_CHANGED"]/*'/>
        SDL_WINDOWEVENT_SIZE_CHANGED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_MINIMIZED"]/*'/>
        SDL_WINDOWEVENT_MINIMIZED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_MAXIMIZED"]/*'/>
        SDL_WINDOWEVENT_MAXIMIZED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_RESTORED"]/*'/>
        SDL_WINDOWEVENT_RESTORED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_ENTER"]/*'/>
        SDL_WINDOWEVENT_ENTER,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_LEAVE"]/*'/>
        SDL_WINDOWEVENT_LEAVE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_FOCUS_GAINED"]/*'/>
        SDL_WINDOWEVENT_FOCUS_GAINED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_FOCUS_LOST"]/*'/>
        SDL_WINDOWEVENT_FOCUS_LOST,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_CLOSE"]/*'/>
        SDL_WINDOWEVENT_CLOSE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_TAKE_FOCUS"]/*'/>
        SDL_WINDOWEVENT_TAKE_FOCUS,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_HIT_TEST"]/*'/>
        SDL_WINDOWEVENT_HIT_TEST,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_ICCPROF_CHANGED"]/*'/>
        SDL_WINDOWEVENT_ICCPROF_CHANGED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WindowEventID.SDL_WINDOWEVENT_DISPLAY_CHANGED"]/*'/>
        SDL_WINDOWEVENT_DISPLAY_CHANGED,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID"]/*'/>
    public enum SDL_DisplayEventID : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID.SDL_DISPLAYEVENT_NONE"]/*'/>
        SDL_DISPLAYEVENT_NONE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID.SDL_DISPLAYEVENT_ORIENTATION"]/*'/>
        SDL_DISPLAYEVENT_ORIENTATION,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID.SDL_DISPLAYEVENT_CONNECTED"]/*'/>
        SDL_DISPLAYEVENT_CONNECTED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID.SDL_DISPLAYEVENT_DISCONNECTED"]/*'/>
        SDL_DISPLAYEVENT_DISCONNECTED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayEventID.SDL_DISPLAYEVENT_MOVED"]/*'/>
        SDL_DISPLAYEVENT_MOVED,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation"]/*'/>
    public enum SDL_DisplayOrientation : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation.SDL_ORIENTATION_UNKNOWN"]/*'/>
        SDL_ORIENTATION_UNKNOWN,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation.SDL_ORIENTATION_LANDSCAPE"]/*'/>
        SDL_ORIENTATION_LANDSCAPE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation.SDL_ORIENTATION_LANDSCAPE_FLIPPED"]/*'/>
        SDL_ORIENTATION_LANDSCAPE_FLIPPED,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation.SDL_ORIENTATION_PORTRAIT"]/*'/>
        SDL_ORIENTATION_PORTRAIT,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisplayOrientation.SDL_ORIENTATION_PORTRAIT_FLIPPED"]/*'/>
        SDL_ORIENTATION_PORTRAIT_FLIPPED,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_FlashOperation"]/*'/>
    public enum SDL_FlashOperation : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_FlashOperation.SDL_FLASH_CANCEL"]/*'/>
        SDL_FLASH_CANCEL,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_FlashOperation.SDL_FLASH_BRIEFLY"]/*'/>
        SDL_FLASH_BRIEFLY,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_FlashOperation.SDL_FLASH_UNTIL_FOCUSED"]/*'/>
        SDL_FLASH_UNTIL_FOCUSED,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr"]/*'/>
    public enum SDL_GLattr : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_RED_SIZE"]/*'/>
        SDL_GL_RED_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_GREEN_SIZE"]/*'/>
        SDL_GL_GREEN_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_BLUE_SIZE"]/*'/>
        SDL_GL_BLUE_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ALPHA_SIZE"]/*'/>
        SDL_GL_ALPHA_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_BUFFER_SIZE"]/*'/>
        SDL_GL_BUFFER_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_DOUBLEBUFFER"]/*'/>
        SDL_GL_DOUBLEBUFFER,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_DEPTH_SIZE"]/*'/>
        SDL_GL_DEPTH_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_STENCIL_SIZE"]/*'/>
        SDL_GL_STENCIL_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ACCUM_RED_SIZE"]/*'/>
        SDL_GL_ACCUM_RED_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ACCUM_GREEN_SIZE"]/*'/>
        SDL_GL_ACCUM_GREEN_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ACCUM_BLUE_SIZE"]/*'/>
        SDL_GL_ACCUM_BLUE_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ACCUM_ALPHA_SIZE"]/*'/>
        SDL_GL_ACCUM_ALPHA_SIZE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_STEREO"]/*'/>
        SDL_GL_STEREO,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_MULTISAMPLEBUFFERS"]/*'/>
        SDL_GL_MULTISAMPLEBUFFERS,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_MULTISAMPLESAMPLES"]/*'/>
        SDL_GL_MULTISAMPLESAMPLES,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_ACCELERATED_VISUAL"]/*'/>
        SDL_GL_ACCELERATED_VISUAL,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_RETAINED_BACKING"]/*'/>
        SDL_GL_RETAINED_BACKING,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_MAJOR_VERSION"]/*'/>
        SDL_GL_CONTEXT_MAJOR_VERSION,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_MINOR_VERSION"]/*'/>
        SDL_GL_CONTEXT_MINOR_VERSION,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_EGL"]/*'/>
        SDL_GL_CONTEXT_EGL,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_FLAGS"]/*'/>
        SDL_GL_CONTEXT_FLAGS,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_PROFILE_MASK"]/*'/>
        SDL_GL_CONTEXT_PROFILE_MASK,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_SHARE_WITH_CURRENT_CONTEXT"]/*'/>
        SDL_GL_SHARE_WITH_CURRENT_CONTEXT,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_FRAMEBUFFER_SRGB_CAPABLE"]/*'/>
        SDL_GL_FRAMEBUFFER_SRGB_CAPABLE,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLattr.SDL_GL_CONTEXT_RELEASE_BEHAVIOR"]/*'/>
        SDL_GL_CONTEXT_RELEASE_BEHAVIOR,
        SDL_GL_CONTEXT_RESET_NOTIFICATION,
        SDL_GL_CONTEXT_NO_ERROR,
        SDL_GL_FLOATBUFFERS,
    }

    public enum SDL_GLprofile : int
    {
        SDL_GL_CONTEXT_PROFILE_CORE = 0x0001,
        SDL_GL_CONTEXT_PROFILE_COMPATIBILITY = 0x0002,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GLprofile.SDL_GL_CONTEXT_PROFILE_ES"]/*'/>
        SDL_GL_CONTEXT_PROFILE_ES = 0x0004,
    }

    [System.Flags]
    public enum SDL_GLcontextFlag : int
    {
        SDL_GL_CONTEXT_DEBUG_FLAG = 0x0001,
        SDL_GL_CONTEXT_FORWARD_COMPATIBLE_FLAG = 0x0002,
        SDL_GL_CONTEXT_ROBUST_ACCESS_FLAG = 0x0004,
        SDL_GL_CONTEXT_RESET_ISOLATION_FLAG = 0x0008,
    }

    public enum SDL_GLcontextReleaseFlag : int
    {
        SDL_GL_CONTEXT_RELEASE_BEHAVIOR_NONE = 0x0000,
        SDL_GL_CONTEXT_RELEASE_BEHAVIOR_FLUSH = 0x0001,
    }

    public enum SDL_GLContextResetNotification : int
    {
        SDL_GL_CONTEXT_RESET_NO_NOTIFICATION = 0x0000,
        SDL_GL_CONTEXT_RESET_LOSE_CONTEXT = 0x0001,
    }

    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HitTestResult"]/*'/>
    public enum SDL_HitTestResult : int
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HitTestResult.SDL_HITTEST_NORMAL"]/*'/>
        SDL_HITTEST_NORMAL,
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HitTestResult.SDL_HITTEST_DRAGGABLE"]/*'/>
        SDL_HITTEST_DRAGGABLE,
        SDL_HITTEST_RESIZE_TOPLEFT,
        SDL_HITTEST_RESIZE_TOP,
        SDL_HITTEST_RESIZE_TOPRIGHT,
        SDL_HITTEST_RESIZE_RIGHT,
        SDL_HITTEST_RESIZE_BOTTOMRIGHT,
        SDL_HITTEST_RESIZE_BOTTOM,
        SDL_HITTEST_RESIZE_BOTTOMLEFT,
        SDL_HITTEST_RESIZE_LEFT,
    }

    #nullable enable
    /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HitTest"]/*'/>
    public delegate SDL_HitTestResult SDL_HitTest(SDL_Window win, in SDL_Point area);

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetNumVideoDrivers"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetNumVideoDrivers();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetVideoDriver"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetVideoDriver")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetVideoDriverPtr(int index);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetVideoDriver(int)"]/*'/>
        public static string? SDL_GetVideoDriver(int index)
        {
            var result = (nint)SDL_GetVideoDriverPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_VideoInit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_VideoInit")]
        public static extern int SDL_VideoInitPtr([NativeTypeName("const char *")] byte* driver_name);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_VideoInit(string)"]/*'/>
        public static int SDL_VideoInit(string? driver_name)
        {
            using var driver_nameText = new NativeText(driver_name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* driver_namePointer = driver_nameText)
            {
                return SDL_VideoInitPtr(driver_namePointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_VideoQuit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_VideoQuit();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetCurrentVideoDriver"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetCurrentVideoDriver")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetCurrentVideoDriverPtr();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetCurrentVideoDriver()"]/*'/>
        public static string? SDL_GetCurrentVideoDriver()
        {
            var result = (nint)SDL_GetCurrentVideoDriverPtr();
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetNumVideoDisplays"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetNumVideoDisplays();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetDisplayName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetDisplayNamePtr(int displayIndex);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayName(int)"]/*'/>
        public static string? SDL_GetDisplayName(int displayIndex)
        {
            var result = (nint)SDL_GetDisplayNamePtr(displayIndex);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayBounds"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetDisplayBounds(int displayIndex, SDL_Rect* rect);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayBounds(int, out SDL_Rect)"]/*'/>
        public static int SDL_GetDisplayBounds(int displayIndex, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            var result = SDL_GetDisplayBounds(displayIndex, &rectValue);
            rect = rectValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayUsableBounds"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetDisplayUsableBounds(int displayIndex, SDL_Rect* rect);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayUsableBounds(int, out SDL_Rect)"]/*'/>
        public static int SDL_GetDisplayUsableBounds(int displayIndex, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            var result = SDL_GetDisplayUsableBounds(displayIndex, &rectValue);
            rect = rectValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayDPI"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetDisplayDPI(int displayIndex, float* ddpi, float* hdpi, float* vdpi);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayDPI(int, out float, out float, out float)"]/*'/>
        public static int SDL_GetDisplayDPI(int displayIndex, out float ddpi, out float hdpi, out float vdpi)
        {
            float ddpiValue = default;
            float hdpiValue = default;
            float vdpiValue = default;
            var result = SDL_GetDisplayDPI(displayIndex, &ddpiValue, &hdpiValue, &vdpiValue);
            ddpi = ddpiValue;
            hdpi = hdpiValue;
            vdpi = vdpiValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayOrientation"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_DisplayOrientation SDL_GetDisplayOrientation(int displayIndex);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetNumDisplayModes"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetNumDisplayModes(int displayIndex);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetDisplayMode(int displayIndex, int modeIndex, SDL_DisplayMode* mode);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDisplayMode(int, int, out SDL_DisplayMode)"]/*'/>
        public static int SDL_GetDisplayMode(int displayIndex, int modeIndex, out SDL_DisplayMode mode)
        {
            SDL_DisplayMode modeValue = default;
            var result = SDL_GetDisplayMode(displayIndex, modeIndex, &modeValue);
            mode = modeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDesktopDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetDesktopDisplayMode(int displayIndex, SDL_DisplayMode* mode);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetDesktopDisplayMode(int, out SDL_DisplayMode)"]/*'/>
        public static int SDL_GetDesktopDisplayMode(int displayIndex, out SDL_DisplayMode mode)
        {
            SDL_DisplayMode modeValue = default;
            var result = SDL_GetDesktopDisplayMode(displayIndex, &modeValue);
            mode = modeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetCurrentDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetCurrentDisplayMode(int displayIndex, SDL_DisplayMode* mode);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetCurrentDisplayMode(int, out SDL_DisplayMode)"]/*'/>
        public static int SDL_GetCurrentDisplayMode(int displayIndex, out SDL_DisplayMode mode)
        {
            SDL_DisplayMode modeValue = default;
            var result = SDL_GetCurrentDisplayMode(displayIndex, &modeValue);
            mode = modeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetClosestDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_DisplayMode* SDL_GetClosestDisplayMode(int displayIndex, [NativeTypeName("const SDL_DisplayMode *")] SDL_DisplayMode* mode, SDL_DisplayMode* closest);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetPointDisplayIndex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetPointDisplayIndex([NativeTypeName("const SDL_Point *")] SDL_Point* point);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetPointDisplayIndex(in SDL_Point)"]/*'/>
        public static int SDL_GetPointDisplayIndex(in SDL_Point point)
        {
            fixed (SDL_Point* pointPointer = &point)
            {
                return SDL_GetPointDisplayIndex(pointPointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetRectDisplayIndex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRectDisplayIndex([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetRectDisplayIndex(in SDL_Rect)"]/*'/>
        public static int SDL_GetRectDisplayIndex(in SDL_Rect rect)
        {
            fixed (SDL_Rect* rectPointer = &rect)
            {
                return SDL_GetRectDisplayIndex(rectPointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowDisplayIndex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetWindowDisplayIndex(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetWindowDisplayMode")]
        public static extern int SDL_SetWindowDisplayModePtr(SDL_Window window, [NativeTypeName("const SDL_DisplayMode *")] SDL_DisplayMode* mode);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowDisplayMode(SDL_Window, SDL_DisplayMode?)"]/*'/>
        public static int SDL_SetWindowDisplayMode(SDL_Window window, SDL_DisplayMode? mode = null)
        {
            var modeValue = mode.GetValueOrDefault();
            return SDL_SetWindowDisplayModePtr(window, mode.HasValue ? &modeValue : null);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowDisplayMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetWindowDisplayMode(SDL_Window window, SDL_DisplayMode* mode);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowDisplayMode(SDL_Window, out SDL_DisplayMode)"]/*'/>
        public static int SDL_GetWindowDisplayMode(SDL_Window window, out SDL_DisplayMode mode)
        {
            SDL_DisplayMode modeValue = default;
            var result = SDL_GetWindowDisplayMode(window, &modeValue);
            mode = modeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowICCProfile"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_GetWindowICCProfile(SDL_Window window, [NativeTypeName("size_t *")] nuint* size);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowICCProfile(SDL_Window, out nuint)"]/*'/>
        public static nint SDL_GetWindowICCProfile(SDL_Window window, out nuint size)
        {
            nuint sizeValue = default;
            var result = SDL_GetWindowICCProfile(window, &sizeValue);
            size = sizeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowICCProfile(SDL_Window)"]/*'/>
        public static byte[]? SDL_GetWindowICCProfile(SDL_Window window)
        {
            nuint size = default;
            var result = SDL_GetWindowICCProfile(window, &size);
            if (result == 0)
            {
                return null;
            }

            try
            {
                return new ReadOnlySpan<byte>((void*)result, checked((int)size)).ToArray();
            }
            finally
            {
                SDL.SDL_free((nint)result);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowPixelFormat"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern SDL_PixelFormatEnum SDL_GetWindowPixelFormat(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_CreateWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_CreateWindow")]
        public static extern SDL_Window SDL_CreateWindowPtr([NativeTypeName("const char *")] byte* title, int x, int y, int w, int h, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_CreateWindow(string, int, int, int, int, SDL_WindowFlags)"]/*'/>
        public static SDL_Window SDL_CreateWindow(string? title, int x, int y, int w, int h, SDL_WindowFlags flags)
        {
            using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
            fixed (byte* titlePointer = titleText)
            {
                return SDL_CreateWindowPtr(titlePointer, x, y, w, h, flags);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_CreateWindowFrom"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_CreateWindowFrom([NativeTypeName("const void *")] nint data);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowID"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_GetWindowID(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowFromID"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_GetWindowFromID([NativeTypeName("Uint32")] uint id);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowFlags"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern SDL_WindowFlags SDL_GetWindowFlags(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowTitle"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetWindowTitle")]
        public static extern void SDL_SetWindowTitlePtr(SDL_Window window, [NativeTypeName("const char *")] byte* title);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowTitle(SDL_Window, string)"]/*'/>
        public static void SDL_SetWindowTitle(SDL_Window window, string? title)
        {
            using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
            fixed (byte* titlePointer = titleText)
            {
                SDL_SetWindowTitlePtr(window, titlePointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowTitle"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetWindowTitle")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetWindowTitlePtr(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowTitle(SDL_Window)"]/*'/>
        public static string SDL_GetWindowTitle(SDL_Window window)
        {
            var result = (nint)SDL_GetWindowTitlePtr(window);
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowIcon"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowIcon(SDL_Window window, SDL_SurfacePtr icon);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowData"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetWindowData")]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_SetWindowDataPtr(SDL_Window window, [NativeTypeName("const char *")] byte* name, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowData(SDL_Window, string, nint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_SetWindowData(SDL_Window window, string name, nint userdata)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_SetWindowDataPtr(window, namePointer, userdata);
            }
        }

        /// <inheritdoc cref="SDL_SetWindowData(SDL_Window, string, nint)"/>
        public static nint SDL_SetWindowData(SDL_Window window, ReadOnlySpan<byte> name, nint userdata)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_SetWindowDataPtr(window, namePointer, userdata);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowData"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetWindowData")]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_GetWindowDataPtr(SDL_Window window, [NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowData(SDL_Window, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_GetWindowData(SDL_Window window, string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetWindowDataPtr(window, namePointer);
            }
        }

        /// <inheritdoc cref="SDL_GetWindowData(SDL_Window, string)"/>
        public static nint SDL_GetWindowData(SDL_Window window, ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetWindowDataPtr(window, namePointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowPosition"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowPosition(SDL_Window window, int x, int y);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowPosition"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetWindowPosition(SDL_Window window, int* x, int* y);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowPosition(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GetWindowPosition(SDL_Window window, out int x, out int y)
        {
            int xValue = default;
            int yValue = default;
            SDL_GetWindowPosition(window, &xValue, &yValue);
            x = xValue;
            y = yValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowSize(SDL_Window window, int w, int h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetWindowSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GetWindowSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_GetWindowSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowBordersSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetWindowBordersSize(SDL_Window window, int* top, int* left, int* bottom, int* right);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowBordersSize(SDL_Window, out int, out int, out int, out int)"]/*'/>
        public static int SDL_GetWindowBordersSize(SDL_Window window, out int top, out int left, out int bottom, out int right)
        {
            int topValue = default;
            int leftValue = default;
            int bottomValue = default;
            int rightValue = default;
            var result = SDL_GetWindowBordersSize(window, &topValue, &leftValue, &bottomValue, &rightValue);
            top = topValue;
            left = leftValue;
            bottom = bottomValue;
            right = rightValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowSizeInPixels"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetWindowSizeInPixels(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowSizeInPixels(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GetWindowSizeInPixels(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_GetWindowSizeInPixels(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowMinimumSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowMinimumSize(SDL_Window window, int min_w, int min_h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMinimumSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetWindowMinimumSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMinimumSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GetWindowMinimumSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_GetWindowMinimumSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowMaximumSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowMaximumSize(SDL_Window window, int max_w, int max_h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMaximumSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetWindowMaximumSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMaximumSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GetWindowMaximumSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_GetWindowMaximumSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowBordered"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowBordered(SDL_Window window, SDL_bool bordered);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowResizable"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowResizable(SDL_Window window, SDL_bool resizable);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowAlwaysOnTop"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowAlwaysOnTop(SDL_Window window, SDL_bool on_top);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_ShowWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ShowWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HideWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_HideWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_RaiseWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RaiseWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_MaximizeWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_MaximizeWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_MinimizeWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_MinimizeWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_RestoreWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RestoreWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowFullscreen"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowFullscreen(SDL_Window window, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_HasWindowSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasWindowSurface(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_GetWindowSurface(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_UpdateWindowSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateWindowSurface(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_UpdateWindowSurfaceRects"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateWindowSurfaceRects(SDL_Window window, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int numrects);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_UpdateWindowSurfaceRects(SDL_Window, ReadOnlySpan{SDL_Rect})"]/*'/>
        public static int SDL_UpdateWindowSurfaceRects(SDL_Window window, ReadOnlySpan<SDL_Rect> rects)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_UpdateWindowSurfaceRects(window, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DestroyWindowSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_DestroyWindowSurface(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowGrab(SDL_Window window, SDL_bool grabbed);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowKeyboardGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowKeyboardGrab(SDL_Window window, SDL_bool grabbed);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowMouseGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetWindowMouseGrab(SDL_Window window, SDL_bool grabbed);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_GetWindowGrab(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowKeyboardGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_GetWindowKeyboardGrab(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMouseGrab"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_GetWindowMouseGrab(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetGrabbedWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_GetGrabbedWindow();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowMouseRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetWindowMouseRect")]
        public static extern int SDL_SetWindowMouseRectPtr(SDL_Window window, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowMouseRect(SDL_Window, SDL_Rect?)"]/*'/>
        public static int SDL_SetWindowMouseRect(SDL_Window window, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_SetWindowMouseRectPtr(window, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMouseRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetWindowMouseRect")]
        [return: NativeTypeName("const SDL_Rect *")]
        public static extern SDL_Rect* SDL_GetWindowMouseRectPtr(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowMouseRect(SDL_Window)"]/*'/>
        public static SDL_Rect? SDL_GetWindowMouseRect(SDL_Window window)
        {
            var result = (nint)SDL_GetWindowMouseRectPtr(window);
            return result == 0 ? null : *(SDL_Rect*)result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowBrightness"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowBrightness(SDL_Window window, float brightness);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowBrightness"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float SDL_GetWindowBrightness(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowOpacity"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowOpacity(SDL_Window window, float opacity);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowOpacity"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetWindowOpacity(SDL_Window window, float* out_opacity);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowOpacity(SDL_Window, out float)"]/*'/>
        public static int SDL_GetWindowOpacity(SDL_Window window, out float out_opacity)
        {
            float out_opacityValue = default;
            var result = SDL_GetWindowOpacity(window, &out_opacityValue);
            out_opacity = out_opacityValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowModalFor"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowModalFor(SDL_Window modal_window, SDL_Window parent_window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowInputFocus"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowInputFocus(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowGammaRamp"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetWindowGammaRamp")]
        public static extern int SDL_SetWindowGammaRampPtr(SDL_Window window, [NativeTypeName("const Uint16 *")] ushort* red, [NativeTypeName("const Uint16 *")] ushort* green, [NativeTypeName("const Uint16 *")] ushort* blue);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowGammaRamp(SDL_Window, ReadOnlySpan{ushort}, ReadOnlySpan{ushort}, ReadOnlySpan{ushort})"]/*'/>
        public static int SDL_SetWindowGammaRamp(SDL_Window window, ReadOnlySpan<ushort> red, ReadOnlySpan<ushort> green, ReadOnlySpan<ushort> blue)
        {
            if (red.Length != 0 && red.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(red));
            }

            if (green.Length != 0 && green.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(green));
            }

            if (blue.Length != 0 && blue.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(blue));
            }

            fixed (ushort* redPointer = red)
            fixed (ushort* greenPointer = green)
            fixed (ushort* bluePointer = blue)
            {
                return SDL_SetWindowGammaRampPtr(window, redPointer, greenPointer, bluePointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowGammaRamp"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetWindowGammaRamp")]
        public static extern int SDL_GetWindowGammaRampPtr(SDL_Window window, [NativeTypeName("Uint16 *")] ushort* red, [NativeTypeName("Uint16 *")] ushort* green, [NativeTypeName("Uint16 *")] ushort* blue);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GetWindowGammaRamp(SDL_Window, Span{ushort}, Span{ushort}, Span{ushort})"]/*'/>
        public static int SDL_GetWindowGammaRamp(SDL_Window window, Span<ushort> red, Span<ushort> green, Span<ushort> blue)
        {
            if (red.Length != 0 && red.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(red));
            }

            if (green.Length != 0 && green.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(green));
            }

            if (blue.Length != 0 && blue.Length < 256)
            {
                throw new ArgumentException("It needs 256 elements.", nameof(blue));
            }

            fixed (ushort* redPointer = red)
            fixed (ushort* greenPointer = green)
            fixed (ushort* bluePointer = blue)
            {
                return SDL_GetWindowGammaRampPtr(window, redPointer, greenPointer, bluePointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowHitTest"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetWindowHitTest(SDL_Window window, [NativeTypeName("SDL_HitTest")] delegate* unmanaged[Cdecl]<SDL_Window, SDL_Point*, nint, SDL_HitTestResult> callback, [NativeTypeName("void*")] nint callback_data);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_SetWindowHitTest(SDL_Window, SDL_HitTest?)"]/*'/>
        public static int SDL_SetWindowHitTest(SDL_Window window, SDL_HitTest? callback)
        {
            if (callback is null)
            {
                var removed = SDL_SetWindowHitTest(window, null, 0);
                SDL_SetWindowHitTestCallbacks.Table.Remove(removed == 0 ? SDL_SetWindowHitTestCallbacks.Table.NumberOf((nint)window) : 0);
                return removed;
            }

            var number = SDL_SetWindowHitTestCallbacks.Table.Add(callback);
            SDL_DestroyWindow_Owners ??= SDL_SetWindowHitTestCallbacks.Table;
            var result = SDL_SetWindowHitTest(window, SDL_SetWindowHitTestCallbacks.Pointer, number);
            SDL_SetWindowHitTestCallbacks.Table.SetOwner(number, result == 0 ? (nint)window : 0);
            return result;
        }

        private static class SDL_SetWindowHitTestCallbacks
        {
            internal static readonly CallbackTable<SDL_HitTest> Table = new CallbackTable<SDL_HitTest>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate SDL_HitTestResult Native(SDL_Window win, SDL_Point* area, nint userdata);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<SDL_Window, SDL_Point*, nint, SDL_HitTestResult> Pointer => (delegate* unmanaged[Cdecl]<SDL_Window, SDL_Point*, nint, SDL_HitTestResult> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static SDL_HitTestResult Run(SDL_Window win, SDL_Point* area, nint userdata)
            {
                try
                {
                    return Table.Find(userdata)?.Invoke(win, in *area) ?? default;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_SetWindowHitTest", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_FlashWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_FlashWindow(SDL_Window window, SDL_FlashOperation operation);

        private static volatile ICallbackOwners? SDL_DestroyWindow_Owners;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DestroyWindow"]/*'/>
        public static void SDL_DestroyWindow(SDL_Window window)
        {
            var owners = SDL_DestroyWindow_Owners;
            var number = owners?.NumberOf((nint)window) ?? 0;
            SDL_DestroyWindow_Import(window);
            owners?.Remove(number);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_DestroyWindow")]
        private static extern void SDL_DestroyWindow_Import(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_IsScreenSaverEnabled"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsScreenSaverEnabled();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_EnableScreenSaver"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_EnableScreenSaver();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_DisableScreenSaver"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DisableScreenSaver();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_LoadLibrary"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_LoadLibrary([NativeTypeName("const char *")] byte* path);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetProcAddress"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GL_GetProcAddress")]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_GL_GetProcAddressPtr([NativeTypeName("const char *")] byte* proc);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetProcAddress(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_GL_GetProcAddress(string proc)
        {
            using var procText = new NativeText(proc ?? throw new ArgumentNullException(nameof(proc)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* procPointer = procText)
            {
                return SDL_GL_GetProcAddressPtr(procPointer);
            }
        }

        /// <inheritdoc cref="SDL_GL_GetProcAddress(string)"/>
        public static nint SDL_GL_GetProcAddress(ReadOnlySpan<byte> proc)
        {
            using var procText = new NativeText(proc, stackalloc byte[NativeText.StackSize]);
            fixed (byte* procPointer = procText)
            {
                return SDL_GL_GetProcAddressPtr(procPointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_UnloadLibrary"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GL_UnloadLibrary();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_ExtensionSupported"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GL_ExtensionSupported")]
        public static extern SDL_bool SDL_GL_ExtensionSupportedPtr([NativeTypeName("const char *")] byte* extension);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_ExtensionSupported(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_GL_ExtensionSupported(string extension)
        {
            using var extensionText = new NativeText(extension ?? throw new ArgumentNullException(nameof(extension)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* extensionPointer = extensionText)
            {
                return SDL_GL_ExtensionSupportedPtr(extensionPointer);
            }
        }

        /// <inheritdoc cref="SDL_GL_ExtensionSupported(string)"/>
        public static SDL_bool SDL_GL_ExtensionSupported(ReadOnlySpan<byte> extension)
        {
            using var extensionText = new NativeText(extension, stackalloc byte[NativeText.StackSize]);
            fixed (byte* extensionPointer = extensionText)
            {
                return SDL_GL_ExtensionSupportedPtr(extensionPointer);
            }
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_ResetAttributes"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GL_ResetAttributes();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_SetAttribute"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_SetAttribute(SDL_GLattr attr, int value);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetAttribute"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_GetAttribute(SDL_GLattr attr, int* value);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetAttribute(SDL_GLattr, out int)"]/*'/>
        public static int SDL_GL_GetAttribute(SDL_GLattr attr, out int value)
        {
            int valueValue = default;
            var result = SDL_GL_GetAttribute(attr, &valueValue);
            value = valueValue;
            return result;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_CreateContext"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_GLContext")]
        public static extern SDL_GLContext SDL_GL_CreateContext(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_MakeCurrent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] SDL_GLContext context);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetCurrentWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_GL_GetCurrentWindow();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetCurrentContext"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_GLContext")]
        public static extern SDL_GLContext SDL_GL_GetCurrentContext();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetDrawableSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GL_GetDrawableSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetDrawableSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_GL_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_GL_GetDrawableSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_SetSwapInterval"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_SetSwapInterval(int interval);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_GetSwapInterval"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_GetSwapInterval();

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_SwapWindow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GL_SwapWindow(SDL_Window window);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_GL_DeleteContext"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] SDL_GLContext context);

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WINDOWPOS_UNDEFINED_MASK"]/*'/>
        [NativeTypeName("#define SDL_WINDOWPOS_UNDEFINED_MASK 0x1FFF0000u")]
        public const uint SDL_WINDOWPOS_UNDEFINED_MASK = 0x1FFF0000U;

        [NativeTypeName("#define SDL_WINDOWPOS_UNDEFINED SDL_WINDOWPOS_UNDEFINED_DISPLAY(0)")]
        public const int SDL_WINDOWPOS_UNDEFINED = 536805376;

        /// <include file='../Documentation/SDL_video.xml' path='doc/member[@name="SDL_WINDOWPOS_CENTERED_MASK"]/*'/>
        [NativeTypeName("#define SDL_WINDOWPOS_CENTERED_MASK 0x2FFF0000u")]
        public const uint SDL_WINDOWPOS_CENTERED_MASK = 0x2FFF0000U;

        [NativeTypeName("#define SDL_WINDOWPOS_CENTERED SDL_WINDOWPOS_CENTERED_DISPLAY(0)")]
        public const int SDL_WINDOWPOS_CENTERED = 805240832;
    }
    #nullable restore
}
