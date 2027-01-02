using System.Globalization;
using System.Text.Json;
using Build.Data.ProjectMetadata;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Host.Processes;
using Build.Host.Runtime;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Build;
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
        var results = new Dictionary<string, FilePath>(StringComparer.OrdinalIgnoreCase);

        foreach (var framework in frameworks)
        {
            var result = receipt.GetDirectory().CombineWithFilePath($"{framework}.json");

            if (!results.TryAdd(framework, result))
            {
                throw new CakeException($"{rid}: duplicate layout asset {framework}.");
            }

            if (context.FileExists(result))
            {
                context.DeleteFile(result);
            }
        }

        var environment = await runtimeEnvironment.ResolveAsync(rid, frameworks, context.CancellationToken);
        BuildAssets(context, frameworks, environment);
        var failures = new List<string>();

        foreach (var (framework, result) in results)
        {
            var exitCode = Compare(context, receipt, framework, environment);
            var failure = await CheckResultAsync(context, result, framework, exitCode);

            if (failure is not null)
            {
                failures.Add($"{rid} {framework}: {failure}");
            }
        }

        if (failures.Count > 0)
        {
            throw new CakeException(string.Join('\n', failures));
        }

        context.Information("{0}: native layouts match in {1}.", rid, string.Join(", ", frameworks));
    }

    private static async Task<string?> CheckResultAsync(BuildContext context, FilePath result, string framework, int exitCode)
    {
        if (exitCode != 0)
        {
            return string.Create(CultureInfo.InvariantCulture, $"the layout comparison exited with code {exitCode}.");
        }

        if (!context.FileExists(result))
        {
            return $"the layout comparison wrote no result to {context.Paths.GetRepoRelativePath(result)}.";
        }

        var report = await context.ToJsonAsync<JsonElement>(result);
        var asset = report.TryGetProperty("assetFramework", out var value) ? value.GetString() : null;
        return asset == framework ? null : $"the layout result identifies {asset ?? "no asset"}.";
    }

    private static DirectoryPath LayoutRoot(BuildContext context) => context.Paths.ArtifactsDir.Combine("binding-layout-build").Combine(context.Runtime.Rid);

    private static void BuildAssets(BuildContext context, string[] frameworks, IReadOnlyDictionary<string, string> environment)
    {
        var project = context.Paths.LayoutProofProject.GetDirectory().CombineWithFilePath("LayoutAssets.proj");
        context.DotNetBuild(project.FullPath, new DotNetBuildSettings
        {
            Configuration = context.BuildConfiguration,
            Runtime = context.Runtime.Rid,
            EnvironmentVariables = environment.ToDictionary(StringComparer.OrdinalIgnoreCase),
            MSBuildSettings = new DotNetMSBuildSettings()
                .WithProperty("LayoutAssets", string.Join('+', frameworks))
                .WithProperty("LayoutRoot", LayoutRoot(context).FullPath)
                .WithProperty("UseSharedCompilation", "false")
        });
    }

    private static int Compare(BuildContext context, FilePath receipt, string framework, IReadOnlyDictionary<string, string> environment)
    {
        var rid = context.Runtime.Rid;
        var exitCode = 0;
        var settings = new DotNetTestSettings
        {
            PathType = DotNetTestPathType.Project,
            NoBuild = true,
            Configuration = context.BuildConfiguration,
            Runtime = rid,
            EnvironmentVariables = environment.ToDictionary(StringComparer.OrdinalIgnoreCase),
            // Each asset framework gets its own outputs: netstandard2.0 and the latest framework share one executable framework.
            MSBuildSettings = new DotNetMSBuildSettings()
                .WithProperty("LayoutAssetFramework", framework)
                .WithProperty("ArtifactsPath", LayoutRoot(context).Combine(framework).FullPath)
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
