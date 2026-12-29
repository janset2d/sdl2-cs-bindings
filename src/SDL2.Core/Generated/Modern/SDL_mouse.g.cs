using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor"]/*'/>
    public enum SDL_SystemCursor : int
    {
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_ARROW"]/*'/>
        SDL_SYSTEM_CURSOR_ARROW,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_IBEAM"]/*'/>
        SDL_SYSTEM_CURSOR_IBEAM,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_WAIT"]/*'/>
        SDL_SYSTEM_CURSOR_WAIT,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_CROSSHAIR"]/*'/>
        SDL_SYSTEM_CURSOR_CROSSHAIR,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_WAITARROW"]/*'/>
        SDL_SYSTEM_CURSOR_WAITARROW,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_SIZENWSE"]/*'/>
        SDL_SYSTEM_CURSOR_SIZENWSE,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_SIZENESW"]/*'/>
        SDL_SYSTEM_CURSOR_SIZENESW,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_SIZEWE"]/*'/>
        SDL_SYSTEM_CURSOR_SIZEWE,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_SIZENS"]/*'/>
        SDL_SYSTEM_CURSOR_SIZENS,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_SIZEALL"]/*'/>
        SDL_SYSTEM_CURSOR_SIZEALL,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_NO"]/*'/>
        SDL_SYSTEM_CURSOR_NO,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SystemCursor.SDL_SYSTEM_CURSOR_HAND"]/*'/>
        SDL_SYSTEM_CURSOR_HAND,
        SDL_NUM_SYSTEM_CURSORS,
    }

    /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_MouseWheelDirection"]/*'/>
    public enum SDL_MouseWheelDirection : int
    {
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_MouseWheelDirection.SDL_MOUSEWHEEL_NORMAL"]/*'/>
        SDL_MOUSEWHEEL_NORMAL,
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_MouseWheelDirection.SDL_MOUSEWHEEL_FLIPPED"]/*'/>
        SDL_MOUSEWHEEL_FLIPPED,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetMouseFocus"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Window SDL_GetMouseFocus();

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetMouseState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial SDL_MouseButtonFlags SDL_GetMouseState(int* x, int* y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetMouseState(out int, out int)"]/*'/>
        public static SDL_MouseButtonFlags SDL_GetMouseState(out int x, out int y)
        {
            int xValue = default;
            int yValue = default;
            var result = SDL_GetMouseState(&xValue, &yValue);
            x = xValue;
            y = yValue;
            return result;
        }

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetGlobalMouseState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial SDL_MouseButtonFlags SDL_GetGlobalMouseState(int* x, int* y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetGlobalMouseState(out int, out int)"]/*'/>
        public static SDL_MouseButtonFlags SDL_GetGlobalMouseState(out int x, out int y)
        {
            int xValue = default;
            int yValue = default;
            var result = SDL_GetGlobalMouseState(&xValue, &yValue);
            x = xValue;
            y = yValue;
            return result;
        }

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetRelativeMouseState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial SDL_MouseButtonFlags SDL_GetRelativeMouseState(int* x, int* y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetRelativeMouseState(out int, out int)"]/*'/>
        public static SDL_MouseButtonFlags SDL_GetRelativeMouseState(out int x, out int y)
        {
            int xValue = default;
            int yValue = default;
            var result = SDL_GetRelativeMouseState(&xValue, &yValue);
            x = xValue;
            y = yValue;
            return result;
        }

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_WarpMouseInWindow"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_WarpMouseInWindow(SDL_Window window, int x, int y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_WarpMouseGlobal"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_WarpMouseGlobal(int x, int y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SetRelativeMouseMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetRelativeMouseMode(SDL_bool enabled);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_CaptureMouse"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CaptureMouse(SDL_bool enabled);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetRelativeMouseMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GetRelativeMouseMode();

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_CreateCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Cursor SDL_CreateCursor([NativeTypeName("const Uint8 *")] byte* data, [NativeTypeName("const Uint8 *")] byte* mask, int w, int h, int hot_x, int hot_y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_CreateColorCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Cursor SDL_CreateColorCursor(SDL_SurfacePtr surface, int hot_x, int hot_y);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_CreateSystemCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Cursor SDL_CreateSystemCursor(SDL_SystemCursor id);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_SetCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_SetCursor(SDL_Cursor cursor);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Cursor SDL_GetCursor();

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_GetDefaultCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Cursor SDL_GetDefaultCursor();

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_FreeCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_FreeCursor(SDL_Cursor cursor);

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_ShowCursor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_ShowCursor(int toggle);

        [NativeTypeName("#define SDL_BUTTON_LEFT 1")]
        public const int SDL_BUTTON_LEFT = 1;

        [NativeTypeName("#define SDL_BUTTON_MIDDLE 2")]
        public const int SDL_BUTTON_MIDDLE = 2;

        [NativeTypeName("#define SDL_BUTTON_RIGHT 3")]
        public const int SDL_BUTTON_RIGHT = 3;

        [NativeTypeName("#define SDL_BUTTON_X1 4")]
        public const int SDL_BUTTON_X1 = 4;

        [NativeTypeName("#define SDL_BUTTON_X2 5")]
        public const int SDL_BUTTON_X2 = 5;

        [NativeTypeName("#define SDL_BUTTON_LMASK SDL_BUTTON(SDL_BUTTON_LEFT)")]
        public const SDL_MouseButtonFlags SDL_BUTTON_LMASK = SDL_MouseButtonFlags.SDL_BUTTON_LMASK;

        [NativeTypeName("#define SDL_BUTTON_MMASK SDL_BUTTON(SDL_BUTTON_MIDDLE)")]
        public const SDL_MouseButtonFlags SDL_BUTTON_MMASK = SDL_MouseButtonFlags.SDL_BUTTON_MMASK;

        [NativeTypeName("#define SDL_BUTTON_RMASK SDL_BUTTON(SDL_BUTTON_RIGHT)")]
        public const SDL_MouseButtonFlags SDL_BUTTON_RMASK = SDL_MouseButtonFlags.SDL_BUTTON_RMASK;

        [NativeTypeName("#define SDL_BUTTON_X1MASK SDL_BUTTON(SDL_BUTTON_X1)")]
        public const SDL_MouseButtonFlags SDL_BUTTON_X1MASK = SDL_MouseButtonFlags.SDL_BUTTON_X1MASK;

        [NativeTypeName("#define SDL_BUTTON_X2MASK SDL_BUTTON(SDL_BUTTON_X2)")]
        public const SDL_MouseButtonFlags SDL_BUTTON_X2MASK = SDL_MouseButtonFlags.SDL_BUTTON_X2MASK;
    }
    #nullable restore

    [System.Flags]
    public enum SDL_MouseButtonFlags : uint
    {
        SDL_BUTTON_LMASK = (1 << ((1) - 1)),
        SDL_BUTTON_MMASK = (1 << ((2) - 1)),
        SDL_BUTTON_RMASK = (1 << ((3) - 1)),
        SDL_BUTTON_X1MASK = (1 << ((4) - 1)),
        SDL_BUTTON_X2MASK = (1 << ((5) - 1)),
    }
}
