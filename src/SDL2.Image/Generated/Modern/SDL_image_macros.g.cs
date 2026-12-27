namespace Janset.SDL2.Image
{
    #nullable enable
    public static unsafe partial class SDL_image
    {
        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="SDL_IMAGE_VERSION"]/*'/>
        public static void SDL_IMAGE_VERSION(SDL_version* X)
        {
            {
                (X)->major = 2;
                (X)->minor = 8;
                (X)->patch = 12;
            };
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="SDL_IMAGE_VERSION(out SDL_version)"]/*'/>
        public static void SDL_IMAGE_VERSION(out SDL_version X)
        {
            SDL_version XValue = default;
            SDL_IMAGE_VERSION(&XValue);
            X = XValue;
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="SDL_IMAGE_VERSION_ATLEAST"]/*'/>
        public static SDL_bool SDL_IMAGE_VERSION_ATLEAST(int X, int Y, int Z)
        {
            return (SDL_bool)((2 >= X) && (2 > X || 8 >= Y) && (2 > X || 8 > Y || 12 >= Z));
        }
    }
    #nullable restore
}
