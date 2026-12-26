/* vcpkg writes this header for each system. The parse reads this one on every machine. */
#ifndef SDL_config_h_
#define SDL_config_h_

#include "SDL_platform.h"

#define STDC_HEADERS 1
#define HAVE_STDIO_H 1
#define HAVE_STRING_H 1
#define HAVE_STDINT_H 1
#define HAVE_MATH_H 1
#define HAVE_IMMINTRIN_H 1
#define SDL_VIDEO_DRIVER_WINDOWS 1
#define SDL_VIDEO_VULKAN 1

#endif
