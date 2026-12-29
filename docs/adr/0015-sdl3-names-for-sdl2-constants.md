# Use SDL3 type names for six groups of SDL2 constants

Date: 2026-12-29

SDL2 passes several unrelated groups of constants through the same integer types. A program can pass a mouse mask
to `SDL_Init` and get no warning. We use the names that SDL3 gives these groups so the compiler can catch such mistakes
while the SDL2 bindings are still in preview and fewer programs depend on the numeric signatures.

## Scope

The [ABI policy](../architecture/binding-abi-policy.md#enums-constants-and-macros) permits borrowing the type name alone.
We checked Core names at SDL 3.4.22 and font names at SDL_ttf 3.2.2. The members come from SDL2, even where SDL3
removed one or changed its value.

| Managed type | Storage | Affected SDL2 callers |
|---|---|---|
| `SDL_InitFlags` | `uint` | `SDL_Init`, `SDL_InitSubSystem`, `SDL_QuitSubSystem` and both sides of `SDL_WasInit` |
| `SDL_MouseButtonFlags` | `uint` | Three mouse state queries in both forms, `SDL_MouseMotionEvent.state`, `SDL_BUTTON` and the five masks |
| `SDL_HapticDirectionType` | `byte` | `SDL_HapticDirection.type` |
| `TTF_FontStyleFlags` | `int` | `TTF_GetFontStyle` and `TTF_SetFontStyle` |
| `TTF_HintingFlags` | `int` | `TTF_GetFontHinting` and `TTF_SetFontHinting` |
| `TTF_HorizontalAlignment` | `int` | `TTF_GetFontWrappedAlign` and `TTF_SetFontWrappedAlign` |

Mouse button numbers still select a button. Haptic effects also serve as capability bits in `SDL_HapticQuery`,
and SDL3 gives that result no type name. The surface flags changed membership and no SDL2 function takes them.
Hat positions have no SDL3 type name. These groups and SDL2 identifiers keep their numbers.

## Moving from preview.1

Rebuild applications and libraries that use the affected Core or Ttf members. Replacing the assemblies alone can
leave compiled calls and field references pointing to signatures that no longer exist. Native entry points,
storage and calling conventions stay the same.

With the static imports of `SDL` and `SDL_ttf`, these calls still compile, including with C# 7.3.

```csharp
SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO);
var buttons = SDL_GetMouseState(out var x, out var y);
if ((buttons & SDL_BUTTON_LMASK) != 0) { /* left button down */ }
```

Use the enum for stored values and delegate signatures. Cast where a number crosses a boundary such as a saved
setting or the unnamed error result of a font query.

| Preview.1 | Preview.2 |
|---|---|
| `uint flags = SDL_INIT_VIDEO;` | `SDL_InitFlags flags = SDL_INIT_VIDEO;` or `uint flags = (uint)SDL_INIT_VIDEO;` |
| `SDL_Init(0x20u)` | `SDL_Init(SDL_INIT_VIDEO)` or `SDL_Init((SDL_InitFlags)0x20u)` |
| `(buttons & 1) != 0` | `(buttons & SDL_BUTTON_LMASK) != 0` |
| `TTF_GetFontStyle(font) == -1` | `(int)TTF_GetFontStyle(font) == -1` |
| `Func<uint, int> init = SDL_Init;` | `Func<SDL_InitFlags, int> init = SDL_Init;` |

Change function pointer signatures and pointers to affected fields to use the enum in place of the old integer type.
Formatting a named value now prints its enum name, so cast to the underlying integer to keep numeric text output.

A second overload taking a number would make `SDL_Init(0)` ambiguous, and C# cannot overload on the result alone.
Zero still works with the enum. Use `value => SDL_Init((SDL_InitFlags)value)` if an external delegate requires a number.

## When to reconsider

Revisit a name when SDL3 changes it or gives the same name a different meaning. When the repository pins SDL3,
compare both typedefs and enums on updates. Any difference in names or values needs a decision before changing
the mapping. SDL2 values always follow the SDL2 headers.
