using Build.Data.Manifest;
using Build.Host;
using Build.Host.Cake;
using Build.Results;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Format;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.Lint;

[TaskName("Lint")]
[TaskDescription("Checks whitespace and style and builds with analyzers, for every project that restores without the local package feed")]
public sealed class LintTask(IManifestRepository manifests) : AsyncFrostingTask<BuildContext>
{
    /// <summary>The libraries come from the manifest. Nothing notices a project that is missing here.</summary>
    private static readonly string[] OtherProjects =
    [
        "build/_build/Build.csproj",
        "build/_build.Tests/Build.Tests.csproj",
        "build/_build.ClangSharp.Tests/Build.ClangSharp.Tests.csproj",
        "build/analyzers/Janset.CodeStyle.Analyzers/Janset.CodeStyle.Analyzers.csproj",
        "build/analyzers/Janset.CodeStyle.Analyzers.Tests/Janset.CodeStyle.Analyzers.Tests.csproj",
        "tests/api-snapshot/ApiSnapshot.csproj",
        "tests/layout-proof/LayoutProof.csproj",
    ];

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var file = context.Paths.ArtifactsDir.CombineWithFilePath("lint/Lint.slnx");
        var solution = file.FullPath;
        var projects = manifests.Load().PackageFamilies.Select(family => family.ManagedProject).Concat(OtherProjects);
        context.EnsureDirectoryExists(file.GetDirectory());
        await context.WriteAllTextAsync(file, $"<Solution>{string.Concat(projects.Select(path => $"<Project Path=\"../../{path}\" />"))}</Solution>");
        context.DotNetRestore(solution);

        var checks = new CheckRun(context.CancellationToken);
        await checks.CheckAsync("whitespace", () => context.DotNetFormatWhitespace(solution, Format()));
        await checks.CheckAsync("style", () => context.DotNetFormatStyle(solution, Format(DotNetFormatSeverity.Warning)));
        await checks.CheckAsync("analyzers", () => context.DotNetBuild(solution, new() { Configuration = context.BuildConfiguration, NoRestore = true }));
        checks.ThrowOnFailure();
    }

    private static DotNetFormatSettings Format(DotNetFormatSeverity? severity = null) =>
        new() { NoRestore = true, VerifyNoChanges = true, Exclude = ["external"], Severity = severity };
}
