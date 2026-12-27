using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode"]/*'/>
    [System.Flags]
    public enum SDL_BlendMode : int
    {
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode.SDL_BLENDMODE_NONE"]/*'/>
        SDL_BLENDMODE_NONE = 0x00000000,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode.SDL_BLENDMODE_BLEND"]/*'/>
        SDL_BLENDMODE_BLEND = 0x00000001,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode.SDL_BLENDMODE_ADD"]/*'/>
        SDL_BLENDMODE_ADD = 0x00000002,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode.SDL_BLENDMODE_MOD"]/*'/>
        SDL_BLENDMODE_MOD = 0x00000004,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendMode.SDL_BLENDMODE_MUL"]/*'/>
        SDL_BLENDMODE_MUL = 0x00000008,
        SDL_BLENDMODE_INVALID = 0x7FFFFFFF,
    }

    /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation"]/*'/>
    public enum SDL_BlendOperation : int
    {
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation.SDL_BLENDOPERATION_ADD"]/*'/>
        SDL_BLENDOPERATION_ADD = 0x1,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation.SDL_BLENDOPERATION_SUBTRACT"]/*'/>
        SDL_BLENDOPERATION_SUBTRACT = 0x2,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation.SDL_BLENDOPERATION_REV_SUBTRACT"]/*'/>
        SDL_BLENDOPERATION_REV_SUBTRACT = 0x3,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation.SDL_BLENDOPERATION_MINIMUM"]/*'/>
        SDL_BLENDOPERATION_MINIMUM = 0x4,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendOperation.SDL_BLENDOPERATION_MAXIMUM"]/*'/>
        SDL_BLENDOPERATION_MAXIMUM = 0x5,
    }

    /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor"]/*'/>
    public enum SDL_BlendFactor : int
    {
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ZERO"]/*'/>
        SDL_BLENDFACTOR_ZERO = 0x1,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ONE"]/*'/>
        SDL_BLENDFACTOR_ONE = 0x2,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_SRC_COLOR"]/*'/>
        SDL_BLENDFACTOR_SRC_COLOR = 0x3,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ONE_MINUS_SRC_COLOR"]/*'/>
        SDL_BLENDFACTOR_ONE_MINUS_SRC_COLOR = 0x4,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_SRC_ALPHA"]/*'/>
        SDL_BLENDFACTOR_SRC_ALPHA = 0x5,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ONE_MINUS_SRC_ALPHA"]/*'/>
        SDL_BLENDFACTOR_ONE_MINUS_SRC_ALPHA = 0x6,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_DST_COLOR"]/*'/>
        SDL_BLENDFACTOR_DST_COLOR = 0x7,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ONE_MINUS_DST_COLOR"]/*'/>
        SDL_BLENDFACTOR_ONE_MINUS_DST_COLOR = 0x8,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_DST_ALPHA"]/*'/>
        SDL_BLENDFACTOR_DST_ALPHA = 0x9,
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_BlendFactor.SDL_BLENDFACTOR_ONE_MINUS_DST_ALPHA"]/*'/>
        SDL_BLENDFACTOR_ONE_MINUS_DST_ALPHA = 0xA,
    }

    public static partial class SDL
    {
        /// <include file='../Documentation/SDL_blendmode.xml' path='doc/member[@name="SDL_ComposeCustomBlendMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_BlendMode SDL_ComposeCustomBlendMode(SDL_BlendFactor srcColorFactor, SDL_BlendFactor dstColorFactor, SDL_BlendOperation colorOperation, SDL_BlendFactor srcAlphaFactor, SDL_BlendFactor dstAlphaFactor, SDL_BlendOperation alphaOperation);
    }
}
