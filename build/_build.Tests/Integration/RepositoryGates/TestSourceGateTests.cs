using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed class TestSourceGateTests
{
    [Test]
    public async Task TestSources_Should_Match_The_Shrinking_Baseline()
    {
        var baseline = GateBaseline.Load("test-source.baseline").Entries;
        var found = RepositoryFiles.Tracked
            .Where(GateScopes.IsTestSource)
            .SelectMany(path => TestSourceRules.Find(path, RepositoryFiles.ReadText(path) ?? string.Empty))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var added = found.Except(baseline, StringComparer.Ordinal).ToArray();
        var stale = baseline.Except(found, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

        await Assert.That(added).IsEmpty().Because(
            "order-blind: pass CollectionOrdering. collapsed: assert on the collection, not on true or false. " +
            "clock: run the bound on a manual TimeProvider. long: split the file before 800 lines.\n" + string.Join('\n', added));
        await Assert.That(stale).IsEmpty().Because("Fixed, so remove or lower the entry:\n" + string.Join('\n', stale));
    }
}
