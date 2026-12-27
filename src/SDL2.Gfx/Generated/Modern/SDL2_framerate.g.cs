using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Gfx
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct FPSmanager
    {
        [NativeTypeName("Uint32")]
        public uint framecount;

        public float rateticks;

        [NativeTypeName("Uint32")]
        public uint baseticks;

        [NativeTypeName("Uint32")]
        public uint lastticks;

        [NativeTypeName("Uint32")]
        public uint rate;
    }

    #nullable enable
    public static unsafe partial class SDL2_gfx
    {
        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_initFramerate(FPSmanager* manager);

        public static void SDL_initFramerate(out FPSmanager manager)
        {
            manager = default;
            fixed (FPSmanager* managerPointer = &manager)
            {
                SDL_initFramerate(managerPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_setFramerate(FPSmanager* manager, [NativeTypeName("Uint32")] uint rate);

        public static int SDL_setFramerate(ref FPSmanager manager, uint rate)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_setFramerate(managerPointer, rate);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_getFramerate(FPSmanager* manager);

        public static int SDL_getFramerate(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_getFramerate(managerPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_getFramecount(FPSmanager* manager);

        public static int SDL_getFramecount(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_getFramecount(managerPointer);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_framerateDelay(FPSmanager* manager);

        public static uint SDL_framerateDelay(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_framerateDelay(managerPointer);
            }
        }

        [NativeTypeName("#define FPS_UPPER_LIMIT 200")]
        public const int FPS_UPPER_LIMIT = 200;

        [NativeTypeName("#define FPS_LOWER_LIMIT 1")]
        public const int FPS_LOWER_LIMIT = 1;

        [NativeTypeName("#define FPS_DEFAULT 30")]
        public const int FPS_DEFAULT = 30;
    }
    #nullable restore
}
