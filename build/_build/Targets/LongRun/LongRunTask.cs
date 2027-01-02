using Build.Host;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Common.Tools.DotNet;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LongRun;

[TaskName("LongRun")]
[TaskDescription("Repeats real work of all packages for 11 minutes and fails when the memory grows")]
public sealed class LongRunTask(ConsumerSelector selector, DotNetSmokeRunner runner) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var rid = context.RuntimeIdentifier;
        var root = context.Paths.ArtifactsDir.Combine("long-run");
        var project = context.Paths.SmokeTestsRoot.CombineWithFilePath("package-smoke/LongRun/LongRun.csproj");
        var consumer = selector.Select(context, nameof(LongRun), latest: true);
        runner.PublishConsumer(context, root, [rid], consumer, selfContained: false, project: project);
        context.DotNetExecute(root.CombineWithFilePath($"publish/{rid}/LongRun.dll"), new ProcessArgumentBuilder().Append("11"));
    }
}
