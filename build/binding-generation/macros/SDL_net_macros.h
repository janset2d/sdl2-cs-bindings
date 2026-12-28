/* The macros of SDL_net.h as functions. SDL_macros.h explains the shape. */
#include "SDL_net.h"

static inline void Macro_SDL_NET_VERSION(SDL_version *X) { SDL_NET_VERSION(X); }
static inline SDL_bool Macro_SDL_NET_VERSION_ATLEAST(int X, int Y, int Z) { return (SDL_bool)SDL_NET_VERSION_ATLEAST(X, Y, Z); }
