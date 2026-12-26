using System.Globalization;
using Build.Data.ProjectMetadata;
using Build.Host;
using Build.Host.Paths;
using Build.Host.Processes;
using Build.Host.Runtime;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Common.Tools.DotNet.Test;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.ValidateBindingLayouts;

[TaskName("ValidateBindingLayouts")]
[TaskDescription("Compares the storage of every generated binding asset with the RID's native layout receipt")]
public sealed class ValidateBindingLayoutsTask(IDotNetRuntimeEnvironment runtimeEnvironment) : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var rid = context.Runtime.Rid;
        var receipt = context.Paths.GetNativeLayoutReceiptFile(rid);

        if (!context.FileExists(receipt))
        {
            throw new CakeException($"ValidateBindingLayouts found no native layout receipt for '{rid}'. Run --target NativeSmoke --rid {rid} first.");
        }

        var frameworks = SupportedFrameworks.Read(context).Where(framework => CanRun(framework, context.Runtime.Family)).ToArray();
        var environment = await runtimeEnvironment.ResolveAsync(rid, frameworks, context.CancellationToken);
        var failures = new List<string>();

        foreach (var framework in frameworks)
        {
            var result = receipt.GetDirectory().CombineWithFilePath($"{framework}.json");

            if (context.FileExists(result))
            {
                context.DeleteFile(result);
            }

            var exitCode = Compare(context, receipt, framework, environment);

            if (exitCode != 0)
            {
                failures.Add(string.Create(CultureInfo.InvariantCulture, $"{rid} {framework}: the layout comparison exited with code {exitCode}."));
            }
            else if (!context.FileExists(result))
            {
                failures.Add($"{rid} {framework}: the layout comparison wrote no result to {context.Paths.GetRepoRelativePath(result)}.");
            }
        }

        if (failures.Count > 0)
        {
            throw new CakeException(string.Join('\n', failures));
        }

        context.Information("{0}: native layouts match in {1}.", rid, string.Join(", ", frameworks));
    }

    private static int Compare(BuildContext context, FilePath receipt, string framework, IReadOnlyDictionary<string, string> environment)
    {
        var rid = context.Runtime.Rid;
        var exitCode = 0;
        var settings = new DotNetTestSettings
        {
            PathType = DotNetTestPathType.Project,
            Configuration = context.BuildConfiguration,
            Runtime = rid,
            EnvironmentVariables = environment.ToDictionary(StringComparer.OrdinalIgnoreCase),
            // Each asset framework gets its own outputs: netstandard2.0 and the latest framework share one executable framework.
            MSBuildSettings = new DotNetMSBuildSettings()
                .WithProperty("LayoutAssetFramework", framework)
                .WithProperty("ArtifactsPath", context.Paths.ArtifactsDir.Combine("binding-layout-build").Combine(rid).Combine(framework).FullPath)
                .WithProperty("UseSharedCompilation", "false"),
            ArgumentCustomization = arguments => arguments
                .Append("--test-parameter")
                .AppendQuoted($"native-receipt={receipt.FullPath}")
                .Append("--test-parameter")
                .Append($"expected-architecture={rid.Split('-')[^1]}"),
            HandleExitCode = code =>
            {
                exitCode = code;
                return true;
            },
        };
        context.DotNetTest(context.Paths.LayoutProofProject.FullPath, settings);
        return exitCode;
    }

    private static bool CanRun(string framework, RuntimeFamily family) =>
        family == RuntimeFamily.Windows || !framework.StartsWith("net4", StringComparison.Ordinal);
}
