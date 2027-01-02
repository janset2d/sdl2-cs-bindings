using System.Globalization;
using Build.Data.Manifest;
using Build.Host;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Build;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LinuxDesktopSmoke;

[TaskName("LinuxDesktopSmoke")]
[TaskDescription("Runs the ABI tests that need a real screen and real sound with the packed native libraries. The servers have to run already")]
public sealed class LinuxDesktopSmokeTask(IManifestRepository manifest, ConsumerSelector selector, DotNetSmokeRunner runner) : FrostingTask<BuildContext>
{
    private const string Tests = "/*/*/DesktopDriverTests/*";

    /// <summary>
    /// How many tests the filter selects, each case counted. The program does not count a skipped test as run, so one that skips or is gone fails the
    /// run. Whoever adds a test raises the number. When fewer ran than expected, look for a skip in the output first.
    /// </summary>
    private const int ExpectedTests = 12;

    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var (wave, framework) = selector.Select(context, nameof(LinuxDesktopSmoke), latest: true);
        PackageConsumerSmokeTask.RequirePackages(nameof(LinuxDesktopSmoke), context, manifest.Load(), wave);
        var root = context.Paths.ArtifactsDir.Combine("linux-desktop-smoke");
        var output = root.Combine("program");
        context.CleanDirectory(root);
        context.DotNetBuild(context.Paths.AbiTestsProject.FullPath, new DotNetBuildSettings
        {
            Configuration = context.BuildConfiguration,
            Framework = framework,
            OutputDirectory = output,
            MSBuildSettings = DotNetSmokeRunner.RestoreSettings(context.Paths.PackagesOutput, root.Combine("packages-cache"), wave),
        });
        context.CancellationToken.ThrowIfCancellationRequested();

        // 'dotnet test' counts a skipped test as run, so the program itself starts.
        var arguments = new ProcessArgumentBuilder()
            .Append($"--output Detailed --minimum-expected-tests {ExpectedTests.ToString(CultureInfo.InvariantCulture)}")
            .AppendSwitchQuoted("--treenode-filter", Tests)
            .AppendSwitchQuoted("--results-directory", root.Combine("results").FullPath);
        var program = output.CombineWithFilePath("Janset.SDL2.AbiTests").FullPath;
        runner.Execute(program, "on a real screen", arguments, context.Paths.RepoRoot, echoStdout: true, environmentVariables: null);
    }
}
