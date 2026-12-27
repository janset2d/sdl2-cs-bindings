using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_DisplayMode
    {
        [NativeTypeName("Uint32")]
        public SDL_PixelFormatEnum format;

        public int w;

        public int h;

        public int refresh_rate;

        [NativeTypeName("void*")]
        public unsafe nint driverdata;
    }

    [System.Flags]
    public enum SDL_WindowFlags : int
    {
        SDL_WINDOW_FULLSCREEN = 0x00000001,
        SDL_WINDOW_OPENGL = 0x00000002,
        SDL_WINDOW_SHOWN = 0x00000004,
        SDL_WINDOW_HIDDEN = 0x00000008,
        SDL_WINDOW_BORDERLESS = 0x00000010,
        SDL_WINDOW_RESIZABLE = 0x00000020,
        SDL_WINDOW_MINIMIZED = 0x00000040,
        SDL_WINDOW_MAXIMIZED = 0x00000080,
        SDL_WINDOW_MOUSE_GRABBED = 0x00000100,
        SDL_WINDOW_INPUT_FOCUS = 0x00000200,
        SDL_WINDOW_MOUSE_FOCUS = 0x00000400,
        SDL_WINDOW_FULLSCREEN_DESKTOP = (SDL_WINDOW_FULLSCREEN | 0x00001000),
        SDL_WINDOW_FOREIGN = 0x00000800,
        SDL_WINDOW_ALLOW_HIGHDPI = 0x00002000,
        SDL_WINDOW_MOUSE_CAPTURE = 0x00004000,
        SDL_WINDOW_ALWAYS_ON_TOP = 0x00008000,
        SDL_WINDOW_SKIP_TASKBAR = 0x00010000,
        SDL_WINDOW_UTILITY = 0x00020000,
        SDL_WINDOW_TOOLTIP = 0x00040000,
        SDL_WINDOW_POPUP_MENU = 0x00080000,
        SDL_WINDOW_KEYBOARD_GRABBED = 0x00100000,
        SDL_WINDOW_VULKAN = 0x10000000,
        SDL_WINDOW_METAL = 0x20000000,
        SDL_WINDOW_INPUT_GRABBED = SDL_WINDOW_MOUSE_GRABBED,
    }

    public enum SDL_WindowEventID : int
    {
        SDL_WINDOWEVENT_NONE,
        SDL_WINDOWEVENT_SHOWN,
        SDL_WINDOWEVENT_HIDDEN,
        SDL_WINDOWEVENT_EXPOSED,
        SDL_WINDOWEVENT_MOVED,
        SDL_WINDOWEVENT_RESIZED,
        SDL_WINDOWEVENT_SIZE_CHANGED,
        SDL_WINDOWEVENT_MINIMIZED,
        SDL_WINDOWEVENT_MAXIMIZED,
        SDL_WINDOWEVENT_RESTORED,
        SDL_WINDOWEVENT_ENTER,
        SDL_WINDOWEVENT_LEAVE,
        SDL_WINDOWEVENT_FOCUS_GAINED,
        SDL_WINDOWEVENT_FOCUS_LOST,
        SDL_WINDOWEVENT_CLOSE,
        SDL_WINDOWEVENT_TAKE_FOCUS,
        SDL_WINDOWEVENT_HIT_TEST,
        SDL_WINDOWEVENT_ICCPROF_CHANGED,
        SDL_WINDOWEVENT_DISPLAY_CHANGED,
    }

    public enum SDL_DisplayEventID : int
    {
        SDL_DISPLAYEVENT_NONE,
        SDL_DISPLAYEVENT_ORIENTATION,
        SDL_DISPLAYEVENT_CONNECTED,
        SDL_DISPLAYEVENT_DISCONNECTED,
        SDL_DISPLAYEVENT_MOVED,
    }

    public enum SDL_DisplayOrientation : int
    {
        SDL_ORIENTATION_UNKNOWN,
        SDL_ORIENTATION_LANDSCAPE,
        SDL_ORIENTATION_LANDSCAPE_FLIPPED,
        SDL_ORIENTATION_PORTRAIT,
        SDL_ORIENTATION_PORTRAIT_FLIPPED,
    }

    public enum SDL_FlashOperation : int
    {
        SDL_FLASH_CANCEL,
        SDL_FLASH_BRIEFLY,
        SDL_FLASH_UNTIL_FOCUSED,
    }

    public enum SDL_GLattr : int
    {
        SDL_GL_RED_SIZE,
        SDL_GL_GREEN_SIZE,
        SDL_GL_BLUE_SIZE,
        SDL_GL_ALPHA_SIZE,
        SDL_GL_BUFFER_SIZE,
        SDL_GL_DOUBLEBUFFER,
        SDL_GL_DEPTH_SIZE,
        SDL_GL_STENCIL_SIZE,
        SDL_GL_ACCUM_RED_SIZE,
        SDL_GL_ACCUM_GREEN_SIZE,
        SDL_GL_ACCUM_BLUE_SIZE,
        SDL_GL_ACCUM_ALPHA_SIZE,
        SDL_GL_STEREO,
        SDL_GL_MULTISAMPLEBUFFERS,
        SDL_GL_MULTISAMPLESAMPLES,
        SDL_GL_ACCELERATED_VISUAL,
        SDL_GL_RETAINED_BACKING,
        SDL_GL_CONTEXT_MAJOR_VERSION,
        SDL_GL_CONTEXT_MINOR_VERSION,
        SDL_GL_CONTEXT_EGL,
        SDL_GL_CONTEXT_FLAGS,
        SDL_GL_CONTEXT_PROFILE_MASK,
        SDL_GL_SHARE_WITH_CURRENT_CONTEXT,
        SDL_GL_FRAMEBUFFER_SRGB_CAPABLE,
        SDL_GL_CONTEXT_RELEASE_BEHAVIOR,
        SDL_GL_CONTEXT_RESET_NOTIFICATION,
        SDL_GL_CONTEXT_NO_ERROR,
        SDL_GL_FLOATBUFFERS,
    }

    public enum SDL_GLprofile : int
    {
        SDL_GL_CONTEXT_PROFILE_CORE = 0x0001,
        SDL_GL_CONTEXT_PROFILE_COMPATIBILITY = 0x0002,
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

    public enum SDL_HitTestResult : int
    {
        SDL_HITTEST_NORMAL,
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
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetNumVideoDrivers();

        [LibraryImport("SDL2", EntryPoint = "SDL_GetVideoDriver")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetVideoDriverPtr(int index);

        public static string? SDL_GetVideoDriver(int index)
        {
            unsafe
            {
                var result = (nint)SDL_GetVideoDriverPtr(index);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_VideoInit")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_VideoInitPtr([NativeTypeName("const char *")] byte* driver_name);

        public static int SDL_VideoInit(string? driver_name)
        {
            unsafe
            {
                using var driver_nameText = new NativeText(driver_name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* driver_namePointer = driver_nameText)
                {
                    return SDL_VideoInitPtr(driver_namePointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_VideoQuit();

        [LibraryImport("SDL2", EntryPoint = "SDL_GetCurrentVideoDriver")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetCurrentVideoDriverPtr();

        public static string? SDL_GetCurrentVideoDriver()
        {
            unsafe
            {
                var result = (nint)SDL_GetCurrentVideoDriverPtr();
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetNumVideoDisplays();

        [LibraryImport("SDL2", EntryPoint = "SDL_GetDisplayName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetDisplayNamePtr(int displayIndex);

        public static string? SDL_GetDisplayName(int displayIndex)
        {
            unsafe
            {
                var result = (nint)SDL_GetDisplayNamePtr(displayIndex);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetDisplayBounds(int displayIndex, SDL_Rect* rect);

        public static int SDL_GetDisplayBounds(int displayIndex, out SDL_Rect rect)
        {
            unsafe
            {
                SDL_Rect rectValue = default;
                var result = SDL_GetDisplayBounds(displayIndex, &rectValue);
                rect = rectValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetDisplayUsableBounds(int displayIndex, SDL_Rect* rect);

        public static int SDL_GetDisplayUsableBounds(int displayIndex, out SDL_Rect rect)
        {
            unsafe
            {
                SDL_Rect rectValue = default;
                var result = SDL_GetDisplayUsableBounds(displayIndex, &rectValue);
                rect = rectValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetDisplayDPI(int displayIndex, float* ddpi, float* hdpi, float* vdpi);

        public static int SDL_GetDisplayDPI(int displayIndex, out float ddpi, out float hdpi, out float vdpi)
        {
            unsafe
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
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_DisplayOrientation SDL_GetDisplayOrientation(int displayIndex);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetNumDisplayModes(int displayIndex);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetDisplayMode(int displayIndex, int modeIndex, SDL_DisplayMode* mode);

        public static int SDL_GetDisplayMode(int displayIndex, int modeIndex, out SDL_DisplayMode mode)
        {
            unsafe
            {
                SDL_DisplayMode modeValue = default;
                var result = SDL_GetDisplayMode(displayIndex, modeIndex, &modeValue);
                mode = modeValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetDesktopDisplayMode(int displayIndex, SDL_DisplayMode* mode);

        public static int SDL_GetDesktopDisplayMode(int displayIndex, out SDL_DisplayMode mode)
        {
            unsafe
            {
                SDL_DisplayMode modeValue = default;
                var result = SDL_GetDesktopDisplayMode(displayIndex, &modeValue);
                mode = modeValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetCurrentDisplayMode(int displayIndex, SDL_DisplayMode* mode);

        public static int SDL_GetCurrentDisplayMode(int displayIndex, out SDL_DisplayMode mode)
        {
            unsafe
            {
                SDL_DisplayMode modeValue = default;
                var result = SDL_GetCurrentDisplayMode(displayIndex, &modeValue);
                mode = modeValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_DisplayMode* SDL_GetClosestDisplayMode(int displayIndex, [NativeTypeName("const SDL_DisplayMode *")] SDL_DisplayMode* mode, SDL_DisplayMode* closest);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetPointDisplayIndex([NativeTypeName("const SDL_Point *")] SDL_Point* point);

        public static int SDL_GetPointDisplayIndex(in SDL_Point point)
        {
            unsafe
            {
                fixed (SDL_Point* pointPointer = &point)
                {
                    return SDL_GetPointDisplayIndex(pointPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetRectDisplayIndex([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_GetRectDisplayIndex(in SDL_Rect rect)
        {
            unsafe
            {
                fixed (SDL_Rect* rectPointer = &rect)
                {
                    return SDL_GetRectDisplayIndex(rectPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetWindowDisplayIndex(SDL_Window window);

        [LibraryImport("SDL2", EntryPoint = "SDL_SetWindowDisplayMode")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetWindowDisplayModePtr(SDL_Window window, [NativeTypeName("const SDL_DisplayMode *")] SDL_DisplayMode* mode);

        public static int SDL_SetWindowDisplayMode(SDL_Window window, SDL_DisplayMode? mode = null)
        {
            unsafe
            {
                var modeValue = mode.GetValueOrDefault();
                return SDL_SetWindowDisplayModePtr(window, mode.HasValue ? &modeValue : null);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetWindowDisplayMode(SDL_Window window, SDL_DisplayMode* mode);

        public static int SDL_GetWindowDisplayMode(SDL_Window window, out SDL_DisplayMode mode)
        {
            unsafe
            {
                SDL_DisplayMode modeValue = default;
                var result = SDL_GetWindowDisplayMode(window, &modeValue);
                mode = modeValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_GetWindowICCProfile(SDL_Window window, [NativeTypeName("size_t *")] nuint* size);

        public static nint SDL_GetWindowICCProfile(SDL_Window window, out nuint size)
        {
            unsafe
            {
                nuint sizeValue = default;
                var result = SDL_GetWindowICCProfile(window, &sizeValue);
                size = sizeValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial SDL_PixelFormatEnum SDL_GetWindowPixelFormat(SDL_Window window);

        [LibraryImport("SDL2", EntryPoint = "SDL_CreateWindow")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_Window SDL_CreateWindowPtr([NativeTypeName("const char *")] byte* title, int x, int y, int w, int h, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        public static SDL_Window SDL_CreateWindow(string? title, int x, int y, int w, int h, SDL_WindowFlags flags)
        {
            unsafe
            {
                using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
                fixed (byte* titlePointer = titleText)
                {
                    return SDL_CreateWindowPtr(titlePointer, x, y, w, h, flags);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_Window SDL_CreateWindowFrom([NativeTypeName("const void *")] nint data);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial uint SDL_GetWindowID(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Window SDL_GetWindowFromID([NativeTypeName("Uint32")] uint id);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial SDL_WindowFlags SDL_GetWindowFlags(SDL_Window window);

        [LibraryImport("SDL2", EntryPoint = "SDL_SetWindowTitle")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_SetWindowTitlePtr(SDL_Window window, [NativeTypeName("const char *")] byte* title);

        public static void SDL_SetWindowTitle(SDL_Window window, string? title)
        {
            unsafe
            {
                using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
                fixed (byte* titlePointer = titleText)
                {
                    SDL_SetWindowTitlePtr(window, titlePointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetWindowTitle")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetWindowTitlePtr(SDL_Window window);

        public static string SDL_GetWindowTitle(SDL_Window window)
        {
            unsafe
            {
                var result = (nint)SDL_GetWindowTitlePtr(window);
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowIcon(SDL_Window window, SDL_SurfacePtr icon);

        [LibraryImport("SDL2", EntryPoint = "SDL_SetWindowData")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_SetWindowDataPtr(SDL_Window window, [NativeTypeName("const char *")] byte* name, [NativeTypeName("void*")] nint userdata);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_SetWindowData(SDL_Window window, string name, nint userdata)
        {
            unsafe
            {
                using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_SetWindowDataPtr(window, namePointer, userdata);
                }
            }
        }

        public static nint SDL_SetWindowData(SDL_Window window, ReadOnlySpan<byte> name, nint userdata)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_SetWindowDataPtr(window, namePointer, userdata);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetWindowData")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_GetWindowDataPtr(SDL_Window window, [NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_GetWindowData(SDL_Window window, string name)
        {
            unsafe
            {
                using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetWindowDataPtr(window, namePointer);
                }
            }
        }

        public static nint SDL_GetWindowData(SDL_Window window, ReadOnlySpan<byte> name)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetWindowDataPtr(window, namePointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowPosition(SDL_Window window, int x, int y);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetWindowPosition(SDL_Window window, int* x, int* y);

        public static void SDL_GetWindowPosition(SDL_Window window, out int x, out int y)
        {
            unsafe
            {
                int xValue = default;
                int yValue = default;
                SDL_GetWindowPosition(window, &xValue, &yValue);
                x = xValue;
                y = yValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowSize(SDL_Window window, int w, int h);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetWindowSize(SDL_Window window, int* w, int* h);

        public static void SDL_GetWindowSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_GetWindowSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetWindowBordersSize(SDL_Window window, int* top, int* left, int* bottom, int* right);

        public static int SDL_GetWindowBordersSize(SDL_Window window, out int top, out int left, out int bottom, out int right)
        {
            unsafe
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
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetWindowSizeInPixels(SDL_Window window, int* w, int* h);

        public static void SDL_GetWindowSizeInPixels(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_GetWindowSizeInPixels(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowMinimumSize(SDL_Window window, int min_w, int min_h);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetWindowMinimumSize(SDL_Window window, int* w, int* h);

        public static void SDL_GetWindowMinimumSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_GetWindowMinimumSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowMaximumSize(SDL_Window window, int max_w, int max_h);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetWindowMaximumSize(SDL_Window window, int* w, int* h);

        public static void SDL_GetWindowMaximumSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_GetWindowMaximumSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowBordered(SDL_Window window, SDL_bool bordered);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowResizable(SDL_Window window, SDL_bool resizable);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowAlwaysOnTop(SDL_Window window, SDL_bool on_top);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_ShowWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_HideWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_RaiseWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_MaximizeWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_MinimizeWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_RestoreWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetWindowFullscreen(SDL_Window window, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasWindowSurface(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_GetWindowSurface(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_UpdateWindowSurface(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_UpdateWindowSurfaceRects(SDL_Window window, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int numrects);

        public static int SDL_UpdateWindowSurfaceRects(SDL_Window window, ReadOnlySpan<SDL_Rect> rects)
        {
            unsafe
            {
                SDL_Rect rectsEmpty = default;
                fixed (SDL_Rect* rectsPointer = rects)
                {
                    return SDL_UpdateWindowSurfaceRects(window, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_DestroyWindowSurface(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowGrab(SDL_Window window, SDL_bool grabbed);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowKeyboardGrab(SDL_Window window, SDL_bool grabbed);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetWindowMouseGrab(SDL_Window window, SDL_bool grabbed);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GetWindowGrab(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GetWindowKeyboardGrab(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GetWindowMouseGrab(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Window SDL_GetGrabbedWindow();

        [LibraryImport("SDL2", EntryPoint = "SDL_SetWindowMouseRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetWindowMouseRectPtr(SDL_Window window, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_SetWindowMouseRect(SDL_Window window, SDL_Rect? rect = null)
        {
            unsafe
            {
                var rectValue = rect.GetValueOrDefault();
                return SDL_SetWindowMouseRectPtr(window, rect.HasValue ? &rectValue : null);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetWindowMouseRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const SDL_Rect *")]
        public static safe partial SDL_Rect* SDL_GetWindowMouseRectPtr(SDL_Window window);

        public static SDL_Rect? SDL_GetWindowMouseRect(SDL_Window window)
        {
            unsafe
            {
                var result = (nint)SDL_GetWindowMouseRectPtr(window);
                return result == 0 ? null : *(SDL_Rect*)result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetWindowBrightness(SDL_Window window, float brightness);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial float SDL_GetWindowBrightness(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetWindowOpacity(SDL_Window window, float opacity);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetWindowOpacity(SDL_Window window, float* out_opacity);

        public static int SDL_GetWindowOpacity(SDL_Window window, out float out_opacity)
        {
            unsafe
            {
                float out_opacityValue = default;
                var result = SDL_GetWindowOpacity(window, &out_opacityValue);
                out_opacity = out_opacityValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetWindowModalFor(SDL_Window modal_window, SDL_Window parent_window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetWindowInputFocus(SDL_Window window);

        [LibraryImport("SDL2", EntryPoint = "SDL_SetWindowGammaRamp")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetWindowGammaRampPtr(SDL_Window window, [NativeTypeName("const Uint16 *")] ushort* red, [NativeTypeName("const Uint16 *")] ushort* green, [NativeTypeName("const Uint16 *")] ushort* blue);

        public static int SDL_SetWindowGammaRamp(SDL_Window window, ReadOnlySpan<ushort> red, ReadOnlySpan<ushort> green, ReadOnlySpan<ushort> blue)
        {
            unsafe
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
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetWindowGammaRamp")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetWindowGammaRampPtr(SDL_Window window, [NativeTypeName("Uint16 *")] ushort* red, [NativeTypeName("Uint16 *")] ushort* green, [NativeTypeName("Uint16 *")] ushort* blue);

        public static int SDL_GetWindowGammaRamp(SDL_Window window, Span<ushort> red, Span<ushort> green, Span<ushort> blue)
        {
            unsafe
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
        }

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetWindowHitTest(SDL_Window window, [NativeTypeName("SDL_HitTest")] delegate* unmanaged[Cdecl]<SDL_Window, SDL_Point*, nint, SDL_HitTestResult> callback, [NativeTypeName("void*")] nint callback_data);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_FlashWindow(SDL_Window window, SDL_FlashOperation operation);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_DestroyWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsScreenSaverEnabled();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_EnableScreenSaver();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_DisableScreenSaver();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GL_LoadLibrary([NativeTypeName("const char *")] byte* path);

        [LibraryImport("SDL2", EntryPoint = "SDL_GL_GetProcAddress")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_GL_GetProcAddressPtr([NativeTypeName("const char *")] byte* proc);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_GL_GetProcAddress(string proc)
        {
            unsafe
            {
                using var procText = new NativeText(proc ?? throw new ArgumentNullException(nameof(proc)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* procPointer = procText)
                {
                    return SDL_GL_GetProcAddressPtr(procPointer);
                }
            }
        }

        public static nint SDL_GL_GetProcAddress(ReadOnlySpan<byte> proc)
        {
            unsafe
            {
                using var procText = new NativeText(proc, stackalloc byte[NativeText.StackSize]);
                fixed (byte* procPointer = procText)
                {
                    return SDL_GL_GetProcAddressPtr(procPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_GL_UnloadLibrary();

        [LibraryImport("SDL2", EntryPoint = "SDL_GL_ExtensionSupported")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_GL_ExtensionSupportedPtr([NativeTypeName("const char *")] byte* extension);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_GL_ExtensionSupported(string extension)
        {
            unsafe
            {
                using var extensionText = new NativeText(extension ?? throw new ArgumentNullException(nameof(extension)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* extensionPointer = extensionText)
                {
                    return SDL_GL_ExtensionSupportedPtr(extensionPointer);
                }
            }
        }

        public static SDL_bool SDL_GL_ExtensionSupported(ReadOnlySpan<byte> extension)
        {
            unsafe
            {
                using var extensionText = new NativeText(extension, stackalloc byte[NativeText.StackSize]);
                fixed (byte* extensionPointer = extensionText)
                {
                    return SDL_GL_ExtensionSupportedPtr(extensionPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_GL_ResetAttributes();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GL_SetAttribute(SDL_GLattr attr, int value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GL_GetAttribute(SDL_GLattr attr, int* value);

        public static int SDL_GL_GetAttribute(SDL_GLattr attr, out int value)
        {
            unsafe
            {
                int valueValue = default;
                var result = SDL_GL_GetAttribute(attr, &valueValue);
                value = valueValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_GLContext")]
        public static safe partial SDL_GLContext SDL_GL_CreateContext(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] SDL_GLContext context);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Window SDL_GL_GetCurrentWindow();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_GLContext")]
        public static safe partial SDL_GLContext SDL_GL_GetCurrentContext();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GL_GetDrawableSize(SDL_Window window, int* w, int* h);

        public static void SDL_GL_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_GL_GetDrawableSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GL_SetSwapInterval(int interval);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GL_GetSwapInterval();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_GL_SwapWindow(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] SDL_GLContext context);

        [NativeTypeName("#define SDL_WINDOWPOS_UNDEFINED_MASK 0x1FFF0000u")]
        public const uint SDL_WINDOWPOS_UNDEFINED_MASK = 0x1FFF0000U;

        [NativeTypeName("#define SDL_WINDOWPOS_UNDEFINED SDL_WINDOWPOS_UNDEFINED_DISPLAY(0)")]
        public const int SDL_WINDOWPOS_UNDEFINED = 536805376;

        [NativeTypeName("#define SDL_WINDOWPOS_CENTERED_MASK 0x2FFF0000u")]
        public const uint SDL_WINDOWPOS_CENTERED_MASK = 0x2FFF0000U;

        [NativeTypeName("#define SDL_WINDOWPOS_CENTERED SDL_WINDOWPOS_CENTERED_DISPLAY(0)")]
        public const int SDL_WINDOWPOS_CENTERED = 805240832;
    }
    #nullable restore
}
