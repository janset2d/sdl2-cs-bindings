using Build.Data.Versions;
using Build.Host;
using Build.Targets.PackageConsumerSmoke.Services;
using Build.Validation.Conventions;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.RunPublishedConsumer;

[TaskName("RunPublishedConsumer")]
[TaskDescription("Runs the portable and matching published package consumers in both import orders")]
public sealed class RunPublishedConsumerTask(IVersionFileRepository versions, DotNetSmokeRunner runner) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("RunPublishedConsumer requires --versions-file <path>."));
        var output = context.Paths.ArtifactsDir.Combine("cross-publish/publish");

        foreach (var name in new[] { "portable", context.RuntimeIdentifier })
        {
            var program = output.CombineWithFilePath($"{name}/Consumer.dll");

            if (!context.FileExists(program))
            {
                throw new CakeException($"Missing published program {program}.");
            }

            foreach (var order in new[] { "core", "satellite" })
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                var args = new ProcessArgumentBuilder().AppendQuoted(program.FullPath).Append("--work --order").Append(order);

                foreach (var (family, version) in wave)
                {
                    var id = FamilyIdentifierConventions.NativePackageId(family.Value);
                    args.AppendQuoted(context.Paths.GetPackageOutputFile(id, version.ToNormalizedString()).FullPath);
                }

                runner.Execute("dotnet", $"{program} ({order} first)", args, context.Paths.RepoRoot, true, null);
            }
        }
    }
}
