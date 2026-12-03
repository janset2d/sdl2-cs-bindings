# Callback Fields as Pointer-Sized Structs

Date: 2026-11-30

Use the same pointer-sized callback struct on every target framework. Its `void*` storage
preserves native layout on .NET Framework while its constructor, `Value` property and
conversions preserve the typed Cdecl signature.

## Evidence

A sequential struct containing a function-pointer field, even in a nested struct, uses automatic
layout on .NET Framework. In CLR 4.0.30319.42000, the offsets and size of the generated
`SDL_AudioCVT` differed from the native layout on both architectures. A callback struct backed
by `void*` restored the native values.

| Architecture | Raw function pointer fields: filters offset, filter_index offset, size | Pointer-backed fields: filters offset, filter_index offset, size |
|---|---|---|
| x64 | 48, 40, 128 | 48, 128, 136 |
| x86 | 44, 36, 84 | 40, 80, 88 |

The pointer-backed design also restored native layout for `SDL_AudioSpec` and
`SDL_VirtualJoystickDesc`. Direct struct-pointer imports and calls through callback fields
worked on both architectures. Silk.NET uses the same storage pattern in
[`PfnVoidFunction`](https://github.com/dotnet/Silk.NET/blob/ba3b3f606aed775f3caa187f57e72907e495adb9/src/Core/Silk.NET.Core/Miscellaneous/PfnVoidFunction.cs).

## Considered options

- Forwarding typed struct pointers through private `void*` imports bypasses the marshaller but
  leaves the fields reordered. A callback struct backed by a function-pointer field has the same
  layout problem.
- Using `void*` or `nint` as the field type loses the callback signature. Using those fields
  only on Compat makes compiled references to the field type fail on Modern.
- Explicit field offsets depend on pointer width. The same compatibility asset serves x86 and x64.

## Reversal trigger

Revisit the field representation only if the supported targets drop both .NET Framework and
netstandard2.0.
