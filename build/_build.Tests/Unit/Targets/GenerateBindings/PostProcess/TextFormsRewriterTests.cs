using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class TextFormsRewriterTests
{
    private const string Source = "BindingGeneration/Generation/text-forms.cs.txt";

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration with
    {
        FamilyId = "sdl2-core",
        TextForms = Forms(("SDL_Find", "name utf8, default utf8?, return utf8?"), ("SDL_Draw", "text latin1"), ("SDL_Open", "file utf8")),
        TextRaw = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("The caller frees the result.", ["SDL_Copy"]),
    };

    [Test]
    public async Task Rewrite_Should_Give_Each_Function_Its_Forms_And_Keep_The_Raw_Ones()
    {
        var rewriter = new TextFormsRewriter(Profile);
        var output = PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), rewriter);

        await Assert.That(output).IsEqualTo(FixtureLoader.Load("BindingGeneration/Generation/text-forms-expected.cs.txt"));
        await Assert.That(rewriter.ThrowOnErrors).ThrowsNothing();
    }

    [Test]
    [Arguments("name utf8, default utf8?", "'SDL_Find' has text in name and default and return: describe it in text_forms or name it in text_raw")]
    [Arguments("name utf8, default utf-8, return utf8?", "'SDL_Find' has the unknown kind 'utf-8' for default")]
    [Arguments("name utf8, default utf8?, return latin1", "'SDL_Find' has the unknown kind 'latin1' for return")]
    public async Task Rewrite_Should_Ask_For_A_Decision_About_Every_Text(string form, string error)
    {
        await Assert.That(Errors(Profile with { TextForms = Profile.TextForms.SetItems(Forms(("SDL_Find", form))) })).IsEqualTo($"text-forms: sdl2-core: {error}.");
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Leftover_Entry_And_A_Pointer_Form_With_A_Taken_Name()
    {
        var profile = Profile with { TextForms = Profile.TextForms.SetItems(Forms(("SDL_Gone", "text utf8"))) };

        await Assert.That(Errors(profile, "SDL_GetKeyboard", "SDL_DrawPtr")).IsEqualTo(
            "text-forms: sdl2-core: no function with text is named 'SDL_Gone'; the pointer form 'SDL_DrawPtr' has the name of a function.");
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Function_In_Both_Lists_And_A_Text_That_C_Can_Change()
    {
        var both = Profile with { TextRaw = Profile.TextRaw.Add("Another reason.", ["SDL_Draw"]) };

        await Assert.That(Errors(both)).IsEqualTo("text-forms: sdl2-core: 'SDL_Draw' stands in text_forms and in text_raw.");
        await Assert.That(Errors(Profile, "SDL_Draw([NativeTypeName(\"const char *\")]", "SDL_Draw([NativeTypeName(\"char *\")]")).IsEqualTo(
            "text-forms: sdl2-core: 'SDL_Draw' can write to text, so it takes no text form.");
    }

    private static string Errors(BindingGenerationConfig profile, string name = "", string renamed = "")
    {
        var rewriter = new TextFormsRewriter(profile);
        var source = FixtureLoader.Load(Source);
        PostProcessFixture.Rewrite(name.Length == 0 ? source : source.Replace(name, renamed, StringComparison.Ordinal), rewriter);
        return Assert.Throws<InvalidOperationException>(rewriter.ThrowOnErrors).Message;
    }

    /// <summary>One entry is a function and its slots, as in <c>name utf8, return utf8?</c>.</summary>
    private static ImmutableDictionary<string, ImmutableDictionary<string, string>> Forms(params (string Function, string Slots)[] entries) =>
        entries.ToImmutableDictionary(entry => entry.Function, entry => entry.Slots
            .Split(", ")
            .Select(slot => slot.Split(' '))
            .ToImmutableDictionary(slot => slot[0], slot => slot[1], StringComparer.Ordinal), StringComparer.Ordinal);
}
