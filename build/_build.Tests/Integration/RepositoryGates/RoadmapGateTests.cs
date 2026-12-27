using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed partial class RoadmapGateTests
{
    [Test]
    public async Task KnownGaps_And_Backlog_Should_Name_Their_Issue()
    {
        var entries = Section()
            .Matches(RepositoryFiles.ReadText("docs/ROADMAP.md")!.ReplaceLineEndings("\n"))
            .SelectMany(section => Entry().Matches(section.Value))
            .Select(entry => entry.Value)
            .ToArray();
        var withoutIssue = entries.Where(entry => !entry.Contains("/issues/", StringComparison.Ordinal));

        await Assert.That(entries).IsNotEmpty();
        await Assert.That(withoutIssue)
            .IsEmpty()
            .Because("a gap without an issue never gets its turn: file one, put the facts there and link it here");
    }

    [GeneratedRegex(@"^## (Known gaps|Backlog)\n.*?(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Section();

    [GeneratedRegex(@"^- .*\n(  .*\n)*", RegexOptions.Multiline | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Entry();
}
