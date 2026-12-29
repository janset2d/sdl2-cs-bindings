using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed partial class DocumentationCitationGateTests
{
    [Test]
    public async Task NonMarkdownFiles_Should_Not_Cite_Documentation_Paths()
    {
        var baseline = GateBaseline.Load("doc-citations.baseline");
        var offenders = Citations().Except(baseline.Entries, StringComparer.Ordinal).ToArray();
        await Assert.That(offenders).IsEmpty().Because("\n" + string.Join('\n', offenders));
    }

    [Test]
    public async Task CitationBaseline_Should_List_Only_Citations_Still_Present()
    {
        var stale = GateBaseline.Load("doc-citations.baseline").Entries
            .Except(Citations(), StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        await Assert.That(stale).IsEmpty().Because("Stale baseline entries:\n" + string.Join('\n', stale));
    }

    /// <summary>What a reader of the code cannot follow: a plan's task, a design section, a decision or research number. Also a switch that accepts snapshots unread.</summary>
    [Test]
    public async Task NonMarkdownFiles_Should_Carry_No_Residue_Of_A_Plan()
    {
        var residue = RepositoryFiles.Tracked
            .Where(path => GateScopes.IsCitationScanned(path) && !path.Contains("/Generated/", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .SelectMany(path => Residue().Matches(RepositoryFiles.ReadText(path) ?? string.Empty).Select(match => $"{path}|{match.Value}"));

        await Assert.That(residue).IsEmpty();
    }

    private static string[] Citations() => [.. RepositoryFiles.Tracked
        .Where(GateScopes.IsCitationScanned)
        .SelectMany(path => Citation().Matches(RepositoryFiles.ReadText(path) ?? string.Empty).Select(match => $"{path}|{match.Value}"))
        .Distinct(StringComparer.Ordinal)
        .Order(StringComparer.Ordinal)];

    [GeneratedRegex("(?<![\\w./\\\\-])(?:(?:\\.\\.[/\\\\])*docs[/\\\\][^\\s\"'<>)\\]]+|AGENTS\\.md|GLOSSARY\\.md)", RegexOptions.None, 1000)]
    private static partial Regex Citation();

    [GeneratedRegex(
        @"\bTask [0-9]+\b|\bdesign §|(?<![A-Za-z])(?i:constitution)(?![A-Za-z])|\bADR-[0-9]{3,4}\b|\bQ[0-9]{3}\b|(?<![A-Za-z])[Aa]uto_?[Vv]erify(?![A-Za-z])", RegexOptions.None, Timeout.Infinite)]
    private static partial Regex Residue();
}
