using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Gfx
{
    #nullable enable
    public static unsafe partial class SDL2_gfx
    {
        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* rotozoomSurface(SDL_Surface* src, double angle, double zoom, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* rotozoomSurfaceXY(SDL_Surface* src, double angle, double zoomx, double zoomy, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void rotozoomSurfaceSize(int width, int height, double angle, double zoom, int* dstwidth, int* dstheight);

        public static void rotozoomSurfaceSize(int width, int height, double angle, double zoom, out int dstwidth, out int dstheight)
        {
            dstwidth = default;
            dstheight = default;
            fixed (int* dstwidthPointer = &dstwidth)
            fixed (int* dstheightPointer = &dstheight)
            {
                rotozoomSurfaceSize(width, height, angle, zoom, dstwidthPointer, dstheightPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void rotozoomSurfaceSizeXY(int width, int height, double angle, double zoomx, double zoomy, int* dstwidth, int* dstheight);

        public static void rotozoomSurfaceSizeXY(int width, int height, double angle, double zoomx, double zoomy, out int dstwidth, out int dstheight)
        {
            dstwidth = default;
            dstheight = default;
            fixed (int* dstwidthPointer = &dstwidth)
            fixed (int* dstheightPointer = &dstheight)
            {
                rotozoomSurfaceSizeXY(width, height, angle, zoomx, zoomy, dstwidthPointer, dstheightPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* zoomSurface(SDL_Surface* src, double zoomx, double zoomy, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void zoomSurfaceSize(int width, int height, double zoomx, double zoomy, int* dstwidth, int* dstheight);

        public static void zoomSurfaceSize(int width, int height, double zoomx, double zoomy, out int dstwidth, out int dstheight)
        {
            dstwidth = default;
            dstheight = default;
            fixed (int* dstwidthPointer = &dstwidth)
            fixed (int* dstheightPointer = &dstheight)
            {
                zoomSurfaceSize(width, height, zoomx, zoomy, dstwidthPointer, dstheightPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* shrinkSurface(SDL_Surface* src, int factorx, int factory);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* rotateSurface90Degrees(SDL_Surface* src, int numClockwiseTurns);

        [NativeTypeName("#define SMOOTHING_OFF 0")]
        public const int SMOOTHING_OFF = 0;

        [NativeTypeName("#define SMOOTHING_ON 1")]
        public const int SMOOTHING_ON = 1;
    }
    #nullable restore
}
