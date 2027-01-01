# Binding ABI and API Policy

Date: 2027-01-01

This document owns native-to-managed translation and public API shape.
[Generation](binding-generation.md) owns input authority, determinism, configuration and promotion
evidence. Change policy and its tests together; investigate code/policy drift through
[workflow](../engineering/workflow.md#deviation), not an undocumented exception.

## Binding tier and friendly tier

Each family has one public `static unsafe partial class`, split across partial files.
[ADR-0006](../adr/0006-one-public-class-per-family.md) records the decision. Typed, C-named public
P/Invokes form the **binding tier**. Ergonomic overloads form the **friendly tier** in the same class.
Use a private extern behind a public managed method only when that member's public shape cannot
be the extern, such as platform-varying C `long`, or when the call has to let a delegate go that another call keeps alive, such as `SDL_RemoveTimer`. This is **per-member ABI demotion**, not a second
raw container or a set of uniform forwarding wrappers.

Allocation, changed arity or changed call shape identifies a friendly operation. Type substitution
that preserves arity and wire shape belongs in the binding tier. Pointer-preserving forms remain
available where honest. Before the first release candidate, every public function also has a safe
alternative or a written reason why it cannot have one. A public preview may ship without the last of them.
SDL2-CS compatibility is best-effort evidence, not the API target. Never emit a declaration that
misrepresents the ABI merely to claim coverage.

Public namespace and class identity come from family configuration. The namespace is the package name, and Core drops its
last part: `Janset.SDL2`, `Janset.SDL2.Image`. Parse views are attribution
metadata, not public class names. Every function has one public signature across TFMs; import
attributes and implementation details may differ.
One reviewed API text per family, compared with the asset of every TFM, and package validation in strict
compatible-framework mode enforce one public signature per function.
[ADR-0009](../adr/0009-target-frameworks.md)
owns the target-framework policy; read evaluated values from [build properties](../../Directory.Build.props).
Compatibility packages such as System.Memory are acceptable when package smoke proves their use;
they must not fake a platform-sensitive ABI primitive.
A new shipped dependency is a maintainer decision recorded with its consumer; no package is added for a
capability no scheduled work consumes.

## Names and UTF-8 conveniences

1. Where a managed text form exists, it owns the C name and its raw `byte*` sibling is `<CName>Ptr`. A
   function gets that form only when encoding, null, ownership and aliasing of the text are known. Until
   then, and for bytes that are not text, the raw form keeps the C name. A pointer form also becomes
   `<CName>Ptr` where a `null` fits its friendly form as well: an optional struct or a table of a fixed size, without a `ref`, an `out`,
   a missing count or a span for a typed pointer that tells the two apart. Otherwise both share the C name.
2. Two overloads with the same name and arity may both accept the `null` literal at a position only when the
   header gives NULL no meaning there. The string form then carries `OverloadResolutionPriority(1)`: where it
   fits the other arguments it takes the literal and refuses it before the call. Beside a byte span the
   literal is an empty span. A compiler older than C# 13 does not know the priority and reports a literal that
   fits both forms as ambiguous.
3. Generation fails when an emitted name collides with a native symbol. Otherwise preserve C names,
   including gfx's mixed prefixed and unprefixed functions; do not derive names from the class prefix.

Use managed strings for text and `ReadOnlySpan<byte>` for caller-owned UTF-8. Do not introduce a
unifying Utf8String wrapper, UTF-16 span overloads or an Unsafe_ renaming convention.
A byte-span sibling has the same C name and applies only to a parameter that is non-nullable in C. Recognize an
existing terminator; otherwise make a bounded terminated copy without reading past caller-owned memory. The
bytes must not change until the call returns, its callbacks included. An empty span is an empty text, not NULL. Convert eligible parameters together instead of creating a
cartesian overload set.

A call with ordinary text leaves no garbage once the pool is warm: the bytes stand on the stack of the call or
in an array borrowed from the shared pool. Text ends at its first zero, as in C. An unpaired surrogate becomes
the replacement character, and that costs an allocation.
A Latin-1 parameter refuses a character above U+00FF, because the font would show another one. A returned
text is one copy, and nothing frees what SDL owns; `<CName>Ptr` gives the bytes themselves. NULL stays `null`, or is an empty text where
the header promises a text.
`SDL.PtrToStringUTF8` turns the pointer into a string on every framework, `null` for NULL, and frees nothing: a read that frees makes the second read an error.
A text that SDL allocates for the caller, such as the clipboard, goes back to SDL as soon as it is copied. Only who calls
`<CName>Ptr` frees it with `SDL_free`. The bytes are read as UTF-8, as the headers say, but SDL passes some on as the system has them:
a path on Linux, and an old X11 clipboard. What is not UTF-8 there shows replacement characters, and the pointer form has the bytes.
SDL's own rules hold until the copy is made: another thread must not remove the device or reuse the buffer
that the text comes from. `SDL_GetHint` can return an environment variable, which Windows gives in the code
page of the process.
`friendly_forms` in the manifest names what stands for each text and each pointer of a function, and `raw_forms` the
functions that only have their pointer form, with the reason.

## Pointers without `unsafe`

A function has one friendly form with every pointer converted, not one for each combination; a UTF-8 span beside the
`string` is the only second one.

| In C | Friendly form | What it does |
|---|---|---|
| `const T *`, one value | `in T` | Passes the address of the caller's value |
| `const T *`, one value or NULL | `T?`, with `null` as default at the end of the list | NULL for `null`, otherwise the address of a copy on the stack |
| `T *` that SDL fills | `out T` | Gives the default when SDL leaves the value alone because it failed. The variable may also be an input of the same call. A NULL that only says "not needed" is `out _` |
| `T *` that SDL reads and changes | `ref T` | Passes the address of the caller's value |
| `const T *` or `T *` with a count | `ReadOnlySpan<T>` or `Span<T>` | The count is the length. Spans that share a count must have the same length |
| Pixels with a pitch | `ReadOnlySpan<byte>` or `Span<byte>` | Computes how many bytes SDL reads or writes, and throws an `ArgumentException` with both numbers before the call when the span is shorter |
| A table of a fixed size | the same | Refuses a shorter one before the call |
| `const Uint16 *` text | `string` | Passes the UTF-16 units of the string itself, which already ends with a zero. SDL_ttf reads each unit as one character, so it shows no character outside the first 65,536 |
| `T *` that SDL changes, or NULL, as the last parameter | `ref T`, and a form without the parameter | A `ref` cannot be null, so leaving it out passes NULL |
| A returned pointer to one value of the caller's kind | `T`, or `T?` where C returns NULL | A copy |
| A returned array with its count | `ReadOnlySpan<T>` | A view of SDL's memory, no copy. Only where the array lives as long as SDL |
| Bytes that SDL allocates for the caller, with their length, as the result or behind a `Uint8 **` | `byte[]?` | Copies them and gives the memory back at once, also when the copy fails. `null` says that SDL returned NULL, and no bytes are an empty array. SDL takes a read that fails for the end of a file, so `SDL_LoadFile_RW` gives an empty array for a stream that only writes, and `SDL_GetError` has the reason |

A function that only tolerates NULL takes `in`: `SDL_RectEmpty` answers for a NULL, but its header describes the area of a rectangle.
An empty span is an empty array, not NULL, so SDL decides about it as in C: drawing nothing succeeds. Where NULL has a meaning of its own, as
for the indices of `SDL_RenderGeometry` or the events of `SDL_PeepEvents`, the empty span is NULL. A NULL that changes what a function with an
`out` value does stays with the pointer form: `SDL_PollEvent(null)` only asks whether an event waits.
None of these forms allocates, except for the array of the last row. Bytes above 2 GB fit in no array: the form throws, and only the one with the address,
such as `SDL_LoadFile(file, out var size)`, or the pointer form can load them. The memory of the caller is only valid during the call, so a function that keeps the pointer gets none of them. Neither does
one that can go past the length it was given, such as the HID functions, whose backends move the report by a byte, and `SDL_SetPaletteColors`, where a wrong `firstcolor` makes the
length negative.
A friendly form guards the memory that the caller passes and nothing else. A handle that was destroyed is as wrong as in C.
An untyped `default` for an `in` parameter means the pointer form; write `default(SDL_Rect)`.
A pointer that C calls `void *` is a `nint` here. With a number or the address of one beside it, whatever its name, the roster asks for a decision as for a typed pointer.
When the number is its length, it is a buffer, and the friendly form takes a span of bytes. `SDL_RWread` and `SDL_RWwrite` count elements of a size in C; their forms count bytes.
Without a number it is a value that SDL hands on, such as the user data of a callback.

Pixels need `(rows - 1) * pitch` bytes and the bytes of the last row. YV12, IYUV, NV12 and NV21 in one buffer need whole rows, `height * pitch` and
then `2 * ((height + 1) / 2) * ((pitch + 1) / 2)`, because a conversion in place copies the last row up to its pitch; for every other call
that is a few bytes more than SDL touches. A rectangle counts with the part
inside the texture or the viewport, and only that part goes on to SDL. `SDL_RenderReadPixels` sets the scale to one for a moment to learn the
viewport in pixels. These forms refuse three things that C accepts, because SDL 2.32.10 can leave the buffer then: a pitch that is negative or shorter than a row,
a negative size, and YUV pixels of size zero. Some of these calls work in C, such as one row with a wrong pitch or a copy of an empty YUV picture, and they are refused
all the same. The forms with an address stay as C has them, for memory such as that of `SDL_LockTexture`.

Pointer shape alone never establishes ownership or lifetime. String conveniences do not take
ownership of returned native storage unless the SDL contract explicitly requires it.

## Function inclusion and variadics

Trace functions to pinned public headers, or an explicitly required declaration from an excluded
umbrella header. Core dynapi/export evidence validates function **names**, not signatures or layouts.
Satellites use their public declaration/export evidence: Image/Mixer/Ttf use DECLSPEC; gfx uses
per-header scope macros. Attribute platform-only functions to their exposing view. Startup glue,
application entry points and dynapi internals are not ordinary public functions.

Core excludes the application's `SDL_main` entry point, the `SDL_WinRTRunApp`, `SDL_UIKitRunApp`
and `SDL_GDKRunApp` launchers, and the internal `SDL_DYNAPI_entry` loader hook. Keep
`SDL_SetMainReady` in the neutral view, `SDL_RegisterApp` and `SDL_UnregisterApp` in the
Windows views, and `SDL_GDKSuspendComplete` in the GDK view.

Exclude a BCL-replaceable helper only when all conditions hold: a direct BCL equivalent is at least
as ergonomic; SDL2-CS does not expose it; and no SDL symbol transitively depends on it in pinned
headers. An equivalent gives the same result, which a run of both shows. Record the three proofs, the exact call
and the frameworks without it in per-header configuration. Standing examples are SDL_iconv_open/close/iconv/iconv_string,
`SDL_snprintf` and `SDL_asprintf`. `SDL_sscanf` stays excluded pending
[#209](https://github.com/janset2d/sdl2-cs-bindings/issues/209).
An excluded function does not automatically exclude its typedef; classify any harmless residue.

C ellipsis is not a portable C# P/Invoke contract. A deliberately mapped variadic exposes only its
fixed prefix and an explicit preformatted UTF-8 contract. It is not reported as exact varargs ABI.
Do not use `__arglist`. Keep `FILE`, `_IO_FILE`, `va_list` and `__va_list_tag` APIs deferred unless
portable mapping is deliberately designed. This includes SDL_RWFromFP, SDL_LogMessageV,
SDL_vsnprintf, SDL_vsscanf and SDL_vasprintf.

A mapped variadic keeps the C name and takes its fixed prefix without the format, then `string message`.
The message is encoded as UTF-8, every `%` is doubled and a NUL terminator is appended; the result is
the native format, with no variable arguments. SDL's formatter recovers the text exactly and
reads no variable argument. A null message or one with an embedded NUL is refused before SDL is
called. The bytes are borrowed from the shared array pool, so an ordinary call allocates nothing once the
pool is warm. A message with an unpaired surrogate still allocates, and on .NET Framework one of more than
about 350,000 characters, because that pool keeps no larger array.

As with every SDL log message, the logger removes one trailing LF and the CR immediately before it,
if present.

`SDL_SetError` stores the error text, including trailing newlines.

## Scalars

| C concept | Managed wire concept |
|---|---|
| Sint8 / Uint8 | sbyte / byte |
| Sint16 / Uint16 | short / ushort |
| Sint32 / Uint32 | int / uint |
| Sint64 / Uint64 | long / ulong |
| size_t | nuint |
| ptrdiff_t | nint |
| Pointer/userdata | Honest typed pointer, void pointer or nint; never infer a scalar width from pointer size |

### C long and unsigned long

Windows LLP64 uses 32-bit C long on every supported Windows architecture. Unix LP64 targets use
64 bits. nint/nuint are therefore wrong for shared C-long signatures on Windows x64/ARM64.
CLong/CULong model the native width on modern TFMs, but are not available on every compatibility TFM.
Modern TFMs use them only in private imports; no public member exposes them.

Normalize the public member to managed long/ulong where required, behind private exact-width
imports. Range-check Windows input parameters before narrowing: a value outside 32 bits throws
ArgumentOutOfRangeException naming the parameter, before any native call. Compatibility dispatch
selects the correct Windows or Unix width at runtime; do not invent a same-named portable CLong polyfill.
Typedefs such as SDL_threadID inherit this policy. Preserve thread identifiers: ManagedThreadId is
a different identifier space, not a substitute. TTF_OpenFontIndex variants require the **input** path;
TTF_FontFaces and Core thread identifiers also exercise returns. Test both from the foundation.

### SDL_bool

[ADR-0007](../adr/0007-sdl-bool-abi-struct.md) requires an ABI-exact struct with implicit conversions
to and from bool. SDL2 storage is int-sized; false is zero and every nonzero native value converts to
true. `SDL_FALSE` and `SDL_TRUE` remain static members. Equality and hashing compare the boolean
meaning, not the stored integer. A public constructor takes the raw native int; a bool converts to 0
or 1. Functions that take or return SDL_bool get no extra bool overloads. Use the ABI-exact struct
rather than an enum. Apply this meaning only to native SDL_bool, never to an arbitrary integer return.
`ToString()` prints `SDL_FALSE` for zero and `SDL_TRUE` for every other value.
SDL3's native bool is one byte and needs a separate exact representation.

### wchar_t

Windows wchar_t is two bytes; Unix targets generally use four. Neither char* nor int* is a portable
shared mapping. Use opaque nint for shared wchar_t pointer parameters, returns and fields.
Windows-only APIs retain platform attribution. Friendly decoding must choose UTF-16 on Windows
and UTF-32 on POSIX with tests; it does not repair a falsely typed ABI. The
[generation mechanism](binding-generation.md#wchar_t-and-foreign-types) owns the actual remap path.

## Opaque handles and ownership

An SDL-owned opaque handle is a public readonly partial value type over one nint field, with
sequential layout, Value, IsNull/IsNotNull/Null, DangerousGetHandle, full equality and explicit
conversions to/from nint. No implicit handle conversion weakens its type safety.
`ToString()` prints the unsigned address in hexadecimal with a `0x` prefix and no leading zeros, independent of culture. A null handle prints `0x0`.
Pass a single-pointer handle by value at parameter, return and field positions; retain double
pointers and out positions where required. The one-pointer storage must remain ABI-equivalent.

Prefer the public typedef name over the struct tag: SDL_hid_device, not a second SDL_hid_device_;
SDL_sem, not a second SDL_semaphore. Detect empty structs used as pointers without a Core-prefix
assumption. Force-opaque exceptions have config entries and rationale that change with this policy.
SDL_RWops and SDL_SysWMmsg remain quarantined, because neither has one layout.

Satellite generation resolves Core handles from configuration, not another family's generated files.
Owner families emit their own handles; consumers reuse them.
The public `SDL_Surface.map` field occupies a native private pointer slot and is reserved for SDL.

### Records that SDL owns

SDL also hands out the address of records whose fields the header shows, `SDL_Surface` first of all. The functions take and return
them as `<Record>Ptr`, a readonly struct over the address:

```csharp
var surface = SDL_image.IMG_Load("player.png");
int width = surface.w;                      // reads the field where SDL keeps it
SDL_Surface* pointer = surface;             // converts both ways, for code that wants the pointer
```

- It has the size of the pointer, so it stands in the import itself and costs nothing. A property reads the record now and keeps
  no copy. It keeps nothing alive either: reading after `SDL_FreeSurface` is the error that it is in C.
- Who frees a record, and when SDL gives it up, stays SDL's rule. The surface of `SDL_GetWindowSurface` belongs to the window and goes with
  a resize, that of `SDL_LockTextureToSurface` belongs to the texture until the unlock, and the frames of an `IMG_Animation` belong to the
  animation: the caller frees none of them. `Mix_GetChunk` can name a chunk that was freed, and playing a chunk can shorten its `alen`,
  while a span that was taken before keeps the old length.
- Every public field has a property, read-only like the header says. The manifest names the exceptions under `records`: what SDL keeps
  to itself is hidden, and only what SDL lets the caller write has a setter. The colors of a palette change through `SDL_SetPaletteColors`,
  because SDL has to notice.
- A pointer to another record gives its type. A pointer with a count gives a span over SDL's memory. A text gives the UTF-8
  bytes in place, and a `Get` method makes the string: `filename` and `GetFilename()`.
- The record itself keeps its C layout and its pointers. A record that the caller owns, such as `SDL_Rect` or `SDL_Event`, has no such type;
  where SDL returns the address of one, the function returns a copy.
- The conversion is implicit in both directions, unlike that of a handle, because the pointer names the same type. To and from `nint` it
  takes a cast, as with a handle. A pattern such as `surface is null` does not compile; ask `surface.IsNull`.

### Texts and arrays in records of the caller

An event and the other records that a program holds itself read their texts and arrays without `unsafe`. The type in C decides the form, without a list:

| Field in C | Form |
|---|---|
| `char x[N]` | `GetX()` gives a string. `GetXBytes(target)` copies the bytes, because the record can move |
| `const char *x` | `GetX()` gives a string, or `null` for NULL. `GetXBytes()` shows the bytes in place, as long as that memory lives and stays there |
| `char *x` | The same, and `FreeX()`, because the text belongs to the program |
| An array of numbers other than bytes | An indexer that checks its bounds, as in `e.csensor.data[1]` |

Reading never frees: an event is a value, and a read that frees would free twice for two copies. Only the program that takes an
event out of the queue frees its text, once: `SDL_PEEKEVENT`, an event filter and an event watch only lend it. After `e.drop.FreeFile()` the same
variable gives `null`. An `in` parameter or a `readonly` variable frees through a copy and keeps the old address, as every other copy does, and nobody may use that one.
SDL copies the path of every drop for the program and never frees it, so a program that does not look at
drops loses that memory each time, unless it calls `SDL_EventState(SDL_EventType.SDL_DROPFILE, SDL_IGNORE)`, and the same for `SDL_DROPTEXT`.

### The native handle of a window

`SDL_GetWindowWMInfo(window, out var info)` gives what a renderer of another library asks for. `info.subsystem` says which member of `info.info` is
valid, such as `info.info.win.window` for the `HWND` on Windows. As with `SDL_Event`, another member reads the same bytes and means nothing. The call hands over no ownership, so nobody frees the handles.
The form writes the version that SDL asks for; who forgets it in the pointer form gets no handle on Linux and only a part of them on Windows.

[ADR-0008](../adr/0008-no-safehandle-in-v1.md) excludes SafeHandle types from the v1 binding.
Ownership and resource lifetime belong to Janset2D; struct handles are the only binding handle form.
Do not infer automatic disposal or a high-level resource wrapper from an opaque pointer.

For modern imports consuming cross-assembly blittable handles, apply DisableRuntimeMarshalling
to each declaring assembly under its modern-TFM guard. The attribute does not flow from a referenced
assembly. Keep wire signatures blittable: UTF-8 pointers rather than managed strings, ABI-exact boolean
storage, pointers or proven unmanaged aggregates. [Generation](binding-generation.md#handles-and-cross-assembly-imports)
owns the support-file mechanism and diagnostic context.

## Foreign types

Foreign Vulkan, Direct3D/GDK/Win32, X11/Wayland/KMSDRM, Cocoa/UIKit/Metal and Khronos types have
external owners. Do not define competing Janset handle types or activate foreign categories through
automatic discovery. SDL owns `SDL_GLContext` and `SDL_MetalView`. The layer returned by
`SDL_Metal_GetLayer` is a foreign object. C FILE/varargs deferrals are independent of ownership.

Represent foreign types with the storage their native declarations require at the use site.
Preserve pointer indirection. Foreign pointers and dispatchable handles are pointer-sized.
Non-dispatchable Vulkan handles use their verified 64-bit storage on every shipped target.
A by-value use requires its own calling-convention proof. Keep NativeTypeName provenance, explicit
per-header mappings, duplicate parser-tag exclusions and a closed allow-list drawn from the pinned
headers.

SDL_GUID may substitute System.Guid only with 16-byte layout/byte-sequence proof. Test raw bytes
and string conversion separately; equal size alone does not prove semantic formatting equivalence.

## Structs, unions and callbacks

Use sequential layout for honest POD structs and every otherwise layout-free struct, across all
families. The SDL headers pack to four bytes on 32-bit Windows, where the CLR aligns a 64-bit field
to eight. A 64-bit member is therefore a property over private storage with pointer alignment; it has
no address and cannot be passed by `ref`. Verified unions use explicit layout, field offsets and size.
Translate anonymous nesting from AST shape, not a name allow-list. Fixed arrays of `char` and of bytes use fixed buffers; other fixed arrays
use deterministic wrapper structs with an indexer, not InlineArray, across the compatibility matrix.
Prove platform-conditioned size and offsets. Never undersize storage to make compilation pass.
A full RWops or SDL_SysWMmsg layout requires platform proof before replacing quarantine. SDL_SysWMinfo has it: in every build of SDL its union has
64 bytes and each member starts at the first one, and the [layout comparison](../engineering/binding-testing.md#upstream-traceability-and-actual-layout) measures all members with a C compiler.

Callback parameters, pointer-to-callback slots and returns use typed `delegate* unmanaged[Cdecl]<…>`
signatures on every TFM. Callback fields use the same pointer-sized callback struct on every TFM.
Its name comes from the C typedef. It takes the form `<Struct>_<field>` for an inline callback type, and where the
C name belongs to a delegate, as `SDL_AudioSpec_callback` does.
It stores the pointer as `void*` to preserve sequential layout on .NET Framework and converts
implicitly to and from the typed function pointer;
[ADR-0011](../adr/0011-callback-fields-as-pointer-structs.md) has the evidence. Assign a method address with the constructor,
as in `spec.callback = new SDL_AudioSpec_callback(&MyCallback)`, because C# requires a function-pointer
target type for `&MyCallback`. Call through the field with `spec.callback.Value(userdata, stream, len)`.

Callback identity does not prove rooting or registration lifetime. The next section says who keeps what alive.

### Callbacks that take a delegate

A function that takes a callback has a second form with a delegate, for a method or a lambda. The binding keeps the delegate alive
as long as SDL may call it, never shorter:

```csharp
SDL_AddEventWatch(OnEvent);                               // bool OnEvent(ref SDL_Event e)
SDL_DelEventWatch(OnEvent);
Mix_ChannelFinished(channel => free.Enqueue(channel));    // null switches it off
int id = SDL_AddTimer(500, interval => interval);         // zero ends it, or SDL_RemoveTimer(id)
uint dev = SDL_OpenAudioDevice(null, 0, spec, out _, 0, stream => Fill(MemoryMarshal.Cast<byte, float>(stream)));
```

| `callback_forms` | SDL may call until | Which callback ends |
|---|---|---|
| `slot` | Another callback or `null` takes its place | There is only one |
| `call` | The function returns | |
| `until SDL_Del...` | That function gets an equal delegate, and for a hint the same name | The newest of two equal registrations. `once until` counts two as one, because SDL does |
| `until zero or SDL_Remove...` | The callback returns zero, or that function gets the number of the timer | The one with this number |
| `until SDL_Close...` | That function closes the device. The callback stands in a record in C, and here behind the others | The one of this device |
| `slot of window until SDL_Destroy...` | Another callback or `null` takes its place for the same window, or the window is destroyed | One for each window |
| `until the call of d` | SDL calls the second callback of the function, once and at the end | The one that SDL ended |

- SDL gets one static method for each function, and a table or a field leads from there to the delegate. SDL does not wait for a timer that it
  removes, so a late call finds nothing: an event passes, a timer ends, and an assertion is asked again. A callback that has begun still runs to its end.
- SDL gives the number of a closed device to the next one at once. So a function that closes or destroys asks for the entry before the call and
  lets it go behind it, and a new entry takes the place of an older one with the same number.
- A registration that SDL refuses leaves nothing behind. The format of an audio buffer stands in the record, so the buffer is a span of bytes.
- The callback runs on the thread that SDL uses: the audio thread for the mixer, the thread of the timers, the thread that raises an event. An
  effect has two callbacks, and the last one runs on the thread that ends the effect. The binding holds no lock while SDL runs, so an event
  watch, a hint, a timer and a slot may end inside their own callback. An effect may not, because SDL_mixer goes on from the entry that it
  has just freed, and an audio device may not, because the close waits for the thread of the callback. Set and clear one slot from one thread.
- A delegate brings its own state, so the form has no user data. A record comes by `ref`, a buffer as a span and a text as a copy. Apart from
  that copy a call allocates nothing; a registration allocates its entry.
- `SDL_Quit` forgets event watches, timers and hints without telling anyone, and so do the end of a subsystem and `SDL_ClearHints`. Their delegates
  stay until the program removes them. A removal takes the newest of two equal ones, because after a restart SDL only knows that one. An event
  filter goes with `SDL_Quit` as well, and its delegate stays until the next one or `null`. The log output, the
  assertion handler, the message hook and the callbacks of the mixer stay in force.
- The end of the audio or the video subsystem closes devices and destroys windows without telling anyone as well, and a function pointer that takes a
  slot says nothing about the delegate before it. SDL does not call these delegates any more. They stay until the number or the slot is used again.
- **An exception that leaves the callback ends the process**, with its text and the name of the function. On Windows it would unwind through SDL
  to the code that called SDL, and the lock of SDL would stay held: another thread then waits for ever. A callback given as a function pointer
  has no such guard and must catch everything itself. SDL has no place that could take the exception later, so the binding does not hide it.
- The function-pointer form stays as it is and pays nothing for the other one. Modern .NET reaches the delegate through a static method with
  `[UnmanagedCallersOnly]`, .NET Framework and netstandard2.0 through one rooted delegate for each function.

`raw_callbacks` names the callbacks without this form, with the reason.

### Audio conversion records

`SDL_AudioCVT` is a borrowed `readonly ref struct` over native memory. Its properties and
indexer read and write in place, even at unaligned addresses. Copying the view aliases the
record. `SDL_AudioCVTStorage` provides aligned capacity for one record. Never use that
capacity as the extent of a borrowed record. For a native array, advance a byte pointer by
`SDL_AudioCVT.NativeSize` and respect `NativeAlignment`. `SDL_AudioCVTNative` is a pointer
target only: never allocate, dereference or index the marker.

This is a source and binary break. Recompile callers. Replace the
old local and `&cvt` calls as follows (inside an unsafe context):

```csharp
SDL_AudioCVTStorage storage = default;
var cvt = SDL_AudioCVT.FromStorage(&storage);
int status = SDL.SDL_BuildAudioCVT(cvt.Pointer, SDL.AUDIO_S16LSB, 1, 24000,
    SDL.AUDIO_S16MSB, 1, 24000);
if (status == 1)
{
    byte* samples = stackalloc byte[4] { 1, 2, 3, 4 };
    cvt.buf = samples;
    cvt.len = 4;
    status = SDL.SDL_ConvertAudio(cvt.Pointer);
}
```

This byte swap uses a multiplier of one. In general, provide at least `checked(len * cvt.len_mult)`
bytes after a successful build. Keep the record stationary for the whole borrow, and the buffer
stationary for every use through `buf`. Pin movable managed storage and buffers accordingly.
The view does not pin either. Construct `new SDL_AudioCVT(address)` from an `SDL_AudioCVTNative*`
filter argument only within its lifetime. Root managed delegates until all callbacks have returned.

Use `cvt[i]` in place of `cvt.filters[i]`. Slots 0–9 preserve all bits; SDL may store rates in
the final two slots after the terminator. Call only known filters. The indexer rejects out-of-range
slots. Properties and slots cannot be passed by `ref` or addressed. Explicit null borrows throw
`ArgumentNullException`; accessing the record through a default view throws `InvalidOperationException`.
The typed imports keep SDL's preconditions: Build accepts a null pointer and reports an SDL error;
Convert requires a valid record. Failed builds expose SDL's writes, including partial initialization.
See [ADR-0012](../adr/0012-borrow-audio-conversion-records.md) for the aliasing trade-off.

## Enums, constants and macros

Use explicit enum underlying types, normally int for C enums unless header evidence proves otherwise.
Preserve aliases and composed values. SDL_bool is the struct exception above.
For an enum declared in C, apply `[Flags]` when the name ends with case-sensitive `Flags` or appears in the family's explicit
allow-list. Powers-of-two values alone are insufficient evidence of flags. Preserve KMOD_CTRL-style aliases.

A group of SDL2 constants may take a type name that SDL3 gives the same concept. A maintainer approves each group.
Only the name comes from SDL3. Keep SDL2's members, values and meanings, including aliases and combinations.
The enum base must match the width **and** sign of every field, parameter and result that uses it.
The group explicitly says whether values combine. In particular, `TTF_HintingFlags` is a choice and has no `[Flags]`.

The family class keeps each original constant as a typed alias for the enum member. The signature changes in place,
including overloads with `out`. There is no numeric overload or implicit conversion. See the
[migration examples](../adr/0015-sdl3-names-for-sdl2-constants.md#moving-from-preview1).

C keeps an enumerator in a plain integer in many places. A closed roster gives such import
parameters, returns, struct fields and pointers to one value the enum of the header. Each substitution preserves the native width and bit pattern,
including when the enum and the original integer differ in signedness. Keep C names, native entry
points and field layout. The [generation profile](binding-generation.md#configuration-owns-scope-code-owns-mechanism)
owns the selected slots.

This changes the managed signatures on the generated surface. Recompile existing managed callers and
pass named enum values or convert explicitly at numeric boundaries. Use `default` for a zero-valued
query when the enum has no named zero member. Native exports and their ABI stay compatible.

A field that is smaller than the enum stays private with its number, and a property with the name of C stands in front of it, as for a 64-bit member: it
has no address and cannot be passed by `ref`. The enum keeps the size that it has in C, because the functions take it whole and because `INVALID` is -1. Such a value comes back from a
byte as 255, as in C. A fixed array of enums is a struct with an indexer.

A program may use numbers that have no enumerator, for events and for log categories. An enumerator plus a number is a constant of the enum, as in
`SDL_EventType.SDL_USEREVENT + 1`. The `(Uint32)-1` of `SDL_RegisterEvents` is below every event type: `first < SDL_EventType.SDL_USEREVENT`.
The delegate of a callback takes the enum too, and its function pointer keeps the integer of C.
A constant that C declares as unsigned and stores in a smaller field, such as `SDL_HAPTIC_SINE`, is an `int` here, because C# converts only such a constant by itself.
Its complement needs a cast: `flags &= ~(uint)SDL_HAPTIC_SINE`. A capability that no smaller field takes, such as `SDL_HAPTIC_PAUSE`, stays unsigned.

Object-like public macros enter a source-first pipeline. Required constants seed intentionally
unreachable declarations, not ordinary header coverage. Emit literal numeric/string/character
values and only integer expressions the evaluator can prove from safe syntax.
String-like keys such as SDL_HINT_* are ReadOnlySpan<byte> UTF-8 literal properties, not duplicated
string/span catalogs. Their bytes are the same on every framework, and the C terminator is not among them. Runtime-sized or dependent macros never become fake constants.

A function-like macro is a method, not a native import or a constant, and its name is that of C. A macro has no types, so
[our C header](../../build/binding-generation/macros/SDL_macros.h) wraps each one in an inline function that gives them, and the parser
translates it: the body stays SDL's, and a changed macro arrives with the next generation. A parameter or a result takes the enum that
the functions around it take, and a macro that answers yes or no returns `SDL_bool`. A pointer in it gets its friendly form like that of a function.

Written by hand, in one file per family beside the generated code, is only what the parser cannot translate: a macro with a text inside, a
variable argument or two expressions, a value of the byte order, and the names of a satellite for functions of Core; in Core also `PtrToStringUTF8`, which is no macro. A macro that is in
none of the two stands in `left_out_macros` with the reason, otherwise the [generation stops](binding-generation.md#nothing-of-sdl-goes-unnoticed).

Preserve per-family version tokens, double aliases and gfx's loose version constants; avoid duplicate COMPILEDVERSION or M_PI emission.
SDL2 VERSIONNUM uses `X * 1000 + Y * 100 + Z`, not an SDL3 formula.

Skip compiler/build toggles, include guards, assertions, printf annotations, revisions, cast helpers
and platform-control macros with reasons. Endian aliases such as SDL_BYTEORDER, AUDIO_*SYS and
MIX_DEFAULT_FORMAT are properties that ask for the byte order at run time, not frozen public constants. Explicit LSB/MSB
constants remain constants. SDL_LIL_ENDIAN and SDL_BIG_ENDIAN identify byte orders and remain
constants, as does the endian mask bit. PIXELFORMAT_*32 enum members use the supported little-endian value;
TTF Unicode BOM constants are codepoints, not runtime byte-order aliases.

## Cross-family invariants and platform views

- Empty family work sets are valid no-ops and inject no machinery. Prove satellite-only shapes
  before activation, including TTF C-long inputs and IMG_Animation double-pointer fields.
- Config owns which symbols/families; code owns how each translation works.
- Satellites consume Core types with explicit cross-namespace resolution; never re-own them.
- Resolve cross-family aliases and error redirects through Core's public surface. Core public
  binding support precedes satellite activation. InternalsVisibleTo is for test assemblies only.
- Preserve mixed native names and apply universal layout rules without a Core special case.
- Platform views attribute functions but never create public view-specific classes. Emit neutral
  functions once; subtract duplicates from later views. Fail on incompatible signatures across views.
- DirectFB, Vivante, MIR and OS/2 stay excluded unless explicitly reopened.

[Output review](../engineering/binding-output-review.md) owns multi-oracle interpretation;
[binding testing](../engineering/binding-testing.md) owns fixture and runtime proof.
