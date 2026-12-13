# Borrow audio conversion records in place

Date: 2026-12-13

Separate caller-owned capacity from a borrowed view of one `SDL_AudioCVT`. The
[header](https://github.com/libsdl-org/SDL/blob/release-2.32.10/include/SDL_audio.h#L214-L241)
packs the record conditionally. A single sequential CLR record cannot express all the observed
layouts. The [callback representation](0011-callback-fields-as-pointer-structs.md) fixes field
reordering but cannot fix packing. Treating a callback pointer as maximum-sized storage would
read beyond a native record on Windows x86 and Unix.

## Why not copy back?

SDL [passes the same address down the filter chain](https://github.com/libsdl-org/SDL/blob/release-2.32.10/src/audio/SDL_audiocvt.c#L263-L323).
In the 2026-12-13 experiment, *SDL_AudioCVT: what the caller can observe*, both adapters
returned a converted length of 29. Only the direct view let the inner filter observe 27 through
the caller's original pointer and kept its write of 30 to `len`. Copy-back restored 32.
The [regression test](../../spikes/binding-generators/clangsharp/tests/abi-tests/AudioCvtAbiTests.cs)
exercises a native byte swap followed by two managed filters.

The [binding contract](../architecture/binding-abi-policy.md#audio-conversion-records) trades
addressable fields for explicit borrowing and unaligned access. Revisit it if the supported
native layouts converge and a single verified managed record can preserve both stride and aliasing.
