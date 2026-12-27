using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Gfx
{
    #nullable enable
    public static unsafe partial class SDL2_gfx
    {
        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr rotozoomSurface(SDL_SurfacePtr src, double angle, double zoom, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr rotozoomSurfaceXY(SDL_SurfacePtr src, double angle, double zoomx, double zoomy, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void rotozoomSurfaceSize(int width, int height, double angle, double zoom, int* dstwidth, int* dstheight);

        public static void rotozoomSurfaceSize(int width, int height, double angle, double zoom, out int dstwidth, out int dstheight)
        {
            int dstwidthValue = default;
            int dstheightValue = default;
            rotozoomSurfaceSize(width, height, angle, zoom, &dstwidthValue, &dstheightValue);
            dstwidth = dstwidthValue;
            dstheight = dstheightValue;
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void rotozoomSurfaceSizeXY(int width, int height, double angle, double zoomx, double zoomy, int* dstwidth, int* dstheight);

        public static void rotozoomSurfaceSizeXY(int width, int height, double angle, double zoomx, double zoomy, out int dstwidth, out int dstheight)
        {
            int dstwidthValue = default;
            int dstheightValue = default;
            rotozoomSurfaceSizeXY(width, height, angle, zoomx, zoomy, &dstwidthValue, &dstheightValue);
            dstwidth = dstwidthValue;
            dstheight = dstheightValue;
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr zoomSurface(SDL_SurfacePtr src, double zoomx, double zoomy, int smooth);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void zoomSurfaceSize(int width, int height, double zoomx, double zoomy, int* dstwidth, int* dstheight);

        public static void zoomSurfaceSize(int width, int height, double zoomx, double zoomy, out int dstwidth, out int dstheight)
        {
            int dstwidthValue = default;
            int dstheightValue = default;
            zoomSurfaceSize(width, height, zoomx, zoomy, &dstwidthValue, &dstheightValue);
            dstwidth = dstwidthValue;
            dstheight = dstheightValue;
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr shrinkSurface(SDL_SurfacePtr src, int factorx, int factory);

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr rotateSurface90Degrees(SDL_SurfacePtr src, int numClockwiseTurns);

        /// <include file='../Documentation/SDL2_rotozoom.xml' path='doc/member[@name="SMOOTHING_OFF"]/*'/>
        [NativeTypeName("#define SMOOTHING_OFF 0")]
        public const int SMOOTHING_OFF = 0;

        /// <include file='../Documentation/SDL2_rotozoom.xml' path='doc/member[@name="SMOOTHING_ON"]/*'/>
        [NativeTypeName("#define SMOOTHING_ON 1")]
        public const int SMOOTHING_ON = 1;
    }
    #nullable restore
}
