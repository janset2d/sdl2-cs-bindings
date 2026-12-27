using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.GenerateBindings;

public sealed class UpstreamInventoryTests
{
    private const string Headers = """
        extern DECLSPEC int SDLCALL SDL_Init(Uint32 flags);
        extern DECLSPEC const char *SDLCALL
        SDL_GetNew(void);
        extern SDL_DEPRECATED DECLSPEC int SDL_Old(int script);
        extern SDL_DECLSPEC SDL_MALLOC SDL_ALLOC_SIZE2(1, 2) void * SDLCALL SDL_Annotated(size_t count, size_t size);
        SDL2_GFXPRIMITIVES_SCOPE int pixelColor(SDL_Renderer * renderer, Sint16 x);
        #define SDL2_GFXPRIMITIVES_SCOPE extern
        VK_DEFINE_HANDLE(VkInstance)
        SDL_FORCE_INLINE int SDL_Inline(void) { return SDL_Init(0); }
        """;

    [Test]
    public async Task CheckHeaders_Should_Name_A_New_Header_And_An_Entry_That_Is_Gone()
    {
        var core = Family("SDL.h", ["SDL_video.h"], ["SDL_test.h", "SDL_old.h"]);
        var image = Family(requiredHeader: null, ["SDL_image.h"], []);

        var undecided = UpstreamInventory.CheckHeaders(["SDL.h", "SDL_video.h", "SDL_test.h", "SDL_image.h", "SDL_new.h"], [core, image]);

        await Assert.That(undecided).IsEquivalentTo(
            [
                "The header 'SDL_new.h' is new: name it in header_set.headers, or in header_set.left_out with the reason.",
                "header_set.left_out names 'SDL_old.h', and no such header is installed.",
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckFunctions_Should_Name_What_Is_Declared_Or_Exported_And_Not_Imported()
    {
        var undecided = UpstreamInventory.CheckFunctions(Headers, ["SDL_Init", "SDL_Exported"], Names("SDL_Init"), []);

        await Assert.That(undecided).IsEquivalentTo([New("SDL_Annotated"), New("SDL_Exported"), New("SDL_GetNew"), New("SDL_Old"), New("pixelColor")], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckFunctions_Should_Accept_Exclusions_And_Name_Those_Of_Nothing()
    {
        var undecided = UpstreamInventory.CheckFunctions(
            Headers, ["SDL_Init", "SDL_Exported"], Names("SDL_Init", "SDL_Old", "SDL_Annotated", "pixelColor"), ["SDL_GetNew", "SDL_Exported", "VkInstance_T", "SDL_Gone"]);

        await Assert.That(undecided).IsEquivalentTo(
            ["'SDL_Gone' is excluded, and neither a header nor the list of exports names it."], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckTypes_Should_Name_A_Type_That_No_Code_Has_And_An_Entry_That_Is_Gone()
    {
        const string headers = """
            typedef struct SDL_Handle SDL_Handle;
            typedef struct SDL_Record
            {
                int size;
            } SDL_Record;
            typedef enum { SDL_ONE } SDL_NewEnum;
            typedef struct { union { int i; float f; } value; } SDL_NewNested;
            typedef enum
            {
                SDL_TWO
            } SDL_NewerEnum;
            union SDL_NewUnion {
                int a;
            };
            typedef void (SDLCALL * SDL_NewCallback)(void *userdata);
            struct NSWindow;
            typedef struct _NSWindow NSWindow;
            """;

        var undecided = UpstreamInventory.CheckTypes(
            headers, "struct SDL_Handle { } struct SDL_Record { }", excluded: ["SDL_NewUnion"], leftOut: ["NSWindow", "SDL_OldType"]);

        await Assert.That(undecided).IsEquivalentTo(
            [
                NewType("SDL_NewCallback"), NewType("SDL_NewEnum"), NewType("SDL_NewNested"), NewType("SDL_NewerEnum"),
                "left_out_types names 'SDL_OldType', and no header declares it.",
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckMacros_Should_Name_A_Macro_That_No_Method_Has_And_An_Entry_That_Is_Gone()
    {
        const string headers = """
            #define SDL_BUTTON(X)       (1 << ((X)-1))
            #define SDL_BUTTON_LMASK    SDL_BUTTON(SDL_BUTTON_LEFT)
            #  define SDL_LoadBMP(file) \
                SDL_LoadBMP_RW(SDL_RWFromFile(file, "rb"), 1)
            #define SDL_zero(x) SDL_memset(&(x), 0, sizeof((x)))
            #define SDL_NEW(x) (x)
            #define SDL_FOURCC(A) (A)
            """;
        const string code = """
                [NativeTypeName("#define SDL_BUTTON_LMASK SDL_BUTTON(SDL_BUTTON_LEFT)")]
                public const int SDL_BUTTON_LMASK = (1 << ((1) - 1));
                public static uint SDL_FOURCC([NativeTypeName("Uint8")] byte A)
                {
                    return SDL_NEW(A);
                }
                public static unsafe Janset.SDL2.SDL_SurfacePtr SDL_LoadBMP(string file) => default;
            """;

        var undecided = UpstreamInventory.CheckMacros(headers, code, ["SDL_zero", "SDL_OLD"]);

        await Assert.That(undecided).IsEquivalentTo(
            [NewMacro("SDL_BUTTON"), NewMacro("SDL_NEW"), "left_out_macros names 'SDL_OLD', and no header defines it."], CollectionOrdering.Matching);
    }

    /// <summary>The code comes from the pass itself, because a guard that no longer finds its methods would be silent.</summary>
    [Test]
    public async Task CheckOwners_Should_Name_A_Text_That_Is_Freed_Without_The_Word_Of_SDL()
    {
        const string headers = """
            typedef struct SDL_AnyEvent
            {
                char *file ;         /**< The file name, which should be freed with SDL_free() */
                int x; char* text;   /**< The same, on two lines:
                                          SDL_free() */
                char *one, *two;     /**< Two names, freed with SDL_free() */
                char *three;         /**< Goes to SDL_freeable() */
                char *four;
                /* char *gone; */
                const char *name;    /**< Belongs to SDL */
            } SDL_AnyEvent;
            """;
        string[] unproven = ["one", "two", "three", "four"];
        var fields = string.Concat(unproven.Prepend("text").Prepend("file").Select(name => $"        [NativeTypeName(\"char *\")]\n        public byte* {name};\n"));
        var source = $"namespace Janset.SDL2\n{{\n    public unsafe partial struct SDL_AnyEvent\n    {{\n{fields}    }}\n}}\n";
        var code = PostProcessFixture.Rewrite(source, new RecordTextsRewriter(ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration));

        await Assert.That(UpstreamInventory.CheckOwners(headers, code)).IsEquivalentTo(
            unproven.Select(name => $"'SDL_AnyEvent.{name}' gets a method that frees it, and no comment behind the field names SDL_free."), CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckEnums_Should_Name_A_Plain_Integer_Whose_Comment_Names_An_Enum()
    {
        const string headers = """
            typedef enum { SDL_KEY_A } SDL_Key; /* not SDL_Gone */
            typedef enum SDL_Mode { SDL_MODE_ON } SDL_Mode;
            typedef struct SDL_KeyEvent
            {
                Uint8 key;     /**< The key (SDL_Key) */
                Uint8 other;   /**< see SDL_Mode for details */
                Uint32 time;   /**< In milliseconds, like SDL_GetTicks() */
                SDL_Key typed; /**< An SDL_Key */
            } SDL_KeyEvent;
            /**
             * Ask for an SDL_Key.
             *
             * \param mode the mode;
             *             see SDL_Mode for details.
             * \param count how many SDL_GetTicks()
             * \param typed an SDL_Key
             * \param[in,out] state an SDL_Mode
             * \returns the SDL_Key, or 0.
             */
            extern DECLSPEC Uint32 SDLCALL SDL_Ask(int mode, int count,
                                                   SDL_Key typed, int *state);
            /** \param type an SDL_Key */
            extern DECLSPEC void SDLCALL SDL_SendKeyEvent(int type);
            /** \returns the name of an SDL_Key. */
            extern DECLSPEC const char *SDLCALL SDL_GetName(void);
            """;
        var roster = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("SDL_Mode", ["SDL_*Event.other", "SDL_*Event.type"]);

        await Assert.That(UpstreamInventory.CheckEnums(headers, roster)).IsEquivalentTo(
            [
                "'SDL_Ask.mode' is a plain integer, and its comment names 'SDL_Mode': give it that enum in enum_typing.",
                "'SDL_Ask.return' is a plain integer, and its comment names 'SDL_Key': give it that enum in enum_typing.",
                "'SDL_Ask.state' is a plain integer, and its comment names 'SDL_Mode': give it that enum in enum_typing.",
                "'SDL_KeyEvent.key' is a plain integer, and its comment names 'SDL_Key': give it that enum in enum_typing.",
                "enum_typing gives 'SDL_SendKeyEvent.type' the enum 'SDL_Mode', and its comment names 'SDL_Key'.",
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckHandles_Should_Name_A_Handle_That_Got_Fields()
    {
        const string headers = "typedef struct TTF_Font { int size; } TTF_Font; typedef struct _TTF_Text TTF_Text;";

        await Assert.That(UpstreamInventory.CheckHandles(headers, ["TTF_Font", "TTF_Text"]))
            .IsEquivalentTo(["The handle 'TTF_Font' has fields now: decide in opaque_handles whether it stays one."], CollectionOrdering.Matching);
    }

    private static string New(string function) =>
        $"The function '{function}' is new or no longer generated: generate it, or exclude it in a response file with the reason.";

    private static string NewType(string type) =>
        $"The type '{type}' is new or no longer generated: generate it, or name it in left_out_types with the reason.";

    private static string NewMacro(string macro) =>
        $"The macro '{macro}' is new or no longer there: wrap it in the header of macro_header, write it in C#, or name it in left_out_macros with the reason.";

    private static HashSet<string> Names(params string[] names) => names.ToHashSet(StringComparer.Ordinal);

    private static BindingGenerationConfig Family(string? requiredHeader, string[] headers, string[] leftOut) =>
        ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            RequiredSurfaceHeader = requiredHeader,
            HeaderSet = new HeaderSetConfig
            {
                IncludeDir = "include/SDL2",
                Headers = [.. headers.Select((name, index) => new HeaderEntryConfig { Order = index, Name = name })],
                LeftOut = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("A reason.", [.. leftOut]),
            },
        };
}
