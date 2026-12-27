using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_RecordGesture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RecordGesture([NativeTypeName("SDL_TouchID")] long touchId);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_SaveAllDollarTemplates"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SaveAllDollarTemplates(SDL_RWops dst);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_SaveDollarTemplate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SaveDollarTemplate([NativeTypeName("SDL_GestureID")] long gestureId, SDL_RWops dst);

        /// <include file='../Documentation/SDL_gesture.xml' path='doc/member[@name="SDL_LoadDollarTemplates"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LoadDollarTemplates([NativeTypeName("SDL_TouchID")] long touchId, SDL_RWops src);
    }
}
