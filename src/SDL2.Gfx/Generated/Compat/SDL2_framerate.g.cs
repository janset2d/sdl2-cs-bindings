using System.Runtime.InteropServices;

namespace Janset.SDL2.Gfx
{
    /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct FPSmanager
    {
        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager.framecount"]/*'/>
        [NativeTypeName("Uint32")]
        public uint framecount;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager.rateticks"]/*'/>
        public float rateticks;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager.baseticks"]/*'/>
        [NativeTypeName("Uint32")]
        public uint baseticks;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager.lastticks"]/*'/>
        [NativeTypeName("Uint32")]
        public uint lastticks;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPSmanager.rate"]/*'/>
        [NativeTypeName("Uint32")]
        public uint rate;
    }

    #nullable enable
    public static unsafe partial class SDL2_gfx
    {
        [DllImport("SDL2_gfx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_initFramerate(FPSmanager* manager);

        public static void SDL_initFramerate(out FPSmanager manager)
        {
            FPSmanager managerValue = default;
            SDL_initFramerate(&managerValue);
            manager = managerValue;
        }

        [DllImport("SDL2_gfx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_setFramerate(FPSmanager* manager, [NativeTypeName("Uint32")] uint rate);

        public static int SDL_setFramerate(ref FPSmanager manager, uint rate)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_setFramerate(managerPointer, rate);
            }
        }

        [DllImport("SDL2_gfx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_getFramerate(FPSmanager* manager);

        public static int SDL_getFramerate(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_getFramerate(managerPointer);
            }
        }

        [DllImport("SDL2_gfx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_getFramecount(FPSmanager* manager);

        public static int SDL_getFramecount(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_getFramecount(managerPointer);
            }
        }

        [DllImport("SDL2_gfx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_framerateDelay(FPSmanager* manager);

        public static uint SDL_framerateDelay(ref FPSmanager manager)
        {
            fixed (FPSmanager* managerPointer = &manager)
            {
                return SDL_framerateDelay(managerPointer);
            }
        }

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPS_UPPER_LIMIT"]/*'/>
        [NativeTypeName("#define FPS_UPPER_LIMIT 200")]
        public const int FPS_UPPER_LIMIT = 200;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPS_LOWER_LIMIT"]/*'/>
        [NativeTypeName("#define FPS_LOWER_LIMIT 1")]
        public const int FPS_LOWER_LIMIT = 1;

        /// <include file='../Documentation/SDL2_framerate.xml' path='doc/member[@name="FPS_DEFAULT"]/*'/>
        [NativeTypeName("#define FPS_DEFAULT 30")]
        public const int FPS_DEFAULT = 30;
    }
    #nullable restore
}
