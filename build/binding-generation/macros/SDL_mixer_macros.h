/* The macros of SDL_mixer.h as functions. SDL_macros.h explains the shape. */
#include "SDL_mixer.h"

static inline void Macro_SDL_MIXER_VERSION(SDL_version *X) { SDL_MIXER_VERSION(X); }
static inline SDL_bool Macro_SDL_MIXER_VERSION_ATLEAST(int X, int Y, int Z) { return (SDL_bool)SDL_MIXER_VERSION_ATLEAST(X, Y, Z); }
