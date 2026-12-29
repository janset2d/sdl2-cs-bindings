using System.Globalization;
using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;
using TUnit.Assertions.Enums;

namespace Build.Tests.Integration.QualityGates;

[GitWorkTreeOnly]
public sealed partial class WorkflowRunnerGateTests
{
    [Test]
    public async Task ThirdPartyActions_Should_Be_Pinned_By_Sha()
    {
        var references = WorkflowFiles.Paths
            .SelectMany(path =>
                WorkflowFiles.FindActionReferences(RepositoryFiles.ReadText(path)!)
                    .Where(reference => !reference.Value.StartsWith("./", StringComparison.Ordinal)
                        && !reference.Value.StartsWith("actions/", StringComparison.Ordinal))
                    .Select(reference => (Path: path, Reference: reference)))
            .ToArray();
        await Assert.That(references).IsNotEmpty();

        foreach (var (path, reference) in references)
        {
            await Assert.That(reference.Value)
                .Matches(@"\A(?:[A-Za-z0-9_.-]+/[A-Za-z0-9_./-]+@[0-9a-fA-F]{40}|docker://[^\s@]+@sha256:[0-9a-fA-F]{64})\z")
                .Because(string.Create(CultureInfo.InvariantCulture, $"{path}:{reference.Line}"));
        }
    }

    /// <summary>global.json brings the newest one. A job that installed something else would test what we do not support.</summary>
    [Test]
    public async Task DotNet_Should_Be_The_Supported_One_Wherever_It_Is_Installed()
    {
        const string setup = ".github/actions/dotnet-setup/action.yml";
        var older = DefaultFramework().Match(RepositoryFiles.ReadText("Directory.Build.props")!).Groups["version"].Value;
        var files = WorkflowFiles.Paths
            .Concat(RepositoryFiles.Tracked.Where(path => path.StartsWith("docker/", StringComparison.Ordinal)))
            .ToDictionary(path => path, path => RepositoryFiles.ReadText(path)!, StringComparer.Ordinal);
        var installed = files
            .SelectMany(file => InstalledDotNet().Matches(file.Value).Select(match => $"{file.Key}: {match.Groups["version"].Value}"))
            .ToArray();
        var owners = files
            .Where(file => WorkflowFiles.FindActionReferences(file.Value).Any(action => action.Value.StartsWith("actions/setup-dotnet@", StringComparison.Ordinal)))
            .Select(file => file.Key);

        await Assert.That(older).IsNotEmpty();
        await Assert.That(owners).IsEquivalentTo([setup], CollectionOrdering.Matching);
        var inputs = files[setup].Split('\n').Select(line => line.Trim()).ToArray();
        await Assert.That(inputs).Contains("global-json-file: global.json");
        await Assert.That(inputs).Contains($"dotnet-version: {older}.x");
        var others = installed.Where(entry => !entry.EndsWith($": {older}", StringComparison.Ordinal));
        await Assert.That(others).IsEmpty().Because($"beside the SDK of global.json only .NET {older} is installed, the DefaultTargetFramework of Directory.Build.props");
    }

    [Test]
    [Arguments("dotnet-version: 8.0.x")]
    [Arguments("dotnet-version: |\n  8.0.400\n")]
    [Arguments("for channel in 8.0; do")]
    [Arguments("./dotnet-install.ps1 -Channel 8.0 -Runtime dotnet")]
    public async Task An_Installed_DotNet_Should_Be_Found(string text) =>
        await Assert.That(InstalledDotNet().Matches(text).Select(match => match.Groups["version"].Value)).IsEquivalentTo(["8.0"], CollectionOrdering.Matching);

    [Test]
    public async Task RunnerLabels_Should_Be_Manifest_Runners()
    {
        var runners = WorkflowFiles.ManifestRunners;
        var labels = WorkflowFiles.Paths
            .SelectMany(path =>
                WorkflowFiles.FindRunnerLabels(RepositoryFiles.ReadText(path)!)
                    .Select(label => (Path: path, Label: label)))
            .ToArray();
        await Assert.That(labels).IsNotEmpty();

        foreach (var (path, label) in labels)
        {
            await Assert.That(runners).Contains(label.Value).Because(string.Create(CultureInfo.InvariantCulture, $"{path}:{label.Line}"));
        }
    }

    [Test]
    public async Task ManifestRunners_Should_Not_Use_Latest_Aliases()
    {
        var violations = WorkflowFiles.ManifestRunners
            .Where(runner => runner.Contains("latest", StringComparison.OrdinalIgnoreCase))
            .Select(runner => $"build/manifest.json: {runner}")
            .Concat(WorkflowFiles.Paths.SelectMany(path => WorkflowFiles.FindRunnerLabels(RepositoryFiles.ReadText(path)!)
                .Where(label => label.Value.Contains("latest", StringComparison.OrdinalIgnoreCase))
                .Select(label => string.Create(CultureInfo.InvariantCulture, $"{path}:{label.Line}: {label.Value}"))))
            .ToArray();
        await Assert.That(violations).IsEmpty();
    }

    [GeneratedRegex("<DefaultTargetFramework>net(?<version>[0-9.]+)<", RegexOptions.ExplicitCapture, Timeout.Infinite)]
    private static partial Regex DefaultFramework();

    /// <summary>Each version on a line of setup-dotnet or dotnet-install, and each one in a list below it.</summary>
    [GeneratedRegex(
        @"(?<=(dotnet-version:|dotnet-install|channel)[^\n]*[^\n.0-9])\b(?<version>[0-9]+\.[0-9]+)|^[ -]*(?<version>[0-9]+\.[0-9]+)(\.[0-9x]+)?[ ]*\r?$",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout.Infinite)]
    private static partial Regex InstalledDotNet();
}
