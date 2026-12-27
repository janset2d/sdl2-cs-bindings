using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    public static unsafe partial class SDL
    {
        [NativeTypeName("#define SDL_INIT_TIMER 0x00000001U")]
        public const uint SDL_INIT_TIMER = 0x00000001U;

        [NativeTypeName("#define SDL_INIT_AUDIO 0x00000010U")]
        public const uint SDL_INIT_AUDIO = 0x00000010U;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_VIDEO"]/*'/>
        [NativeTypeName("#define SDL_INIT_VIDEO 0x00000020U")]
        public const uint SDL_INIT_VIDEO = 0x00000020U;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_JOYSTICK"]/*'/>
        [NativeTypeName("#define SDL_INIT_JOYSTICK 0x00000200U")]
        public const uint SDL_INIT_JOYSTICK = 0x00000200U;

        [NativeTypeName("#define SDL_INIT_HAPTIC 0x00001000U")]
        public const uint SDL_INIT_HAPTIC = 0x00001000U;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_GAMECONTROLLER"]/*'/>
        [NativeTypeName("#define SDL_INIT_GAMECONTROLLER 0x00002000U")]
        public const uint SDL_INIT_GAMECONTROLLER = 0x00002000U;

        [NativeTypeName("#define SDL_INIT_EVENTS 0x00004000U")]
        public const uint SDL_INIT_EVENTS = 0x00004000U;

        [NativeTypeName("#define SDL_INIT_SENSOR 0x00008000U")]
        public const uint SDL_INIT_SENSOR = 0x00008000U;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_NOPARACHUTE"]/*'/>
        [NativeTypeName("#define SDL_INIT_NOPARACHUTE 0x00100000U")]
        public const uint SDL_INIT_NOPARACHUTE = 0x00100000U;

        [NativeTypeName("#define SDL_INIT_EVERYTHING SDL_INIT_TIMER | SDL_INIT_AUDIO | SDL_INIT_VIDEO | SDL_INIT_EVENTS | SDL_INIT_JOYSTICK | SDL_INIT_HAPTIC | SDL_INIT_GAMECONTROLLER | SDL_INIT_SENSOR")]
        public const uint SDL_INIT_EVERYTHING = SDL_INIT_TIMER | SDL_INIT_AUDIO | SDL_INIT_VIDEO | SDL_INIT_EVENTS | SDL_INIT_JOYSTICK | SDL_INIT_HAPTIC | SDL_INIT_GAMECONTROLLER | SDL_INIT_SENSOR;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_Init"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Init([NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_InitSubSystem"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_InitSubSystem([NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_QuitSubSystem"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_QuitSubSystem([NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_WasInit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_WasInit([NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_Quit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Quit();
    }
}
