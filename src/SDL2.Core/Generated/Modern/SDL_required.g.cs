using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public static unsafe partial class SDL
    {
        [NativeTypeName("#define SDL_INIT_TIMER 0x00000001U")]
        public const SDL_InitFlags SDL_INIT_TIMER = SDL_InitFlags.SDL_INIT_TIMER;

        [NativeTypeName("#define SDL_INIT_AUDIO 0x00000010U")]
        public const SDL_InitFlags SDL_INIT_AUDIO = SDL_InitFlags.SDL_INIT_AUDIO;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_VIDEO"]/*'/>
        [NativeTypeName("#define SDL_INIT_VIDEO 0x00000020U")]
        public const SDL_InitFlags SDL_INIT_VIDEO = SDL_InitFlags.SDL_INIT_VIDEO;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_JOYSTICK"]/*'/>
        [NativeTypeName("#define SDL_INIT_JOYSTICK 0x00000200U")]
        public const SDL_InitFlags SDL_INIT_JOYSTICK = SDL_InitFlags.SDL_INIT_JOYSTICK;

        [NativeTypeName("#define SDL_INIT_HAPTIC 0x00001000U")]
        public const SDL_InitFlags SDL_INIT_HAPTIC = SDL_InitFlags.SDL_INIT_HAPTIC;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_GAMECONTROLLER"]/*'/>
        [NativeTypeName("#define SDL_INIT_GAMECONTROLLER 0x00002000U")]
        public const SDL_InitFlags SDL_INIT_GAMECONTROLLER = SDL_InitFlags.SDL_INIT_GAMECONTROLLER;

        [NativeTypeName("#define SDL_INIT_EVENTS 0x00004000U")]
        public const SDL_InitFlags SDL_INIT_EVENTS = SDL_InitFlags.SDL_INIT_EVENTS;

        [NativeTypeName("#define SDL_INIT_SENSOR 0x00008000U")]
        public const SDL_InitFlags SDL_INIT_SENSOR = SDL_InitFlags.SDL_INIT_SENSOR;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_INIT_NOPARACHUTE"]/*'/>
        [NativeTypeName("#define SDL_INIT_NOPARACHUTE 0x00100000U")]
        public const SDL_InitFlags SDL_INIT_NOPARACHUTE = SDL_InitFlags.SDL_INIT_NOPARACHUTE;

        [NativeTypeName("#define SDL_INIT_EVERYTHING SDL_INIT_TIMER | SDL_INIT_AUDIO | SDL_INIT_VIDEO | SDL_INIT_EVENTS | SDL_INIT_JOYSTICK | SDL_INIT_HAPTIC | SDL_INIT_GAMECONTROLLER | SDL_INIT_SENSOR")]
        public const SDL_InitFlags SDL_INIT_EVERYTHING = SDL_InitFlags.SDL_INIT_EVERYTHING;

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_Init"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_Init([NativeTypeName("Uint32")] SDL_InitFlags flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_InitSubSystem"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_InitSubSystem([NativeTypeName("Uint32")] SDL_InitFlags flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_QuitSubSystem"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_QuitSubSystem([NativeTypeName("Uint32")] SDL_InitFlags flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_WasInit"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial SDL_InitFlags SDL_WasInit([NativeTypeName("Uint32")] SDL_InitFlags flags);

        /// <include file='../Documentation/SDL.xml' path='doc/member[@name="SDL_Quit"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Quit();
    }

    [System.Flags]
    public enum SDL_InitFlags : uint
    {
        SDL_INIT_TIMER = 0x00000001U,
        SDL_INIT_AUDIO = 0x00000010U,
        SDL_INIT_VIDEO = 0x00000020U,
        SDL_INIT_JOYSTICK = 0x00000200U,
        SDL_INIT_HAPTIC = 0x00001000U,
        SDL_INIT_GAMECONTROLLER = 0x00002000U,
        SDL_INIT_EVENTS = 0x00004000U,
        SDL_INIT_SENSOR = 0x00008000U,
        SDL_INIT_NOPARACHUTE = 0x00100000U,
        SDL_INIT_EVERYTHING = SDL_INIT_TIMER | SDL_INIT_AUDIO | SDL_INIT_VIDEO | SDL_INIT_EVENTS | SDL_INIT_JOYSTICK | SDL_INIT_HAPTIC | SDL_INIT_GAMECONTROLLER | SDL_INIT_SENSOR,
    }
}
