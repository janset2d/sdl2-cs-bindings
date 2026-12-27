using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_GetTicks"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_GetTicks();

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_GetTicks64"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetTicks64();

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_GetPerformanceCounter"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetPerformanceCounter();

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_GetPerformanceFrequency"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetPerformanceFrequency();

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_Delay"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Delay([NativeTypeName("Uint32")] uint ms);

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_AddTimer"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_TimerID")]
        public static extern int SDL_AddTimer([NativeTypeName("Uint32")] uint interval, [NativeTypeName("SDL_TimerCallback")] delegate* unmanaged[Cdecl]<uint, nint, uint> callback, [NativeTypeName("void*")] nint param2);

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_RemoveTimer"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_RemoveTimer([NativeTypeName("SDL_TimerID")] int id);
    }
}
