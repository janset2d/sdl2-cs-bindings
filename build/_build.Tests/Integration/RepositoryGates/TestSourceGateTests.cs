using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed partial class TestSourceGateTests
{
    [Test]
    public async Task TestSources_Should_Match_The_Shrinking_Baseline()
    {
        var baseline = GateBaseline.Load("test-source.baseline").Entries;
        var found = RepositoryFiles.Tracked
            .Where(GateScopes.IsTestSource)
            .SelectMany(path => TestSourceRules.Find(path, RepositoryFiles.ReadText(path) ?? string.Empty))
            .Concat(MirrorRule.Find(RepositoryFiles.Tracked))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var added = found.Except(baseline, StringComparer.Ordinal).ToArray();
        var stale = baseline.Except(found, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

        await Assert.That(added).IsEmpty().Because(
            "order-blind: pass CollectionOrdering. collapsed: assert on the collection, not on true or false. " +
            "clock: run the bound on a manual TimeProvider. long: split the file before 800 lines. " +
            "mirror: move the test beside its subject's mirror. cli-home: a new .NET home needs a review of its isolation.\n" + string.Join('\n', added));
        await Assert.That(stale).IsEmpty().Because("Fixed, so remove or lower the entry:\n" + string.Join('\n', stale));
    }

    [Test]
    public async Task TestInfrastructure_Should_Stay_Within_Its_Line_Budget()
    {
        const int ceiling = 5_400;
        const int slack = 200;
        var lines = RepositoryFiles.Tracked
            .Where(path => GateScopes.IsTestSource(path) && !path.EndsWith("Tests.cs", StringComparison.Ordinal)
                && path.Split('/').Any(folder => folder is "Fixtures" or "Infrastructure"))
            .Sum(path => (RepositoryFiles.ReadText(path) ?? string.Empty).Count('\n'));

        await Assert.That(lines).IsLessThanOrEqualTo(ceiling).Because(
            "test infrastructure grew: delete what no product test needs, or raise the ceiling and give the reason in the pull request");
        await Assert.That(lines).IsGreaterThan(ceiling - slack).Because(
            "test infrastructure shrank: lower the ceiling so it cannot grow back");
    }

    /// <summary>Another name compiles as well, but no stamp and no clone check covers it, and the next generation deletes it.</summary>
    [Test]
    public async Task GeneratedFolders_Should_Hold_Only_What_The_Generator_Writes()
    {
        var foreign = RepositoryFiles.Tracked.Where(path => path.StartsWith("spikes/binding-generators/clangsharp/src/", StringComparison.Ordinal)
            && path.Contains("/Generated/", StringComparison.Ordinal)
            && path.EndsWith(".cs", StringComparison.Ordinal) && !path.EndsWith(".g.cs", StringComparison.Ordinal));

        await Assert.That(foreign).IsEmpty();
    }

    /// <summary>Neither the build nor a formatter reads Markdown, and a rebase can leave a marker there.</summary>
    [Test]
    public async Task TrackedText_Should_Carry_No_Merge_Conflict_Marker()
    {
        var marked = RepositoryFiles.Tracked
            .Except(RepositoryFiles.Submodules, StringComparer.Ordinal)
            .Where(path => MergeMarker().IsMatch(RepositoryFiles.ReadText(path) ?? string.Empty));

        await Assert.That(marked).IsEmpty();
    }

    // Every conflict has both of these lines. The equals signs between them also underline a Markdown heading.
    [GeneratedRegex("^(?:<{7}|>{7}) ", RegexOptions.CultureInvariant | RegexOptions.Multiline, matchTimeoutMilliseconds: Timeout.Infinite)]
    private static partial Regex MergeMarker();
}
