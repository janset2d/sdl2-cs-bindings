using Build.Host;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Common.IO;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.RunPublishedConsumer;

[TaskName("RunPublishedConsumer")]
[TaskDescription("Runs the portable and matching published package consumers in both import orders")]
public sealed class RunPublishedConsumerTask(DotNetSmokeRunner runner) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var output = context.Paths.ArtifactsDir.Combine("cross-publish/publish");
        var assembly = context.Paths.PackageConsumerSmokeProject.GetFilenameWithoutExtension();

        foreach (var name in new[] { "portable", context.RuntimeIdentifier })
        {
            var program = output.CombineWithFilePath($"{name}/{assembly}.dll");

            if (!context.FileExists(program))
            {
                throw new CakeException($"Missing published program {program}.");
            }

            DotNetSmokeRunner.RunOrders(context, program.FullPath, context.Paths.PackagesOutput.FullPath, (order, args) =>
                runner.Execute("dotnet", $"{program} ({order} first)", args, context.Paths.RepoRoot, true, null));
        }
    }
}
