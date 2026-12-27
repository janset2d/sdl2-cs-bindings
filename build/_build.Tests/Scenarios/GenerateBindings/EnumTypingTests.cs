using System.Collections.Immutable;
using System.Text;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings;
using Build.Tests.Fixtures;
using Cake.Core.IO;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class EnumTypingTests
{
    private const string Flags = "SDL_TestEnum.flags";
    private const string RendererEnum = "SDL_RendererFlags";
    private const string PixelEnum = "SDL_PixelFormatEnum";
    private const string CompatFixture = "BindingGeneration/Generation/enum-typing-compat.cs.txt";
    private const string PixelFixture = "BindingGeneration/Generation/enum-typing-pixels.cs.txt";

    [Test]
    [Arguments("Compat"), Arguments("Modern")]
    public async Task EnumTyping_Should_Spell_Base_Types_Without_Changing_Members(string codegen)
    {
        var path = $"Janset.SDL2.Image/Generated/{codegen}/SDL_image.g.cs";
        var world = PostProcessFixture.World().WithTextFile(path, EnumBasisInput);
        var config = await PostProcessFixture.ConfigAsync(world);
        var profile = ManifestFixture.RealSatelliteLibrary.BindingGeneration with { FamilyId = "sdl2-image" };
        var directory = world.RepoRoot.CombineWithFilePath(path).GetDirectory();

        foreach (var pass in BindingPostProcess.Invocations([profile]).Where(pass => pass.Codegen == codegen && pass.Mode is "enum-typing" or "explicit-enum-bases"))
        {
            await BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, directory, pass.Mode);
        }

        await Assert.That(world.ReadAllText(path)).IsEqualTo(EnumBasisExpected);

        await BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, directory, "explicit-enum-bases");
        await Assert.That(world.ReadAllText(path)).IsEqualTo(EnumBasisExpected);
    }

    [Test]
    [Arguments("Compat", "compat")]
    [Arguments("Modern", "modern")]
    public async Task ApplyAsync_Should_Change_Only_Rostered_Types(string codegen, string fixture)
    {
        var input = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}.cs.txt");
        var expected = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}-expected.cs.txt");
        var enumText = FixtureLoader.Load(PixelFixture);
        var root = $"Janset.SDL2.Core/Generated/{codegen}";
        var world = TypedWorld(root, input, enumText);
        await ApplyTypedAsync(world, root);

        await Assert.That(world.ReadAllText($"{root}/SDL_render.g.cs")).IsEqualTo(expected.ReplaceLineEndings("\n"));
        await Assert.That(world.ReadAllText($"{root}/SDL_pixels.g.cs")).IsEqualTo(enumText);
    }

    [Test]
    [Arguments("Compat", "compat")]
    [Arguments("Modern", "modern")]
    public async Task ApplyAsync_Should_Refuse_Its_Own_Output_Without_Writing(string codegen, string fixture)
    {
        var input = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}-expected.cs.txt");
        var enumText = FixtureLoader.Load(PixelFixture);
        var root = $"Janset.SDL2.Core/Generated/{codegen}";
        var world = TypedWorld(root, input, enumText);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyTypedAsync(world, root));

        await Assert.That(error?.Message).IsEqualTo("""
            enum-typing: sdl2-core: 'SDL_TestEnum.return' already has the type 'SDL_PixelFormatEnum'.
            enum-typing: sdl2-core: 'SDL_TestEnum.flags' already has the type 'SDL_RendererFlags'.
            enum-typing: sdl2-core: 'SDL_*Info.flags' already has the type 'SDL_RendererFlags'.
            """);
        await AssertBytesAsync(world, $"{root}/SDL_render.g.cs", input);
        await AssertBytesAsync(world, $"{root}/SDL_pixels.g.cs", enumText);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_An_Entry_That_Is_Empty_Or_Fits_Nothing_Or_Fits_Twice()
    {
        var profile = Profile(
            ("SDL_EmptyEnum", []),
            ("SDL_MissingEnum", ["SDL_TestEnum.keep"]),
            (RendererEnum, ["SDL_TestEnum.flags", "SDL_Test*.flags", "SDL_TestEnum.missing", "SDL_Gone*.flags", "sdl_testenum.keep"]));

        await AssertRefusedAsync(profile, FixtureLoader.Load(CompatFixture), """
            enum-typing: sdl2-core: 'SDL_EmptyEnum' names no parameter, result or field.
            enum-typing: sdl2-core: expected one generated enum 'SDL_MissingEnum'.
            enum-typing: sdl2-core: SDL_TestEnum.flags: the roster names it twice.
            enum-typing: sdl2-core: 'SDL_TestEnum.missing' fits no parameter, result or field.
            enum-typing: sdl2-core: 'SDL_Gone*.flags' fits no parameter, result or field.
            enum-typing: sdl2-core: 'sdl_testenum.keep' fits no parameter, result or field.
            """);
    }

    [Test]
    public async Task ApplyAsync_Should_Put_The_Enum_In_Front_Of_A_Smaller_Number_And_An_Array()
    {
        var root = "Janset.SDL2.Core/Generated/Modern";
        var world = TypedWorld(root, SmallNumbersInput, string.Empty);
        await ApplyAsync(world, root, Profile((RendererEnum, ["SDL_*Event.kind", "SDL_Log*.kind", "SDL_FlagsEvent.many"])));

        await Assert.That(world.ReadAllText($"{root}/SDL_render.g.cs")).IsEqualTo(SmallNumbersExpected);
    }

    [Test]
    [Arguments("Compat")]
    [Arguments("Modern")]
    public async Task ApplyAsync_Should_Refuse_Platform_Dependent_Native_Widths_Without_Writing(string codegen)
    {
        var input = FixtureLoader.Load("BindingGeneration/Generation/enum-typing-native-width.cs.txt");

        if (codegen == "Modern")
        {
            input = input
                .Replace("DllImport", "LibraryImport", StringComparison.Ordinal)
                .Replace("static extern", "static partial", StringComparison.Ordinal);
        }

        var profile = Profile((RendererEnum, ["SDL_TestEnum.index", "SDL_TestEnum.flags", "SDL_TestEnum.return", "SDL_RendererInfo.flags"]));

        await AssertRefusedAsync(profile, input,
            """
            enum-typing: sdl2-core: SDL_TestEnum.flags: native type 'unsigned long' has a platform-dependent width.
            enum-typing: sdl2-core: SDL_TestEnum.return: native type 'long' has a platform-dependent width.
            enum-typing: sdl2-core: SDL_RendererInfo.flags: native type 'unsigned long' has a platform-dependent width.
            """, codegen);
    }

    [Test]
    [MatrixDataSource]
    public async Task ApplyAsync_Should_Refuse_C_Long_And_Distinguish_Long_Long(
        [Matrix("Compat", "Modern")] string codegen,
        [Matrix("long", "long int", "signed long", "signed long int", "unsigned long", "unsigned long int",
            "long unsigned int", "const unsigned long", "volatile long", "const volatile long int", "long long")] string annotation)
    {
        var fixture = codegen == "Compat" ? "compat" : "modern";
        var managedType = annotation switch
        {
            "long long" => "long",
            _ when annotation.Contains("unsigned", StringComparison.Ordinal) => "uint",
            _ => "int",
        };
        var input = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}.cs.txt")
            .Replace("[NativeTypeName(\"Uint32\")] uint flags,", $"[NativeTypeName(\"{annotation}\")] {managedType} flags,", StringComparison.Ordinal);
        var message = annotation == "long long"
            ? "'long' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width."
            : $"native type '{annotation}' has a platform-dependent width.";

        await AssertRefusedAsync(Profile((RendererEnum, [Flags])), input, $"enum-typing: sdl2-core: {Flags}: {message}", codegen);
    }

    [Test]
    [Arguments("Compat", "compat", "const int", "int", "")]
    [Arguments("Modern", "modern", "const int", "int", "")]
    [Arguments("Compat", "compat", "Uint32 *", "uint*", "*")]
    [Arguments("Modern", "modern", "Uint32 *", "uint*", "*")]
    public async Task ApplyAsync_Should_Type_Const_Int_And_The_Value_Behind_A_Pointer(string codegen, string fixture, string native, string managed, string stars)
    {
        var input = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}.cs.txt")
            .Replace("[NativeTypeName(\"Uint32\")] uint flags,", $"[NativeTypeName(\"{native}\")] {managed} flags,", StringComparison.Ordinal);
        var expected = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}-expected.cs.txt")
            .Replace("[NativeTypeName(\"Uint32\")] SDL_RendererFlags flags,", $"[NativeTypeName(\"{native}\")] SDL_RendererFlags{stars} flags,", StringComparison.Ordinal);
        var root = $"Janset.SDL2.Core/Generated/{codegen}";
        var world = TypedWorld(root, input, FixtureLoader.Load(PixelFixture));
        await ApplyTypedAsync(world, root);
        var actual = world.ReadAllText($"{root}/SDL_render.g.cs");

        await Assert.That(actual).Contains($"[NativeTypeName(\"{native}\")] SDL_RendererFlags{stars} flags,");
        await Assert.That(actual).IsEqualTo(expected.ReplaceLineEndings("\n"));
    }

    [Test]
    [Arguments("byte", "byte")]
    [Arguments("uint**", "uint**")]
    [Arguments("[NativeTypeName(\"Uint32[4]\")] uint*", "uint*")]
    [Arguments("[NativeTypeName(\"unsigned long *\")] uint*", "uint*")]
    public async Task ApplyAsync_Should_Refuse_A_Parameter_Of_Another_Width(string parameter, string type)
    {
        var input = FixtureLoader.Load(CompatFixture)
            .Replace("[NativeTypeName(\"Uint32\")] uint flags, uint keep", $"{parameter} flags, uint keep", StringComparison.Ordinal);

        await AssertRefusedAsync(Profile((RendererEnum, [Flags])), input,
            $"enum-typing: sdl2-core: {Flags}: '{type}' and enum '{RendererEnum}' with underlying type 'int' do not have the same ABI width.");
    }

    private static FakeCakeWorld TypedWorld(string root, string input, string enumText) =>
        PostProcessFixture.World()
            .WithTextFile($"{root}/SDL_render.g.cs", input)
            .WithTextFile($"{root}/SDL_pixels.g.cs", enumText);

    private static Task ApplyTypedAsync(FakeCakeWorld world, string root) =>
        ApplyAsync(world, root, Profile((PixelEnum, ["SDL_TestEnum.return"]), (RendererEnum, ["SDL_TestEnum.flags", "SDL_*Info.flags"])));

    private static async Task ApplyAsync(FakeCakeWorld world, string root, BindingGenerationConfig profile)
    {
        var config = await PostProcessFixture.ConfigAsync(world);
        await BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, world.RepoRoot.Combine(root), "enum-typing");
    }

    private static async Task AssertBytesAsync(FakeCakeWorld world, string path, string expected)
    {
        var file = world.RepoRoot.CombineWithFilePath(path);
        using var stream = world.FileSystem.GetFile(file).OpenRead();
        using var bytes = new MemoryStream();
        await stream.CopyToAsync(bytes);
        await Assert.That(Convert.ToHexString(bytes.ToArray())).IsEqualTo(Convert.ToHexString(Encoding.UTF8.GetBytes(expected)));
    }

    private static async Task AssertRefusedAsync(BindingGenerationConfig profile, string input, string message, string codegen = "Compat")
    {
        var root = $"Janset.SDL2.Core/Generated/{codegen}";
        var source = $"{root}/SDL_render.g.cs";
        var world = PostProcessFixture.World().WithTextFile(source, input);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world, root, profile));

        await Assert.That(error?.Message).IsEqualTo(message);
        await Assert.That(world.ReadAllText(source)).IsEqualTo(input);
    }

    private static BindingGenerationConfig Profile(params (string Enum, string[] Slots)[] roster) => ManifestFixture.RealCoreLibrary.BindingGeneration with
    {
        FamilyId = "sdl2-core",
        EnumTyping = roster.ToImmutableDictionary(entry => entry.Enum, entry => entry.Slots.ToImmutableList(), StringComparer.Ordinal),
    };

    /// <summary>A variadic function is a public method over a private import, and the second record has the enum in C already.</summary>
    private const string SmallNumbersInput = """
        namespace SDL2
        {
            public enum SDL_RendererFlags { One }

            public unsafe struct SDL_FlagsEvent
            {
                [NativeTypeName("Uint8")]
                public byte @kind;

                [NativeTypeName("Uint32[2]")]
                public fixed uint many[2];
            }

            public struct SDL_TypedEvent
            {
                public SDL_RendererFlags kind;
            }

            public static unsafe partial class SDL
            {
                public static void SDL_Log(int kind, string message) => SDL_Log_FixedPrefix(kind, null);

                private static extern void SDL_Log_FixedPrefix(int kind, byte* fmt);
            }
        }
        """;

    private const string SmallNumbersExpected = """
        namespace SDL2
        {
            public enum SDL_RendererFlags { One }

            public unsafe struct SDL_FlagsEvent
            {
                private byte _kind;

                [NativeTypeName("Uint8")]
                public SDL_RendererFlags @kind
                {
                    readonly get => (SDL_RendererFlags)_kind;
                    set => _kind = unchecked((byte)value);
                }

                [NativeTypeName("Uint32[2]")]
                public _many_e__FixedBuffer many;

                [StructLayout(LayoutKind.Sequential)]
                public partial struct _many_e__FixedBuffer
                {
                    public SDL_RendererFlags e0;
                    public SDL_RendererFlags e1;

                    public unsafe SDL_RendererFlags this[int index]
                    {
                        readonly get
                        {
                            fixed (SDL_RendererFlags* first = &e0)
                            {
                                return first[(uint)index < 2 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                            }
                        }

                        set
                        {
                            fixed (SDL_RendererFlags* first = &e0)
                            {
                                first[(uint)index < 2 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                            }
                        }
                    }
                }
            }

            public struct SDL_TypedEvent
            {
                public SDL_RendererFlags kind;
            }

            public static unsafe partial class SDL
            {
                public static void SDL_Log(SDL_RendererFlags kind, string message) => SDL_Log_FixedPrefix(kind, null);

                private static extern void SDL_Log_FixedPrefix(SDL_RendererFlags kind, byte* fmt);
            }
        }
        """;

    private const string EnumBasisInput = """
        namespace SDL2.Image;
        public enum IMG_InitFlags /* flag bits */ { One = 1 << 0, Two = 1 << 1, Both = One | Two }
        public enum Wide : uint { High = 0x80000000u }
        """;

    private const string EnumBasisExpected = """
        namespace SDL2.Image;
        public enum IMG_InitFlags : int /* flag bits */ { One = 1 << 0, Two = 1 << 1, Both = One | Two }
        public enum Wide : uint { High = 0x80000000u }
        """;
}
