using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed partial class RoadmapGateTests
{
    [Test]
    [Arguments("Known gaps")]
    [Arguments("Backlog")]
    public async Task Entries_Should_Name_Their_Issue(string section)
    {
        var roadmap = RepositoryFiles.ReadText("docs/ROADMAP.md")!.ReplaceLineEndings("\n") + "\n";
        var text = Section().Split(roadmap).Single(part => part.Split('\n')[0].Trim() == section);
        var entries = Entry().Matches(text).Select(entry => entry.Value).ToArray();

        await Assert.That(entries).IsNotEmpty();
        await Assert.That(entries.Where(entry => !Issue().IsMatch(entry)))
            .IsEmpty()
            .Because("a gap without an issue never gets its turn: file one, put the facts there and link it here");
    }

    [GeneratedRegex("^## ", RegexOptions.Multiline, 1000)]
    private static partial Regex Section();

    [GeneratedRegex(@"^[-*] .*\n([ \t]+\S.*\n)*", RegexOptions.Multiline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Entry();

    [GeneratedRegex(@"\]\(https://github\.com/janset2d/sdl2-cs-bindings/issues/[1-9]\d*\)", RegexOptions.None, 1000)]
    private static partial Regex Issue();
}
