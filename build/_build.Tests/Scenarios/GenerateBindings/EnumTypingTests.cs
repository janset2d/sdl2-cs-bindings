using System.Text.Json;
using System.Text.Json.Nodes;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings;
using Build.Tests.Fixtures;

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

    [Test]
    [Arguments("Compat", "compat")]
    [Arguments("Modern", "modern")]
    public async Task ApplyAsync_Should_Change_Only_Rostered_Types(string codegen, string fixture)
    {
        var input = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}.cs.txt");
        var expected = FixtureLoader.Load($"BindingGeneration/Generation/enum-typing-{fixture}-expected.cs.txt");
        var root = $"Janset.SDL2.Core/Generated/{codegen}";
        var source = $"{root}/SDL_render.g.cs";
        var enumSource = $"{root}/SDL_pixels.g.cs";
        var enumText = FixtureLoader.Load("BindingGeneration/Generation/enum-typing-pixels.cs.txt");
        var world = PostProcessFixture.World().WithTextFile(source, input).WithTextFile(enumSource, enumText);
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

        await Assert.That(world.ReadAllText(source)).IsEqualTo(expected.ReplaceLineEndings("\n"));
        await Assert.That(world.ReadAllText(enumSource)).IsEqualTo(enumText);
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
    [Arguments(
        "byte", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'byte' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "uint*", "SDL_RendererFlags", "SDL_render.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: 'uint*' and enum 'SDL_RendererFlags' with underlying type 'int' do not have the same ABI width.")]
    [Arguments(
        "uint", "SDL_RendererFlags", "SDL_pixels.h",
        "enum-typing: sdl2-core SDL_TestEnum.flags: expected one generated enum 'SDL_RendererFlags' in 'SDL_pixels.h'.")]
    public async Task ApplyAsync_Should_Refuse_An_Unsupported_Slot_Or_Wrong_Header(string oldType, string enumName, string header, string message)
    {
        var input = FixtureLoader.Load(CompatFixture)
            .Replace("uint flags, uint keep", $"{oldType} flags, uint keep", StringComparison.Ordinal);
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

    private static async Task AssertRefusedAsync(BindingGenerationConfig profile, string input, string message)
    {
        const string root = "Janset.SDL2.Core/Generated/Compat";
        const string source = root + "/SDL_render.g.cs";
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
}
