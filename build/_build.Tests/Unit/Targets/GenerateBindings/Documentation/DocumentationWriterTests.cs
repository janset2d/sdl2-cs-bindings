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
            ("SDL_Measure", "size", "out"),
            ("SDL_Move", "place", "ref?"),
            ("SDL_Paint", "pixels", "Pixels(format,width,height,pitch)")),
        CallbackTypes = ImmutableDictionary<string, string>.Empty.Add("SDL_Watcher", "bool (ref SDL_Size place, string? name)"),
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
    [Arguments("SDL_Flags", "brief What a door does.", "sa SDL_Size", "SDL_door.h:3 SDL_Flags: the text has no summary")]
    [Arguments("SDL_GetName", "never `NULL`", "a pointer", "SDL_GetName: decide in friendly_sentences what its friendly forms say for \"It is a pointer.\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 for f(&size)", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 for f(&size).\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 when `count` is 0", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 when `count` is 0.\"")]
    [Arguments("SDL_Measure", "0 or -1", "0 when `size` is NULL", "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"0 when `size` is NULL.\"")]
    [Arguments("SDL_Measure", "`count` points", "all points", "the entry SDL_Measure: '" + CountSentence + "' of 'documentation' matches nothing")]
    [Arguments("SDL_Measure", " a pointer filled in with the size, may be NULL.", "", "SDL_Measure: SDL says nothing about the parameter 'size': describe it in added_parameters")]
    [Arguments("SDL_Measure", "returns 0 or -1.", "threadsafety A pointer `size`.",
        "SDL_Measure: decide in friendly_sentences what its friendly forms say for \"A pointer `size`.\"")]
    [Arguments("SDL_Move", "Move to", "`place` or NULL, move to", "SDL_Move: decide in friendly_sentences what its friendly forms say for \"`place` or NULL, move to an Guid.\"")]
    [Arguments("SDL_Watch", "watcher returns 0", "answer is 0", "SDL_Watch: decide in friendly_sentences what its friendly forms say for \"Watch until the answer is 0.\"")]
    [Arguments("SDL_Watch", "`userdata` back", "the user data", "SDL_Watch: decide in friendly_sentences what its friendly forms say for \"The watcher gets the user data.\"")]
    [Arguments("SDL_Say", "Say something", "Say 100%d", "SDL_Say: decide in friendly_sentences what its friendly forms say for \"Say 100%d.\"")]
    public async Task WriteAsync_Should_Stop_At_What_Nobody_Has_Decided(string name, string text, string changed, string error)
    {
        var world = World();
        var writer = Writer(world, Profile, name, text, changed);

        await Assert.That(Lines(await Assert.ThrowsAsync<InvalidOperationException>(() => writer.WriteAsync(world.RepoRoot.Combine(Root))))).Contains(error);
    }

    /// <summary>The first one stands, as in the neutral view. Nobody would see the other one, and an unknown command in it stops the run all the same.</summary>
    [Test]
    public async Task WriteAsync_Should_Report_A_Second_Comment_And_Read_Those_That_No_Member_Takes()
    {
        var world = World();
        var second = new NativeComment("SDL_Say", "/** Say it on another platform. */", "SDL_door.h", 40, []);

        var report = await new DocumentationWriter(world.CakeContext, Profile, [.. Comments("", "", ""), second]).WriteAsync(world.RepoRoot.Combine(Root));
        NativeComment[] unread = [second with { Text = "/** \\blink */" }, new NativeComment("SDL_Gone", "/** \\gone */", "SDL_door.h", 41, [])];
        var failing = new DocumentationWriter(world.CakeContext, Profile, [.. Comments("", "", ""), .. unread]);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => failing.WriteAsync(world.RepoRoot.Combine(Root)));

        await Assert.That(report).Contains("Second comment: SDL_Say: SDL_door.h:40 is left out, SDL_door.h:12 stands");
        await Assert.That(Lines(error)).Contains("SDL_door.h:40 SDL_Say: the command '\\blink' has no translation");
        await Assert.That(Lines(error)).Contains("SDL_door.h:41 SDL_Gone: the command '\\gone' has no translation");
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
        var comments = Comments("SDL_GetName", "never `NULL`", "a pointer")
            .Select(comment => comment.Name == "SDL_Flags" ? comment with { Text = comment.Text.Replace("\\brief", "\\blink", StringComparison.Ordinal) } : comment);

        await new DocumentationWriter(world.CakeContext, profile, [.. comments]).WriteAsync(world.RepoRoot.Combine(Root));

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
    private static NativeComment[] Comments(string name, string text, string changed)
    {
        return [.. CakeJsonExtensions
            .DeserializeJson<Dictionary<string, string>>(FixtureLoader.Load($"{Data}-comments.json"))!
            .Select((comment, index) => new NativeComment(comment.Key, Changed(comment.Key, comment.Value), "SDL_door.h", (uint)index + 1, comment.Key switch
            {
                "SDL_GetName" => ["key"],
                "SDL_Measure" => ["points", "count", "size"],
                "SDL_Watch" => ["watcher", "userdata"],
                _ => [],
            }))];

        string Changed(string key, string comment) => key == name && text.Length > 0 ? comment.Replace(text, changed, StringComparison.Ordinal) : comment;
    }

    private static string[] Lines(Exception? error) => error!.Message.Split('\n');

    private static ImmutableDictionary<string, ImmutableDictionary<string, string>> Entries(params (string Name, string Key, string Value)[] entries) => entries
        .GroupBy(entry => entry.Name, StringComparer.Ordinal)
        .ToImmutableDictionary(group => group.Key, group => group.ToImmutableDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal), StringComparer.Ordinal);

    private static ImmutableDictionary<string, ImmutableDictionary<string, string?>> Decide(string function, string sentence, string? text) =>
        ImmutableDictionary<string, ImmutableDictionary<string, string?>>.Empty.Add(function, ImmutableDictionary<string, string?>.Empty.Add(sentence, text));
}
