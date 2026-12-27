using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum WindowShapeMode : int
    {
        ShapeModeDefault,
        ShapeModeBinarizeAlpha,
        ShapeModeReverseBinarizeAlpha,
        ShapeModeColorKey,
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct SDL_WindowShapeParams
    {
        [FieldOffset(0)]
        [NativeTypeName("Uint8")]
        public safe byte binarizationCutoff;

        [FieldOffset(0)]
        public safe SDL_Color colorKey;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_WindowShapeMode
    {
        public WindowShapeMode mode;

        public SDL_WindowShapeParams parameters;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_CreateShapedWindow")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_Window SDL_CreateShapedWindowPtr([NativeTypeName("const char *")] byte* title, [NativeTypeName("unsigned int")] uint x, [NativeTypeName("unsigned int")] uint y, [NativeTypeName("unsigned int")] uint w, [NativeTypeName("unsigned int")] uint h, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        public static SDL_Window SDL_CreateShapedWindow(string? title, uint x, uint y, uint w, uint h, SDL_WindowFlags flags)
        {
            unsafe
            {
                using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
                fixed (byte* titlePointer = titleText)
                {
                    return SDL_CreateShapedWindowPtr(titlePointer, x, y, w, h, flags);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsShapedWindow([NativeTypeName("const SDL_Window *")] SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetWindowShape(SDL_Window window, SDL_SurfacePtr shape, SDL_WindowShapeMode* shape_mode);

        public static int SDL_SetWindowShape(SDL_Window window, SDL_SurfacePtr shape, ref SDL_WindowShapeMode shape_mode)
        {
            unsafe
            {
                fixed (SDL_WindowShapeMode* shape_modePointer = &shape_mode)
                {
                    return SDL_SetWindowShape(window, shape, shape_modePointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetShapedWindowMode(SDL_Window window, SDL_WindowShapeMode* shape_mode);

        public static int SDL_GetShapedWindowMode(SDL_Window window, out SDL_WindowShapeMode shape_mode)
        {
            unsafe
            {
                SDL_WindowShapeMode shape_modeValue = default;
                var result = SDL_GetShapedWindowMode(window, &shape_modeValue);
                shape_mode = shape_modeValue;
                return result;
            }
        }

        [NativeTypeName("#define SDL_NONSHAPEABLE_WINDOW -1")]
        public const int SDL_NONSHAPEABLE_WINDOW = -1;

        [NativeTypeName("#define SDL_INVALID_SHAPE_ARGUMENT -2")]
        public const int SDL_INVALID_SHAPE_ARGUMENT = -2;

        [NativeTypeName("#define SDL_WINDOW_LACKS_SHAPE -3")]
        public const int SDL_WINDOW_LACKS_SHAPE = -3;
    }
    #nullable restore
}
