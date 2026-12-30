using System.Globalization;
using Build.Host;
using Build.Targets.VerifyClones.Models;
using Build.Targets.VerifyClones.Services;
using Cake.Common.Diagnostics;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.VerifyClones;

[TaskName("UpdateCloneBaselines")]
[TaskDescription("Rewrites the clone baselines from the present code; the pull request gives the reason for each new entry")]
public sealed class UpdateCloneBaselinesTask(CloneDetector detector) : AsyncFrostingTask<BuildContext>
{
    private readonly CloneDetector _detector = detector ?? throw new ArgumentNullException(nameof(detector));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _detector.EnsureReady();

        foreach (var scope in CloneScope.All.Where(scope => scope.IsGated))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            var result = await _detector.RunAsync(scope, updateBaseline: true);

            if (result.ExitCode != 0)
            {
                throw new CakeException(string.Create(CultureInfo.InvariantCulture, $"jscpd exited with code {result.ExitCode} for '{scope.Name}'. Inspect the baseline diff."));
            }

            context.Information(result.Summary);
        }
    }
}
