using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Host.Cake;
using Build.Targets.GenerateBindings.Documentation;
using Build.Tests.Fixtures;
using Build.Tools.ClangSharp;

namespace Build.Tests.Unit.Targets.GenerateBindings.Documentation;

public sealed class DocumentationWriterTests
{
    private const string Data = "BindingGeneration/Generation/documentation";
    private const string Root = "Generated";
    private const string CountSentence = "Measure `count` points into an SDL_Size.";

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration with
    {
        FamilyId = "sdl2-core",
        PrimaryClassName = "SDL",
        PreformattedFunctions = ["SDL_Say"],
        FriendlyForms = Entries(
            ("SDL_GetName", "key", "utf8"),
            ("SDL_GetName", "return", "freed"),
            ("SDL_Measure", "points", "ReadOnlySpan(count)"),
            ("SDL_Measure", "size", "out")),
        Documentation = new DocumentationConfig
        {
            AddedParameters = Entries(("SDL_Measure", "count", "the number of points.")),
            FriendlySentences = Decide("SDL_Measure", CountSentence, "Measure points into an SDL_Size."),
        },
    };

    [Test]
    public async Task WriteAsync_Should_Give_Each_Member_The_Text_That_Is_True_For_It()
    {
        var world = World();

        var changes = await Writer(world, Profile).WriteAsync(world.RepoRoot.Combine(Root));

        var expected = FixtureLoader.Load($"{Data}-expected.cs.txt");
        await Assert.That(world.ReadAllText($"{Root}/Modern/SDL_door.g.cs")).IsEqualTo(expected);
        await Assert.That(world.ReadAllText($"{Root}/Compat/Platforms/Linux/SDL_door.g.cs"))
            .IsEqualTo(expected.Replace("'../Documentation", "'../../../Documentation", StringComparison.Ordinal));
        await Assert.That(world.ReadAllText($"{Root}/Documentation/SDL_door.xml")).IsEqualTo(FixtureLoader.Load($"{Data}-expected.xml.txt"));
        await Assert.That(changes).Contains("SDL_GetName: \"Call SDL_free() on it.\" -> \"\"");
    }

    /// <summary>Each of these would put a wrong sentence into the packages, or lose one, without a word.</summary>
    [Test]
    [Arguments("SDL_Flags", "\\brief", "\\blink", "SDL_door.h:3 SDL_Flags: the command '\\blink' has no translation")]
    [Arguments("SDL_Flags", "a door", "a \\link door", "SDL_door.h:3 SDL_Flags: the command '\\link' has no translation inside a text")]
    [Arguments("SDL_GetName", " * ```\n *\n", " *\n", "SDL_door.h:6 SDL_GetName: a block of code has no end")]
    [Arguments("SDL_GetName", "param key", "param keys", "SDL_door.h:6 SDL_GetName: SDL describes 'keys', and the function has no such parameter")]
    [Arguments("SDL_GetName", " * \\param key the key", " * \\param other the key", "SDL_GetName: SDL says nothing about the parameter 'key': describe it in added_parameters")]
    [Arguments("SDL_GetName", "Get a name, which must be freed with SDL_free().", "You own it, free it.", "SDL_GetName: no rule leaves a summary for its friendly forms")]
    [Arguments("SDL_Size", " * A size.", " * \\sa SDL_Flags", "SDL_door.h:1 SDL_Size: the text has no summary")]
    [Arguments("SDL_GetName", "never `NULL`", "a pointer", "SDL_GetName: decide in friendly_sentences what its friendly forms say for \"It is a pointer.\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 for f(&size)", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 for f(&size).\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 when `count` is 0", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 when `count` is 0.\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 when `size` is NULL", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 when `size` is NULL.\"")]
    [Arguments("SDL_Measure", "`count` points", "all points", "the entry SDL_Measure: '" + CountSentence + "' of 'documentation' matches nothing")]
    [Arguments("SDL_Say", "Say something", "Say 100%d", "SDL_Say: decide in friendly_sentences what its friendly forms say for \"Say 100%d.\"")]
    public async Task WriteAsync_Should_Stop_At_What_Nobody_Has_Decided(string name, string text, string changed, string error)
    {
        var world = World();
        var writer = Writer(world, Profile, name, text, changed);

        await Assert.That(Lines(await Assert.ThrowsAsync<InvalidOperationException>(() => writer.WriteAsync(world.RepoRoot.Combine(Root))))).Contains(error);
    }

    [Test]
    public async Task WriteAsync_Should_Stop_At_A_Kind_Of_Form_Without_A_Rule()
    {
        var world = World();
        var profile = Profile with { FriendlyForms = Profile.FriendlyForms.SetItem("SDL_Measure", Profile.FriendlyForms["SDL_Measure"].SetItem("size", "delegate")) };

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Writer(world, profile).WriteAsync(world.RepoRoot.Combine(Root)));

        await Assert.That(Lines(error)).Contains("SDL_Measure: no rule says how the text of a 'delegate' differs from C");
    }

    [Test]
    public async Task WriteAsync_Should_Name_The_Function_Whose_Exception_It_Cannot_Describe()
    {
        var world = World();
        world.WithTextFile($"{Root}/Modern/SDL_door.g.cs", FixtureLoader.Load($"{Data}.cs.txt").Replace("nameof(points)", "points", StringComparison.Ordinal));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Writer(world, Profile).WriteAsync(world.RepoRoot.Combine(Root)));

        await Assert.That(Lines(error)).Contains(
            "SDL_door.h:7 SDL_Measure: no rule says what 'throw new ArgumentException(\"It needs 4 elements.\", points);' tells the reader");
    }

    [Test]
    public async Task WriteAsync_Should_Keep_A_Sentence_That_Somebody_Has_Read_And_Correct_A_Mistake_Of_SDL()
    {
        var world = World();
        var profile = Profile with
        {
            Documentation = Profile.Documentation with
            {
                Mistakes = Entries(("SDL_Flags", "\\blink", "\\brief")),
                FriendlySentences = Profile.Documentation.FriendlySentences.AddRange(Decide("SDL_GetName", "It is a pointer.", null)),
            },
        };
        var comments = Comments("SDL_GetName", "never `NULL`", "a pointer");
        comments["SDL_Flags"] = comments["SDL_Flags"] with { Text = comments["SDL_Flags"].Text.Replace("\\brief", "\\blink", StringComparison.Ordinal) };

        await new DocumentationWriter(world.CakeContext, profile, comments).WriteAsync(world.RepoRoot.Combine(Root));

        await Assert.That(world.ReadAllText($"{Root}/Documentation/SDL_door.xml")).Contains("<para>It is\na pointer.</para>").And.Contains("<summary>What a door does.</summary>");
    }

    private static FakeCakeWorld World()
    {
        var source = FixtureLoader.Load($"{Data}.cs.txt");
        return FakeCakeWorld.CreateLinux()
            .WithTextFile($"{Root}/Modern/SDL_door.g.cs", source)
            .WithTextFile($"{Root}/Compat/Platforms/Linux/SDL_door.g.cs", source);
    }

    private static DocumentationWriter Writer(FakeCakeWorld world, BindingGenerationConfig profile, string name = "SDL_Say", string text = "", string changed = "") =>
        new(world.CakeContext, profile, Comments(name, text, changed));

    /// <summary>The comments of the fixture, one of them with another text. The line of each is its position.</summary>
    private static Dictionary<string, NativeComment> Comments(string name, string text, string changed)
    {
        var comments = CakeJsonExtensions
            .DeserializeJson<Dictionary<string, string>>(FixtureLoader.Load($"{Data}-comments.json"))!
            .Select((comment, index) => new NativeComment(comment.Key, comment.Value, "SDL_door.h", (uint)index + 1, comment.Key switch
            {
                "SDL_GetName" => ["key"],
                "SDL_Measure" => ["points", "count", "size"],
                _ => [],
            }))
            .ToDictionary(comment => comment.Name, StringComparer.Ordinal);

        if (text.Length > 0)
        {
            comments[name] = comments[name] with { Text = comments[name].Text.Replace(text, changed, StringComparison.Ordinal) };
        }

        return comments;
    }

    private static string[] Lines(Exception? error) => error!.Message.Split('\n');

    private static ImmutableDictionary<string, ImmutableDictionary<string, string>> Entries(params (string Name, string Key, string Value)[] entries) => entries
        .GroupBy(entry => entry.Name, StringComparer.Ordinal)
        .ToImmutableDictionary(group => group.Key, group => group.ToImmutableDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal), StringComparer.Ordinal);

    private static ImmutableDictionary<string, ImmutableDictionary<string, string?>> Decide(string function, string sentence, string? text) =>
        ImmutableDictionary<string, ImmutableDictionary<string, string?>>.Empty.Add(function, ImmutableDictionary<string, string?>.Empty.Add(sentence, text));
}
