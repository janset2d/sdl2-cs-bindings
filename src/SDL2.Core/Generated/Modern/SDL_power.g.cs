using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState"]/*'/>
    public enum SDL_PowerState : int
    {
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState.SDL_POWERSTATE_UNKNOWN"]/*'/>
        SDL_POWERSTATE_UNKNOWN,
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState.SDL_POWERSTATE_ON_BATTERY"]/*'/>
        SDL_POWERSTATE_ON_BATTERY,
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState.SDL_POWERSTATE_NO_BATTERY"]/*'/>
        SDL_POWERSTATE_NO_BATTERY,
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState.SDL_POWERSTATE_CHARGING"]/*'/>
        SDL_POWERSTATE_CHARGING,
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_PowerState.SDL_POWERSTATE_CHARGED"]/*'/>
        SDL_POWERSTATE_CHARGED,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_GetPowerInfo"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_PowerState SDL_GetPowerInfo(int* seconds, int* percent);

        /// <include file='../Documentation/SDL_power.xml' path='doc/member[@name="SDL_GetPowerInfo(out int, out int)"]/*'/>
        public static SDL_PowerState SDL_GetPowerInfo(out int seconds, out int percent)
        {
            int secondsValue = default;
            int percentValue = default;
            var result = SDL_GetPowerInfo(&secondsValue, &percentValue);
            seconds = secondsValue;
            percent = percentValue;
            return result;
        }
    }
    #nullable restore
}
