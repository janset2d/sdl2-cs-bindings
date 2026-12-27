namespace Janset.SDL2.Mixer
{
    #nullable enable
    public static unsafe partial class SDL_mixer
    {
        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="SDL_MIXER_VERSION"]/*'/>
        public static void SDL_MIXER_VERSION(SDL_version* X)
        {
            {
                (X)->major = 2;
                (X)->minor = 8;
                (X)->patch = 2;
            };
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="SDL_MIXER_VERSION(out SDL_version)"]/*'/>
        public static void SDL_MIXER_VERSION(out SDL_version X)
        {
            SDL_version XValue = default;
            SDL_MIXER_VERSION(&XValue);
            X = XValue;
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="SDL_MIXER_VERSION_ATLEAST"]/*'/>
        public static SDL_bool SDL_MIXER_VERSION_ATLEAST(int X, int Y, int Z)
        {
            return (SDL_bool)((2 >= X) && (2 > X || 8 >= Y) && (2 > X || 8 > Y || 2 >= Z));
        }
    }
    #nullable restore
}
