using System.Globalization;
using System.Text.Json.Nodes;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Targets.VerifyClones.Models;
using Build.Tools.Jscpd;
using Cake.Common;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.VerifyClones.Services;

/// <summary>Runs the pinned jscpd over one scope and reads its reports.</summary>
public sealed class CloneDetector(ICakeContext cakeContext, IPathService pathService)
{
    private static readonly TimeSpan ScopeTimeout = TimeSpan.FromMinutes(10);

    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly DirectoryPath _folder = (pathService ?? throw new ArgumentNullException(nameof(pathService))).RepoRoot.Combine("build/jscpd");
    private readonly DirectoryPath _reports = pathService.ArtifactsDir.Combine("clones");

    private FilePath Script => _folder.CombineWithFilePath("node_modules/jscpd/run-jscpd.js");

    /// <summary>jscpd skips an ignore pattern that it cannot compile, without a word, so a script proves each of them first.</summary>
    public void EnsureReady()
    {
        if (!_cakeContext.FileExists(Script))
        {
            throw new CakeException("The clone detector is not installed. Run once: npm ci --prefix build/jscpd");
        }

        var check = _folder.CombineWithFilePath("check-patterns.mjs");

        if (_cakeContext.StartProcess("node", new ProcessSettings { Arguments = new ProcessArgumentBuilder().AppendQuoted(check.FullPath) }) != 0)
        {
            throw new CakeException("An ignore pattern of the clone detector hides nothing. The output above names it.");
        }
    }

    public async Task<CloneScopeResult> RunAsync(CloneScope scope, bool updateBaseline = false)
    {
        ArgumentNullException.ThrowIfNull(scope);

        var output = _reports.Combine(scope.Name);
        var settings = new JscpdSettings(Script, _folder.CombineWithFilePath(scope.Name + ".json"), output)
        {
            ToolTimeout = ScopeTimeout,
            UpdateBaseline = updateBaseline,
        };
        var reportFile = output.CombineWithFilePath("jscpd-report.json");

        if (_cakeContext.FileExists(reportFile))
        {
            _cakeContext.DeleteFile(reportFile);
        }

        var exitCode = Detect(scope, settings);

        if (!_cakeContext.FileExists(reportFile))
        {
            throw new CakeException(string.Create(CultureInfo.InvariantCulture, $"jscpd wrote no report for '{scope.Name}' (exit code {exitCode})."));
        }

        var report = await _cakeContext.ToJsonAsync<JsonObject>(reportFile);
        var total = report["statistics"]!["total"]!;

        return new CloneScopeResult(
            scope,
            exitCode,
            total["clones"]!.GetValue<int>(),
            total["percentage"]!.GetValue<double>(),
            [.. report["duplicates"]!.AsArray().Where(clone => clone!["isNew"]?.GetValue<bool>() == true).Select(clone => Describe(clone!))],
            scope.IsGated && !updateBaseline ? await FindStaleFingerprintsAsync(scope, output) : []);
    }

    private int Detect(CloneScope scope, JscpdSettings settings)
    {
        try
        {
            return _cakeContext.Jscpd(settings);
        }
        catch (TimeoutException exception)
        {
            throw new CakeException($"jscpd did not finish '{scope.Name}' within {ScopeTimeout:c}.", exception);
        }
    }

    private static string Describe(JsonNode clone) => string.Create(CultureInfo.InvariantCulture,
        $"{clone["tokens"]!.GetValue<int>()} tokens: {Place(clone["firstFile"]!)} <-> {Place(clone["secondFile"]!)}");

    private static string Place(JsonNode fragment) => string.Create(CultureInfo.InvariantCulture,
        $"{fragment["name"]!.GetValue<string>().Replace('\\', '/')}:{fragment["start"]!.GetValue<int>()}-{fragment["end"]!.GetValue<int>()}");

    /// <summary>The SARIF report of the same run carries the detector's own fingerprints.</summary>
    private async Task<IReadOnlyList<string>> FindStaleFingerprintsAsync(CloneScope scope, DirectoryPath output)
    {
        var baseline = await _cakeContext.ToJsonAsync<JsonObject>(_folder.CombineWithFilePath(scope.Name + ".baseline.json"));
        var sarif = CakeJsonExtensions.DeserializeJson<JsonObject>(await _cakeContext.ReadAllTextAsync(output.CombineWithFilePath("jscpd-report.sarif")))!;
        var found = sarif["runs"]!
            .AsArray()
            .SelectMany(run => run!["results"]!.AsArray())
            .Select(result => result!["partialFingerprints"]!["jscpdCloneHash/v1"]!.GetValue<string>());

        return [.. baseline["fingerprints"]!.AsObject().Select(entry => entry.Key).Except(found, StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }
}
