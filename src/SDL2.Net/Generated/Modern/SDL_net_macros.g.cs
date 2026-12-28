namespace Janset.SDL2.Net
{
    #nullable enable
    public static unsafe partial class SDL_net
    {
        public static void SDL_NET_VERSION(SDL_version* X)
        {
            {
                (X)->major = 2;
                (X)->minor = 2;
                (X)->patch = 0;
            };
        }

        public static void SDL_NET_VERSION(out SDL_version X)
        {
            SDL_version XValue = default;
            SDL_NET_VERSION(&XValue);
            X = XValue;
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDL_NET_VERSION_ATLEAST"]/*'/>
        public static SDL_bool SDL_NET_VERSION_ATLEAST(int X, int Y, int Z)
        {
            return (SDL_bool)((2 >= X) && (2 > X || 2 >= Y) && (2 > X || 2 > Y || 0 >= Z));
        }
    }
    #nullable restore
}
