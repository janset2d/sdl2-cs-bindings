#include <SDL.h>
#include <SDL_shape.h>
/* The header shows the members of this build's own drivers. These need no header of their system, so every compiler measures them. */
#define SDL_VIDEO_DRIVER_COCOA 1
#define SDL_VIDEO_DRIVER_UIKIT 1
#define SDL_VIDEO_DRIVER_WAYLAND 1
#define SDL_VIDEO_DRIVER_ANDROID 1
#define SDL_VIDEO_DRIVER_KMSDRM 1
#ifdef _WIN32
#define SDL_VIDEO_DRIVER_WINRT 1
#endif
#include <SDL_syswm.h>
#include <SDL_vulkan.h>
#include <SDL_image.h>
#include <SDL_mixer.h>
#include <SDL_ttf.h>
#include <SDL2_framerate.h>
#include <SDL_net.h>
/* The header names a pointer to this record, and only its tag names the record. */
typedef struct _SDLNet_GenericSocket _SDLNet_GenericSocket;

#include <inttypes.h>
#include <limits.h>
#include <stdarg.h>
#include <stddef.h>
#include <stdint.h>

#if defined(_MSC_VER)
#define ALIGN(T) __alignof(T)
#else
#define ALIGN(T) __alignof__(T)
#endif

#if defined(_M_X64) || defined(__x86_64__)
#define ARCH "x86_64"
#elif defined(_M_IX86) || defined(__i386__)
#define ARCH "i686"
#elif defined(_M_ARM64) || defined(__aarch64__)
#define ARCH "aarch64"
#else
#error Unsupported native layout architecture
#endif

#if defined(_WIN32) && defined(_MSC_VER)
#define TARGET ARCH "-pc-windows-msvc"
#elif defined(__APPLE__)
#define TARGET ARCH "-apple-darwin"
#elif defined(__linux__)
#define TARGET ARCH "-unknown-linux-gnu"
#else
#error Unsupported native layout target
#endif

#define FIELD(T, M) (((T *)0)->M)
/* A type operand gives natural alignment even when its containing record is packed. */
#define MEMBER_ALIGN(E, A) (ALIGN(__typeof__(E)) + 0 * sizeof(char[ALIGN(__typeof__(E)) == ALIGN(A) ? 1 : -1]))
#define ARRAY_COUNT(T, M) (sizeof(FIELD(T, M)) / sizeof(FIELD(T, M)[0]))
#define IS_SIGNED(T) ((T)-1 < (T)0)
#define BIT_MASK(T) (UINT64_MAX >> ((sizeof(uint64_t) - sizeof(T)) * CHAR_BIT))

#ifdef __WINRT__
#error The desktop inventory requires the native desktop profile
#endif

static const struct {
    const char *kind;
    const char *family;
    const char *type;
    const char *name;
    const char *detail;
    size_t extent;
    size_t natural_alignment;
    size_t offset;
    size_t root_alignment;
    size_t count;
    size_t element_extent;
    size_t first_element;
    size_t next_element;
    uint64_t bits;
    int is_signed;
} layout[] = {
#define RECORD(F, H, T, K) { "record", #F, #T, #H, #K, sizeof(T), ALIGN(T), 0, 0, 0, 0, 0, sizeof(T) },
#define MEMBER(F, T, M, A) { "member", #F, #T, #M, "", sizeof(FIELD(T, M)), MEMBER_ALIGN(FIELD(T, M), A), offsetof(T, M), ALIGN(T) },
#define ARRAY(F, T, M, N, A) { "array", #F, #T, #M, "", sizeof(FIELD(T, M)), MEMBER_ALIGN(FIELD(T, M)[0], A), offsetof(T, M), ALIGN(T), \
    ARRAY_COUNT(T, M) + 0 * sizeof(char[ARRAY_COUNT(T, M) == (N) ? 1 : -1]), \
    sizeof(FIELD(T, M)[0]), offsetof(T, M[0]), offsetof(T, M[1]) },
#define ENUM(F, H, T) { "enum", #F, #T, #H, "", sizeof(T), ALIGN(T), 0, 0, 0, 0, 0, 0, 0, IS_SIGNED(T) },
#define VALUE(F, T, V) { "enumerator", #F, #T, #V, "", sizeof(T), 0, 0, 0, 0, 0, 0, 0, (uint64_t)(T)(V) & BIT_MASK(T) },
/* SDL2 has no typedef for these groups. A is the storage of the native field or function. */
#define GROUP(F, H, T, A) { "enum", #F, #T, #H, "", sizeof(A), ALIGN(A), 0, 0, 0, 0, 0, 0, 0, IS_SIGNED(A) },
#define CONSTANT(F, T, V) { "constant", #F, #T, #V, "", sizeof(V), 0, 0, 0, 0, 0, 0, 0, (uint64_t)(V) },
#define CONDITIONAL_ENUM(F, H, T, G, V) { "not-declared", #F, #T, #G, #V },
#define CONDITIONAL_VALUE(F, T, V)
#define ABSENT(F, T, M, G) { "not-declared", #F, #T "." #M, #G, "" },
#define EXCLUDED(F, H, T, WHY) { "excluded", #F, #T, #H, WHY },
#define POINTER(F, H, T, P) { "pointer-only", #F, #T, #H, "", sizeof(P), ALIGN(P) },
#define HANDLE(F, H, T) { "handle", #F, #T, #H, "", sizeof(T), ALIGN(T) },
#define MACRO(F, N, ARGS) { "macro", #F, #N, #ARGS, "", 0, 0, 0, 0, 0, 0, 0, 0, (uint64_t)(int64_t)(N ARGS) },
/* C calls every number but zero true. */
#define CONDITION(F, N, ARGS) { "macro", #F, #N, #ARGS, "", 0, 0, 0, 0, 0, 0, 0, 0, (N ARGS) ? 1 : 0 },
#include "binding_layout.inc"
#include "binding_macros.inc"
#undef RECORD
#undef MEMBER
#undef ARRAY
#undef ENUM
#undef VALUE
#undef GROUP
#undef CONSTANT
#undef CONDITIONAL_ENUM
#undef CONDITIONAL_VALUE
#undef ABSENT
#undef EXCLUDED
#undef POINTER
#undef HANDLE
#undef MACRO
#undef CONDITION
};

static int write_text(SDL_RWops *file, const char *format, ...)
{
    char buffer[1024];
    va_list args;
    va_start(args, format);
    const int length = SDL_vsnprintf(buffer, sizeof(buffer), format, args);
    va_end(args);
    return length >= 0 && (size_t)length < sizeof(buffer) && SDL_RWwrite(file, buffer, 1, (size_t)length) == (size_t)length;
}

static size_t effective_alignment(size_t natural, size_t parent, size_t offset)
{
    // The address must satisfy both the root's alignment and the path's displacement.
    const size_t address = parent | offset;
    const size_t guaranteed = address & (~address + 1);
    return natural < guaranteed ? natural : guaranteed;
}

static int64_t signed_bits(uint64_t value, size_t extent)
{
    const uint64_t mask = UINT64_MAX >> ((sizeof(uint64_t) - extent) * CHAR_BIT);
    return value > (mask >> 1) ? -1 - (int64_t)(mask - value) : (int64_t)value;
}

int write_binding_layout(const char *path)
{
    SDL_RWops *file = SDL_RWFromFile(path, "wb");
    if (file == NULL) {
        return 0;
    }

    int ok = write_text(file, "{\"target\":\"%s\",\"rows\":[\n", TARGET);
    for (size_t i = 0; ok && i < SDL_arraysize(layout); ++i) {
        const char *kind = layout[i].kind;
        ok = write_text(file, "%s{\"kind\":\"%s\",\"family\":\"%s\",\"type\":\"%s\"",
            i == 0 ? "" : ",\n", kind, layout[i].family, layout[i].type);
        if (SDL_strcmp(kind, "not-declared") == 0) {
            ok = ok && write_text(file, ",\"guard\":\"%s\",\"view\":\"%s\"", layout[i].name, layout[i].detail);
        } else if (SDL_strcmp(kind, "excluded") == 0) {
            ok = ok && write_text(file, ",\"header\":\"%s\",\"reason\":\"%s\"", layout[i].name, layout[i].detail);
        } else if (SDL_strcmp(kind, "enumerator") == 0 || SDL_strcmp(kind, "constant") == 0) {
            ok = ok && write_text(file, ",\"name\":\"%s\",\"signedBits\":%" PRId64 ",\"unsignedBits\":%" PRIu64,
                layout[i].name, signed_bits(layout[i].bits, layout[i].extent), layout[i].bits);
        } else if (SDL_strcmp(kind, "macro") == 0) {
            ok = ok && write_text(file, ",\"arguments\":\"%s\",\"value\":%" PRId64, layout[i].name, (int64_t)layout[i].bits);
        } else if (layout[i].root_alignment != 0) {
            ok = ok && write_text(file, ",\"path\":\"%s\",\"offset\":%zu,\"extent\":%zu,\"naturalAlignment\":%zu,\"effectiveAlignment\":%zu",
                layout[i].name, layout[i].offset, layout[i].extent, layout[i].natural_alignment,
                effective_alignment(layout[i].natural_alignment, layout[i].root_alignment, layout[i].offset));
            if (layout[i].count != 0) {
                ok = ok && write_text(file, ",\"count\":%zu,\"elementExtent\":%zu,\"stride\":%zu",
                    layout[i].count, layout[i].element_extent, layout[i].next_element - layout[i].first_element);
            }
        } else {
            ok = ok && write_text(file, ",\"header\":\"%s\",\"size\":%zu,\"alignment\":%zu",
                layout[i].name, layout[i].extent, layout[i].natural_alignment);
            if (SDL_strcmp(kind, "enum") == 0) {
                const uint64_t mask = UINT64_MAX >> ((sizeof(uint64_t) - layout[i].extent) * CHAR_BIT);
                const uint64_t max = layout[i].is_signed ? mask >> 1 : mask;
                const int64_t min = layout[i].is_signed ? -1 - (int64_t)max : 0;
                ok = ok && write_text(file, ",\"signed\":%s,\"min\":%" PRId64 ",\"max\":%" PRIu64,
                    layout[i].is_signed ? "true" : "false", min, max);
            }
            if (SDL_strcmp(kind, "record") == 0) {
                ok = ok && write_text(file, ",\"recordKind\":\"%s\",\"stride\":%zu", layout[i].detail, layout[i].next_element);
            }
        }
        ok = ok && write_text(file, "}");
    }

    ok = ok && write_text(file, "\n]}\n");
    return SDL_RWclose(file) == 0 && ok;
}
