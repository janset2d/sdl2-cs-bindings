using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class NamedGroupsTests
{
    private const string Header = """
        #define SDL_BUTTON_LEFT 1
        #define SDL_BUTTON_LMASK SDL_BUTTON(SDL_BUTTON_LEFT)
        /* #define SDL_BUTTON_OBSOLETE 0 */
        #define SDL_BUTTON_HELPER(X) (X)
        """;

    private const string Source = """
        namespace SDL2
        {
            public static partial class SDL
            {
                public const int SDL_BUTTON_LMASK = (1 << (1 - 1));
                public static uint SDL_BUTTON(int x)
                {
                    return (uint)(1 << (x - 1));
                }
            }

            public struct SDL_MouseMotionEvent
            {
                public uint state;
            }
        }
        """;

    private static readonly NamedGroupConfig Buttons = new()
    {
        Sdl3Version = "3.4.22",
        BaseType = "uint",
        Flags = true,
        Members = ["SDL_BUTTON_LMASK"],
        Pattern = "SDL_BUTTON_*",
        LeftOut = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("Button numbers.", ["SDL_BUTTON_LEFT"]),
    };

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealCoreLibrary.BindingGeneration with
    {
        FamilyId = "sdl2-core",
        NamedGroups = ImmutableDictionary<string, NamedGroupConfig>.Empty.Add("SDL_MouseButtonFlags", Buttons),
        EnumTyping = ImmutableDictionary<string, ImmutableList<string>>.Empty
            .Add("SDL_MouseButtonFlags", ["SDL_BUTTON.return", "SDL_MouseMotionEvent.state"]),
    };

    [Test]
    public async Task CheckNamedGroups_Should_Refuse_A_New_Definition_Even_Behind_A_Condition()
    {
        const string changed = Header + "\n#if HIDDEN\n# define SDL_BUTTON_EXTRA 32\n#endif";

        await Assert.That(UpstreamInventory.CheckNamedGroups(changed, Profile.NamedGroups))
            .IsEquivalentTo(["SDL_MouseButtonFlags: add 'SDL_BUTTON_EXTRA' to members or leave it out with the reason."], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("SDL_BUTTON_LMASK")]
    [Arguments("SDL_BUTTON_LEFT")]
    public async Task CheckNamedGroups_Should_Refuse_A_Missing_Member_Or_Exclusion(string name)
    {
        var changed = Header.Replace("#define " + name, "#define OTHER", StringComparison.Ordinal);

        await Assert.That(UpstreamInventory.CheckNamedGroups(changed, Profile.NamedGroups))
            .IsEquivalentTo([$"SDL_MouseButtonFlags: no matching definition for '{name}' in the headers."], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckNamedGroups_Should_Reject_An_Exclusion_That_Already_Has_A_Decision()
    {
        var group = Buttons with { LeftOut = Buttons.LeftOut.Add("Other buttons.", ["SDL_BUTTON_LMASK", "SDL_BUTTON_LEFT"]) };
        var groups = Profile.NamedGroups.SetItem("SDL_MouseButtonFlags", group);

        await Assert.That(UpstreamInventory.CheckNamedGroups(Header, groups)).IsEquivalentTo(
            ["SDL_MouseButtonFlags: duplicate decision for 'SDL_BUTTON_LEFT'.", "SDL_MouseButtonFlags: duplicate decision for 'SDL_BUTTON_LMASK'."],
            CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckNamedGroups_Should_Join_Continued_Lines_Before_Reading_Comments_And_Definitions()
    {
        const string changed = "// removed \\\r\n" + Header + "\n#define \\\nSDL_BUTTON_EXTRA 32";

        await Assert.That(UpstreamInventory.CheckNamedGroups(changed, Profile.NamedGroups)).IsEquivalentTo(
            ["SDL_MouseButtonFlags: add 'SDL_BUTTON_EXTRA' to members or leave it out with the reason.",
             "SDL_MouseButtonFlags: no matching definition for 'SDL_BUTTON_LEFT' in the headers."], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CheckNamedGroups_Should_Refuse_Two_Owners()
    {
        var groups = Profile.NamedGroups.Add("SDL_Other", Buttons);

        await Assert.That(UpstreamInventory.CheckNamedGroups(Header, groups))
            .IsEquivalentTo(["'SDL_BUTTON_LMASK' belongs to both SDL_MouseButtonFlags and SDL_Other."], CollectionOrdering.Matching);
    }

    [Test]
    [MatrixDataSource]
    public async Task EnumTyping_Should_Reject_A_Value_Outside_The_Underlying_Type(
        [Matrix("Compat", "Modern")] string backend, [Matrix("uint", "byte")] string basis)
    {
        var folder = "generated/" + backend;
        var input = Source.Replace("(1 << (1 - 1))", basis == "uint" ? "-1" : "256", StringComparison.Ordinal);
        var world = PostProcessFixture.World().WithTextFile(folder + "/buttons.g.cs", input);
        var profile = Profile with { NamedGroups = Profile.NamedGroups.SetItem("SDL_MouseButtonFlags", Buttons with { BaseType = basis }) };

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            EnumTyping.ApplyAsync(new GeneratedSyntaxFiles(world.CakeContext), world.RepoRoot.Combine(folder), profile));

        await Assert.That(error?.Message).Contains("SDL_BUTTON_LMASK = ");
        await Assert.That(world.ReadAllText(folder + "/buttons.g.cs")).IsEqualTo(input);
    }

    [Test]
    [MatrixDataSource]
    public async Task EnumTyping_Should_Reject_The_Wrong_Width_Or_Sign_Even_On_A_Field(
        [Matrix("Compat", "Modern")] string backend, [Matrix("int", "byte")] string storage)
    {
        var folder = "generated/" + backend;
        var input = Source.Replace("uint state", storage + " state", StringComparison.Ordinal);
        var world = PostProcessFixture.World().WithTextFile(folder + "/buttons.g.cs", input);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            EnumTyping.ApplyAsync(new GeneratedSyntaxFiles(world.CakeContext), world.RepoRoot.Combine(folder), Profile));

        await Assert.That(error?.Message).Contains($"SDL_MouseMotionEvent.state: '{storage}' must match the width and sign of 'SDL_MouseButtonFlags' (uint).");
    }
}
