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
            throw new CakeException("An ignore pattern of the clone detector hides nothing, or too much. The output above names it.");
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
        var sarifFile = output.CombineWithFilePath("jscpd-report.sarif");

        // Reports of an earlier run must not speak for this one.
        foreach (var earlier in new[] { reportFile, sarifFile }.Where(_cakeContext.FileExists))
        {
            _cakeContext.DeleteFile(earlier);
        }

        var exitCode = Detect(scope, settings);

        if (!_cakeContext.FileExists(reportFile) || !_cakeContext.FileExists(sarifFile))
        {
            throw new CakeException(string.Create(CultureInfo.InvariantCulture, $"jscpd wrote no report for '{scope.Name}' (exit code {exitCode})."));
        }

        var report = await _cakeContext.ToJsonAsync<JsonObject>(reportFile);

        return new CloneScopeResult(
            scope,
            exitCode,
            Field(report, "statistics.total.clones").GetValue<int>(),
            Field(report, "statistics.total.percentage").GetValue<double>(),
            [.. Field(report, "duplicates").AsArray().Where(clone => Field(clone, "isNew").GetValue<bool>()).Select(Describe)],
            scope.IsGated && !updateBaseline ? await FindStaleFingerprintsAsync(scope, sarifFile) : []);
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

    private static string Describe(JsonNode? clone) => string.Create(CultureInfo.InvariantCulture,
        $"{Field(clone, "tokens").GetValue<int>()} tokens: {Place(Field(clone, "firstFile"))} <-> {Place(Field(clone, "secondFile"))}");

    private static string Place(JsonNode fragment) => string.Create(CultureInfo.InvariantCulture,
        $"{Field(fragment, "name").GetValue<string>().Replace('\\', '/')}:{Field(fragment, "start").GetValue<int>()}-{Field(fragment, "end").GetValue<int>()}");

    /// <summary>The SARIF report of the same run carries the detector's own fingerprints. A baseline entry is stale when the code holds fewer copies than it allows.</summary>
    private async Task<IReadOnlyList<string>> FindStaleFingerprintsAsync(CloneScope scope, FilePath sarifFile)
    {
        var baseline = await _cakeContext.ToJsonAsync<JsonObject>(_folder.CombineWithFilePath(scope.Name + ".baseline.json"));
        var sarif = CakeJsonExtensions.DeserializeJson<JsonObject>(await _cakeContext.ReadAllTextAsync(sarifFile));
        var found = Field(sarif, "runs")
            .AsArray()
            .SelectMany(run => Field(run, "results").AsArray())
            .CountBy(result => Field(result, "partialFingerprints.jscpdCloneHash/v1").GetValue<string>(), StringComparer.Ordinal)
            .ToDictionary(StringComparer.Ordinal);

        return
        [
            .. Field(baseline, "fingerprints")
                .AsObject()
                .Where(entry => found.GetValueOrDefault(entry.Key) < entry.Value?.GetValue<int>())
                .Select(entry => entry.Key)
                .Order(StringComparer.Ordinal),
        ];
    }

    private static JsonNode Field(JsonNode? node, string path) =>
        path.Split('.').Aggregate(node, (parent, name) => parent?[name]) ?? throw new CakeException($"A report of jscpd has no '{path}'.");
}
