using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_RecordGesture"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RecordGesture([NativeTypeName("SDL_TouchID")] long touchId);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_SaveAllDollarTemplates"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SaveAllDollarTemplates(SDL_RWops dst);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_SaveDollarTemplate"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SaveDollarTemplate([NativeTypeName("SDL_GestureID")] long gestureId, SDL_RWops dst);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_LoadDollarTemplates"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LoadDollarTemplates([NativeTypeName("SDL_TouchID")] long touchId, SDL_RWops src);
    }
}
