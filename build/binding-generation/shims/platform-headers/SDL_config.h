/* vcpkg writes another SDL_config.h on each system. This one replaces it, so that every machine reads the same SDL. */
#ifndef SDL_config_h_
#define SDL_config_h_

#include "SDL_platform.h"

#define HAVE_STDIO_H 1
#define STDC_HEADERS 1
#define HAVE_STRING_H 1
#define HAVE_WCHAR_H 1
#define HAVE_STDINT_H 1
#define HAVE_CTYPE_H 1
#define HAVE_MATH_H 1
#define HAVE_FLOAT_H 1
#define SDL_VIDEO_DRIVER_WINDOWS 1
#define SDL_VIDEO_VULKAN 1

#endif
