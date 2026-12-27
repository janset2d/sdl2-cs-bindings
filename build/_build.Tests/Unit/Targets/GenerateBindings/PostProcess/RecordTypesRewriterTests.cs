using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class RecordTypesRewriterTests
{
    private const string Source = "BindingGeneration/Generation/record-types.cs.txt";

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration with
    {
        FamilyId = "sdl2-core",
        Records = Records(("SDL_Picture", "frames ReadOnlySpan(count), file_name text, event text?, userdata set, padding hidden"), ("SDL_Table", "")),
    };

    [Test]
    public async Task Rewrite_Should_Give_Each_Record_A_Type_And_The_Functions_That_Type()
    {
        var rewriter = Rewriter(Profile);
        var output = PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), rewriter);

        await Assert.That(output).IsEqualTo(FixtureLoader.Load("BindingGeneration/Generation/record-types-expected.cs.txt"));
        await Assert.That(rewriter.ThrowOnErrors).ThrowsNothing();
    }

    [Test]
    [Arguments("file_name text, event text?, padding hidden", "'SDL_Picture.frames' of type SDL_Picture** takes no ''")]
    [Arguments("frames ReadOnlySpan(count), event text?, padding hidden", "'SDL_Picture.file_name' of type byte* takes no ''")]
    [Arguments("frames ReadOnlySpan(count), file_name text, event text?", "'SDL_Picture.padding' of type byte takes no ''")]
    [Arguments("frames ReadOnlySpan(count), file_name text, event text?, padding hidden, flags text", "'SDL_Picture.flags' of type uint takes no 'text'")]
    [Arguments("frames ReadOnlySpan(count), file_name text, event text?, padding hidden, title text", "'SDL_Picture' has no field 'title'")]
    [Arguments("frames ReadOnlySpan(length), file_name text, event text?, padding hidden", "'SDL_Picture' has no field 'length'")]
    public async Task Rewrite_Should_Ask_For_A_Decision_About_A_Field_That_It_Cannot_Read(string fields, string error)
    {
        await Assert.That(Errors(Profile with { Records = Profile.Records.SetItems(Records(("SDL_Picture", fields))) })).Contains(error);
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Record_That_The_Headers_No_Longer_Have()
    {
        await Assert.That(Errors(Profile with { Records = Profile.Records.Add("SDL_Gone", []) }))
            .IsEqualTo("record-types: sdl2-core: no record is named 'SDL_Gone'.");
    }

    private static RecordTypesRewriter Rewriter(BindingGenerationConfig profile) => new(profile, profile.Records.Keys.ToHashSet(StringComparer.Ordinal));

    private static string Errors(BindingGenerationConfig profile)
    {
        var rewriter = Rewriter(profile);
        PostProcessFixture.Rewrite(FixtureLoader.Load(Source), rewriter);
        return Assert.Throws<InvalidOperationException>(rewriter.ThrowOnErrors).Message;
    }

    /// <summary>One entry is a record and its fields, as in <c>padding hidden, userdata set</c>.</summary>
    private static ImmutableDictionary<string, ImmutableDictionary<string, string>> Records(params (string Record, string Fields)[] entries) =>
        entries.ToImmutableDictionary(entry => entry.Record, entry => entry.Fields
            .Split(", ", StringSplitOptions.RemoveEmptyEntries)
            .Select(field => field.Split(' '))
            .ToImmutableDictionary(field => field[0], field => field[1], StringComparer.Ordinal), StringComparer.Ordinal);
}
