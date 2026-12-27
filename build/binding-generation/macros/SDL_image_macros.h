/* The macros of SDL_image.h as functions. SDL_macros.h explains the shape. */
#include "SDL_image.h"

static inline void Macro_SDL_IMAGE_VERSION(SDL_version *X) { SDL_IMAGE_VERSION(X); }
static inline SDL_bool Macro_SDL_IMAGE_VERSION_ATLEAST(int X, int Y, int Z) { return (SDL_bool)SDL_IMAGE_VERSION_ATLEAST(X, Y, Z); }
