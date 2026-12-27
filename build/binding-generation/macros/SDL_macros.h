/*
 * SDL's function-like macros as functions, so that the parser translates them. The body stays SDL's; this file adds the
 * types that a macro does not have. The generator takes the prefix Macro_ off the name.
 * A cast stands where C# would not convert by itself: a result that mixes int and Uint32, or an enum in a shift.
 */
#include "SDL.h"

/* SDL_atomic.h */
static inline int Macro_SDL_AtomicIncRef(SDL_atomic_t *a) { return SDL_AtomicIncRef(a); }
static inline SDL_bool Macro_SDL_AtomicDecRef(SDL_atomic_t *a) { return SDL_AtomicDecRef(a) ? SDL_TRUE : SDL_FALSE; }

/* SDL_audio.h */
static inline int Macro_SDL_AUDIO_BITSIZE(SDL_AudioFormat x) { return SDL_AUDIO_BITSIZE(x); }
static inline SDL_bool Macro_SDL_AUDIO_ISFLOAT(SDL_AudioFormat x) { return SDL_AUDIO_ISFLOAT(x) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_AUDIO_ISBIGENDIAN(SDL_AudioFormat x) { return SDL_AUDIO_ISBIGENDIAN(x) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_AUDIO_ISSIGNED(SDL_AudioFormat x) { return SDL_AUDIO_ISSIGNED(x) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_AUDIO_ISINT(SDL_AudioFormat x) { return SDL_AUDIO_ISINT(x) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_AUDIO_ISLITTLEENDIAN(SDL_AudioFormat x) { return SDL_AUDIO_ISLITTLEENDIAN(x) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_AUDIO_ISUNSIGNED(SDL_AudioFormat x) { return SDL_AUDIO_ISUNSIGNED(x) ? SDL_TRUE : SDL_FALSE; }

/* SDL_error.h */
static inline int Macro_SDL_OutOfMemory(void) { return SDL_OutOfMemory(); }
static inline int Macro_SDL_Unsupported(void) { return SDL_Unsupported(); }

/* SDL_events.h */
static inline Uint8 Macro_SDL_GetEventState(Uint32 type) { return SDL_GetEventState(type); }

/* SDL_keycode.h */
static inline SDL_KeyCode Macro_SDL_SCANCODE_TO_KEYCODE(SDL_Scancode X) { return (SDL_KeyCode)SDL_SCANCODE_TO_KEYCODE((int)X); }

/* SDL_mouse.h */
static inline Uint32 Macro_SDL_BUTTON(int X) { return (Uint32)SDL_BUTTON(X); }

/* SDL_pixels.h */
static inline SDL_PixelFormatEnum Macro_SDL_DEFINE_PIXELFOURCC(Uint8 A, Uint8 B, Uint8 C, Uint8 D) { return (SDL_PixelFormatEnum)SDL_DEFINE_PIXELFOURCC(A, B, C, D); }
static inline SDL_PixelFormatEnum Macro_SDL_DEFINE_PIXELFORMAT(SDL_PixelType type, int order, SDL_PackedLayout layout, int bits, int bytes) { return (SDL_PixelFormatEnum)SDL_DEFINE_PIXELFORMAT((int)type, order, (int)layout, bits, bytes); }
static inline int Macro_SDL_PIXELFLAG(SDL_PixelFormatEnum format) { return SDL_PIXELFLAG((int)format); }
static inline SDL_PixelType Macro_SDL_PIXELTYPE(SDL_PixelFormatEnum format) { return (SDL_PixelType)SDL_PIXELTYPE((int)format); }
static inline int Macro_SDL_PIXELORDER(SDL_PixelFormatEnum format) { return SDL_PIXELORDER((int)format); }
static inline SDL_PackedLayout Macro_SDL_PIXELLAYOUT(SDL_PixelFormatEnum format) { return (SDL_PackedLayout)SDL_PIXELLAYOUT((int)format); }
static inline int Macro_SDL_BITSPERPIXEL(SDL_PixelFormatEnum format) { return SDL_BITSPERPIXEL((int)format); }
static inline int Macro_SDL_BYTESPERPIXEL(SDL_PixelFormatEnum format) { return SDL_BYTESPERPIXEL((int)format); }
static inline SDL_bool Macro_SDL_ISPIXELFORMAT_INDEXED(SDL_PixelFormatEnum format) { return SDL_ISPIXELFORMAT_INDEXED((int)format) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_ISPIXELFORMAT_PACKED(SDL_PixelFormatEnum format) { return SDL_ISPIXELFORMAT_PACKED((int)format) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_ISPIXELFORMAT_ARRAY(SDL_PixelFormatEnum format) { return SDL_ISPIXELFORMAT_ARRAY((int)format) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_ISPIXELFORMAT_ALPHA(SDL_PixelFormatEnum format) { return SDL_ISPIXELFORMAT_ALPHA((int)format) ? SDL_TRUE : SDL_FALSE; }
static inline SDL_bool Macro_SDL_ISPIXELFORMAT_FOURCC(SDL_PixelFormatEnum format) { return SDL_ISPIXELFORMAT_FOURCC((int)format) ? SDL_TRUE : SDL_FALSE; }

/* SDL_shape.h */
static inline SDL_bool Macro_SDL_SHAPEMODEALPHA(WindowShapeMode mode) { return SDL_SHAPEMODEALPHA(mode) ? SDL_TRUE : SDL_FALSE; }

/* SDL_stdinc.h */
static inline Uint32 Macro_SDL_FOURCC(Uint8 A, Uint8 B, Uint8 C, Uint8 D) { return SDL_FOURCC(A, B, C, D); }

/* SDL_surface.h */
static inline SDL_bool Macro_SDL_MUSTLOCK(SDL_Surface *S) { return SDL_MUSTLOCK((SDL_Surface *)S) ? SDL_TRUE : SDL_FALSE; }
static inline int Macro_SDL_BlitSurface(SDL_Surface *src, const SDL_Rect *srcrect, SDL_Surface *dst, SDL_Rect *dstrect) { return SDL_BlitSurface(src, srcrect, dst, dstrect); }
static inline int Macro_SDL_BlitScaled(SDL_Surface *src, const SDL_Rect *srcrect, SDL_Surface *dst, SDL_Rect *dstrect) { return SDL_BlitScaled(src, srcrect, dst, dstrect); }

/* SDL_timer.h */
static inline SDL_bool Macro_SDL_TICKS_PASSED(Uint32 A, Uint32 B) { return SDL_TICKS_PASSED(A, B) ? SDL_TRUE : SDL_FALSE; }

/* SDL_version.h */
static inline void Macro_SDL_VERSION(SDL_version *x) { SDL_VERSION(x); }
static inline int Macro_SDL_VERSIONNUM(int X, int Y, int Z) { return SDL_VERSIONNUM(X, Y, Z); }
static inline SDL_bool Macro_SDL_VERSION_ATLEAST(int X, int Y, int Z) { return SDL_VERSION_ATLEAST(X, Y, Z) ? SDL_TRUE : SDL_FALSE; }

/* SDL_video.h */
static inline int Macro_SDL_WINDOWPOS_UNDEFINED_DISPLAY(int X) { return (int)SDL_WINDOWPOS_UNDEFINED_DISPLAY((Uint32)X); }
static inline SDL_bool Macro_SDL_WINDOWPOS_ISUNDEFINED(int X) { return SDL_WINDOWPOS_ISUNDEFINED(X) ? SDL_TRUE : SDL_FALSE; }
static inline int Macro_SDL_WINDOWPOS_CENTERED_DISPLAY(int X) { return (int)SDL_WINDOWPOS_CENTERED_DISPLAY((Uint32)X); }
static inline SDL_bool Macro_SDL_WINDOWPOS_ISCENTERED(int X) { return SDL_WINDOWPOS_ISCENTERED(X) ? SDL_TRUE : SDL_FALSE; }
