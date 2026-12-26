using Build.Host;
using Build.Targets.VerifyClones.Models;
using Build.Targets.VerifyClones.Services;
using Cake.Common.Diagnostics;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.VerifyClones;

[TaskName("VerifyClones")]
[TaskDescription("Fails on copied code that no baseline holds, on a baseline entry whose clone is gone and above a ceiling")]
public sealed class VerifyClonesTask(CloneDetector detector) : AsyncFrostingTask<BuildContext>
{
    private readonly CloneDetector _detector = detector ?? throw new ArgumentNullException(nameof(detector));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _detector.EnsureReady();
        var failed = new List<string>();

        foreach (var scope in CloneScope.All)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            var result = await _detector.RunAsync(scope);
            context.Information(result.Summary);

            foreach (var clone in result.NewClones)
            {
                context.Error("  new clone, {0}", clone);
            }

            foreach (var fingerprint in result.StaleFingerprints)
            {
                context.Error("  the clone of baseline entry {0} is gone; run UpdateCloneBaselines", fingerprint);
            }

            if (!result.IsClean)
            {
                failed.Add(scope.Name);
            }
        }

        if (failed.Count > 0)
        {
            throw new CakeException($"The clone gate failed for: {string.Join(", ", failed)}.");
        }
    }
}
