using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.QualityGates;

[GitWorkTreeOnly]
[ClassDataSource<SuppressionLedgerSession>(Shared = SharedType.PerTestSession)]
public sealed class SuppressionLedgerTests(SuppressionLedgerSession session)
{
    [Test]
    public async Task Ledger_Should_Match_The_Baseline()
    {
        await Assert.That(session.Added).IsEmpty().Because(string.Join(Environment.NewLine, session.Added));
    }

    [Test]
    public async Task Ledger_Baseline_Should_List_Only_Entries_Still_Present()
    {
        await Assert.That(session.Stale).IsEmpty().Because(string.Join(Environment.NewLine, session.Stale));
    }

    [Test]
    public async Task Ledger_Should_Match_The_Complete_Rendered_Baseline()
    {
        await Assert.That(session.Baseline.ReplaceLineEndings("\n")).IsEqualTo(SuppressionLedger.Render(session.Entries));
    }

    [Test]
    public async Task StagingMarkers_Should_Be_Gone()
    {
        var markers = session.Entries.Where(entry => entry.StartsWith("staging-marker ", StringComparison.Ordinal));

        await Assert.That(markers).IsEmpty();
    }

    [Test]
    public async Task Rule_Should_Be_Suppressed_Through_One_Channel_In_Each_File()
    {
        await Assert.That(SuppressionShape.FindOverlaps(SuppressionLedger.ScannedFiles())).IsEmpty();
    }

    [Test]
    public async Task EditorConfig_Should_Declare_Each_Section_Once_And_For_Files_That_Exist()
    {
        var scanned = SuppressionLedger.ScannedFiles();
        var others = RepositoryFiles.Tracked.Except(scanned.Select(file => file.Path), StringComparer.Ordinal).Select(path => (path, string.Empty));

        // The files of a submodule are not tracked here, so a section below one cannot be judged.
        var idle = SuppressionShape
            .FindIdleSections([.. scanned, .. others])
            .Where(section => !RepositoryFiles.Submodules.Any(path => section.Contains($"[{path}/", StringComparison.Ordinal)));

        await Assert.That(idle).IsEmpty();
    }
}
