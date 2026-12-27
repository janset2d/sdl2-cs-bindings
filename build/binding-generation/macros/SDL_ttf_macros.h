/* The macros of SDL_ttf.h as functions. SDL_macros.h explains the shape. */
#include "SDL_ttf.h"

static inline void Macro_SDL_TTF_VERSION(SDL_version *X) { SDL_TTF_VERSION(X); }
static inline SDL_bool Macro_SDL_TTF_VERSION_ATLEAST(int X, int Y, int Z) { return (SDL_bool)SDL_TTF_VERSION_ATLEAST(X, Y, Z); }
