using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings;
using Build.Tests.Fixtures;
using Cake.Core.IO;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class EnumTypingTests
{
    private const string RendererHeader = "SDL_render.h";
    private const string Method = "SDL_TestEnum";
    private const string FieldOwner = "SDL_RendererInfo";
    private const string RendererEnum = "SDL_RendererFlags";
    private const string PixelEnum = "SDL_PixelFormatEnum";
    private const string PixelsHeader = "SDL_pixels.h";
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
            enum-typing: sdl2-core SDL_TestEnum.$return: slot already has type 'SDL_PixelFormatEnum'.
            enum-typing: sdl2-core SDL_TestEnum.flags: slot already has type 'SDL_RendererFlags'.
            enum-typing: sdl2-core SDL_RendererInfo.flags: slot already has type 'SDL_RendererFlags'.
            """);
        await AssertBytesAsync(world, $"{root}/SDL_render.g.cs", input);
        await AssertBytesAsync(world, $"{root}/SDL_pixels.g.cs", enumText);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_An_Invalid_Roster_Without_Writing()
    {
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            FamilyId = "sdl2-core",
            EnumTyping =
            [
                Entry(FieldOwner, new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
                Entry("SDL_KeepInteger"),
                Entry("SDL_Missing", new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
                Entry(Method, new() { Slot = "flags", EnumHeader = RendererHeader },
                    new() { Slot = "keep", Enum = "SDL_MissingEnum", EnumHeader = RendererHeader },
                    new() { Slot = "keep", Enum = RendererEnum, EnumHeader = RendererHeader },
                    new() { Slot = "missing", Enum = RendererEnum, EnumHeader = RendererHeader }),
                Entry(Method, new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
            ],
        };

        await AssertRefusedAsync(profile, FixtureLoader.Load(CompatFixture),
            "enum-typing: sdl2-core SDL_KeepInteger: at least one slot is required.\n" +
            "enum-typing: sdl2-core SDL_Missing: expected one generated symbol in 'SDL_render.h'.\n" +
            "enum-typing: sdl2-core SDL_TestEnum.flags: enum is required.\n" +
            "enum-typing: sdl2-core SDL_TestEnum.keep: expected one generated enum 'SDL_MissingEnum' in 'SDL_render.h'.\n" +
            "enum-typing: sdl2-core SDL_TestEnum.keep: slot is listed twice.\n" +
            "enum-typing: sdl2-core SDL_TestEnum.missing: generated slot was not found.\n" +
            "enum-typing: sdl2-core SDL_TestEnum: symbol is listed twice.");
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

        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            FamilyId = "sdl2-core",
            EnumTyping =
            [
                Entry(Method,
                    new() { Slot = "index", Enum = RendererEnum, EnumHeader = RendererHeader },
                    new() { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader },
                    new() { Slot = "$return", Enum = RendererEnum, EnumHeader = RendererHeader }),
                Entry(FieldOwner, new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
            ],
        };

        await AssertRefusedAsync(profile, input,
            """
            enum-typing: sdl2-core SDL_TestEnum.flags: native type 'unsigned long' has a platform-dependent width.
            enum-typing: sdl2-core SDL_TestEnum.$return: native type 'long' has a platform-dependent width.
            enum-typing: sdl2-core SDL_RendererInfo.flags: native type 'unsigned long' has a platform-dependent width.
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
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            FamilyId = "sdl2-core",
            EnumTyping = [Entry(Method, new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader })],
        };
        var message = annotation == "long long"
            ? "'long' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width."
            : $"native type '{annotation}' has a platform-dependent width.";

        await AssertRefusedAsync(profile, input, $"enum-typing: sdl2-core SDL_TestEnum.flags: {message}", codegen);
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
    [Arguments(
        "byte", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'byte' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "uint**", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'uint**' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "[NativeTypeName(\"Uint32[4]\")] uint*", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'uint*' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "[NativeTypeName(\"unsigned long *\")] uint*", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'uint*' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "uint", "SDL_RendererFlags", "SDL_pixels.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: expected one generated enum 'SDL_RendererFlags' in 'SDL_pixels.h'.")]
    public async Task ApplyAsync_Should_Refuse_An_Unsupported_Slot_Or_Wrong_Header(string oldType, string enumName, string header, string message)
    {
        var input = FixtureLoader.Load(CompatFixture)
            .Replace("[NativeTypeName(\"Uint32\")] uint flags, uint keep", $"{oldType} flags, uint keep", StringComparison.Ordinal);
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            FamilyId = "sdl2-core",
            EnumTyping = [Entry(Method, new EnumTypingSlot { Slot = "flags", Enum = enumName, EnumHeader = header })],
        };

        await AssertRefusedAsync(profile, input, message);
    }

    [Test]
    [Arguments("null", "enum-typing: sdl2-core: roster is required.")]
    [Arguments("[null]", "enum-typing: sdl2-core: roster entry is required.")]
    [Arguments(
        """[{"symbol":"SDL_TestEnum","source_header":"SDL_render.h","slots":null}]""",
        "enum-typing: sdl2-core SDL_TestEnum: at least one slot is required.")]
    [Arguments(
        """[{"symbol":"SDL_TestEnum","source_header":"SDL_render.h","slots":[null]}]""",
        "enum-typing: sdl2-core SDL_TestEnum: slot entry is required.")]
    public async Task ApplyAsync_Should_Refuse_Explicit_Json_Nulls(string roster, string message)
    {
        var json = JsonSerializer.SerializeToNode(ManifestFixture.RealCoreLibrary.BindingGeneration) ??
            throw new InvalidOperationException("Core profile serialized as null.");
        json["enum_typing"] = JsonNode.Parse(roster);
        var profile = json.Deserialize<BindingGenerationConfig>() ?? throw new InvalidOperationException("Core profile deserialized as null.");

        await AssertRefusedAsync(profile with { FamilyId = "sdl2-core" }, FixtureLoader.Load(CompatFixture), message);
    }

    private static FakeCakeWorld TypedWorld(string root, string input, string enumText) =>
        PostProcessFixture.World()
            .WithTextFile($"{root}/SDL_render.g.cs", input)
            .WithTextFile($"{root}/SDL_pixels.g.cs", enumText);

    private static async Task ApplyTypedAsync(FakeCakeWorld world, string root)
    {
        var config = await PostProcessFixture.ConfigAsync(world);
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
        {
            FamilyId = "sdl2-core",
            EnumTyping =
            [
                Entry(Method, new() { Slot = "$return", Enum = PixelEnum, EnumHeader = PixelsHeader },
                    new() { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
                Entry(FieldOwner, new EnumTypingSlot { Slot = "flags", Enum = RendererEnum, EnumHeader = RendererHeader }),
            ],
        };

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
        var config = await PostProcessFixture.ConfigAsync(world);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, world.RepoRoot.Combine(root), "enum-typing"));

        await Assert.That(error?.Message).IsEqualTo(message);
        await Assert.That(world.ReadAllText(source)).IsEqualTo(input);
    }

    private static EnumTypingEntry Entry(string symbol, params EnumTypingSlot[] slots) => new()
    {
        Symbol = symbol,
        SourceHeader = RendererHeader,
        Slots = [.. slots],
    };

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
