using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="WindowShapeMode"]/*'/>
    public enum WindowShapeMode : int
    {
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="WindowShapeMode.ShapeModeDefault"]/*'/>
        ShapeModeDefault,
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="WindowShapeMode.ShapeModeBinarizeAlpha"]/*'/>
        ShapeModeBinarizeAlpha,
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="WindowShapeMode.ShapeModeReverseBinarizeAlpha"]/*'/>
        ShapeModeReverseBinarizeAlpha,
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="WindowShapeMode.ShapeModeColorKey"]/*'/>
        ShapeModeColorKey,
    }

    /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_WindowShapeParams"]/*'/>
    [StructLayout(LayoutKind.Explicit)]
    public partial struct SDL_WindowShapeParams
    {
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_WindowShapeParams.binarizationCutoff"]/*'/>
        [FieldOffset(0)]
        [NativeTypeName("Uint8")]
        public byte binarizationCutoff;

        [FieldOffset(0)]
        public SDL_Color colorKey;
    }

    /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_WindowShapeMode"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_WindowShapeMode
    {
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_WindowShapeMode.mode"]/*'/>
        public WindowShapeMode mode;

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_WindowShapeMode.parameters"]/*'/>
        public SDL_WindowShapeParams parameters;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_CreateShapedWindow"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_CreateShapedWindow")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Window SDL_CreateShapedWindowPtr([NativeTypeName("const char *")] byte* title, [NativeTypeName("unsigned int")] uint x, [NativeTypeName("unsigned int")] uint y, [NativeTypeName("unsigned int")] uint w, [NativeTypeName("unsigned int")] uint h, [NativeTypeName("Uint32")] SDL_WindowFlags flags);

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_CreateShapedWindow(string, uint, uint, uint, uint, SDL_WindowFlags)"]/*'/>
        public static SDL_Window SDL_CreateShapedWindow(string? title, uint x, uint y, uint w, uint h, SDL_WindowFlags flags)
        {
            using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
            fixed (byte* titlePointer = titleText)
            {
                return SDL_CreateShapedWindowPtr(titlePointer, x, y, w, h, flags);
            }
        }

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_IsShapedWindow"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IsShapedWindow([NativeTypeName("const SDL_Window *")] SDL_Window window);

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_SetWindowShape"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetWindowShape(SDL_Window window, SDL_SurfacePtr shape, SDL_WindowShapeMode* shape_mode);

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_SetWindowShape(SDL_Window, SDL_SurfacePtr, ref SDL_WindowShapeMode)"]/*'/>
        public static int SDL_SetWindowShape(SDL_Window window, SDL_SurfacePtr shape, ref SDL_WindowShapeMode shape_mode)
        {
            fixed (SDL_WindowShapeMode* shape_modePointer = &shape_mode)
            {
                return SDL_SetWindowShape(window, shape, shape_modePointer);
            }
        }

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_GetShapedWindowMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetShapedWindowMode(SDL_Window window, SDL_WindowShapeMode* shape_mode);

        /// <include file='../Documentation/SDL_shape.xml' path='doc/member[@name="SDL_GetShapedWindowMode(SDL_Window, out SDL_WindowShapeMode)"]/*'/>
        public static int SDL_GetShapedWindowMode(SDL_Window window, out SDL_WindowShapeMode shape_mode)
        {
            SDL_WindowShapeMode shape_modeValue = default;
            var result = SDL_GetShapedWindowMode(window, &shape_modeValue);
            shape_mode = shape_modeValue;
            return result;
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
