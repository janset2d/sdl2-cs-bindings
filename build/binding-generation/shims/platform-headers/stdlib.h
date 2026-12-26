#pragma once
#include <stddef.h>
/* SDL_bits.h calls it without an include of its own. */
extern "C" unsigned char _BitScanReverse(unsigned long *index, unsigned long mask);
