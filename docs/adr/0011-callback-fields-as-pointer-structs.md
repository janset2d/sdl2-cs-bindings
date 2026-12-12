# Callback Fields as Pointer-Sized Structs

Date: 2026-12-13

Use the same pointer-sized callback struct on every target framework. Storing the pointer
as `void*` prevents callback fields from triggering field reordering on .NET Framework.
The constructor, `Value` property and conversions preserve the typed Cdecl signature.

## Evidence

The original .NET Framework probe (2026-11-30, CLR 4.0.30319.42000) observed automatic layout
in a sequential struct containing a function-pointer field, even through a nested struct.
For `SDL_AudioCVT`, the CLR placed `filter_index` before `filters`. The pointer-backed
representation restored both field offsets.

Each entry gives the `filters` offset, `filter_index` offset and total size in bytes.
The first two columns of measurements are managed. The last comes from the
[C compiler probe](../../tests/smoke-tests/native-smoke/binding_layout.c) against SDL 2.32.10.

| Windows | Raw function-pointer fields | Pointer-backed fields | Native (MSVC) |
|---|---|---|---|
| x64 | 48, 40, 128 | 48, 128, 136 | 48, 128, 136 |
| x86 | 44, 36, 84 | 40, 80, 88 | 40, 80, 84 |

On x86, `filter_index` occupies bytes 80–83. MSVC aligns the record to four bytes, while the CLR
aligns it to eight and adds four trailing bytes. Adjacent managed records therefore start
88 bytes apart instead of 84. A callback on a single record can succeed despite this mismatch.
The [callback fixture](../../spikes/binding-generators/clangsharp/tests/framework-callbacks/Janset.SDL2.FrameworkCallbacks.Tests/GeneratedCompatSurfaceTests.cs)
checks the offsets and characterizes the size and stride difference separately.
[Layout qualification](../engineering/binding-testing.md#upstream-traceability-and-actual-layout)
compares managed storage with the native measurements and rejects that difference.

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
