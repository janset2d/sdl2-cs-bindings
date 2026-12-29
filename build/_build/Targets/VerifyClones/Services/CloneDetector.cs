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
        var copy = scope.IsGated && !updateBaseline ? output.CombineWithFilePath("baseline.json") : null;
        var settings = new JscpdSettings(Script, _folder.CombineWithFilePath(scope.Name + ".json"), output)
        {
            ToolTimeout = ScopeTimeout,
            UpdateBaseline = updateBaseline,
            BaselineCopy = copy,
        };
        var reportFile = output.CombineWithFilePath("jscpd-report.json");
        var sarifFile = output.CombineWithFilePath("jscpd-report.sarif");

        // A linked directory redirects both cleanup and the baseline copy. Cake exposes attributes through IFile even for a directory path.
        var linked = new[] { _reports.GetParent(), _reports, output }
            .FirstOrDefault(dir => _cakeContext.DirectoryExists(dir) && _cakeContext.FileSystem.GetFile(dir.FullPath).Attributes.HasFlag(FileAttributes.ReparsePoint));

        if (linked is not null)
        {
            throw new CakeException($"Refusing to write clone reports through linked directory '{linked.FullPath}'.");
        }

        // Reports of an earlier run must not speak for this one.
        foreach (var earlier in new[] { reportFile, sarifFile, copy }.OfType<FilePath>().Where(_cakeContext.FileExists))
        {
            _cakeContext.DeleteFile(earlier);
        }

        JsonObject? baseline = null;

        if (copy is not null)
        {
            var source = _folder.CombineWithFilePath(scope.Name + ".baseline.json");
            baseline = await ReadBaselineAsync(source);
            _cakeContext.EnsureDirectoryExists(output);
            _cakeContext.FileSystem.GetFile(source).Copy(copy, overwrite: false);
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
            baseline is not null && copy is not null ? await FindStaleFingerprintsAsync(baseline, copy) : []);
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

    private async Task<JsonObject> ReadBaselineAsync(FilePath path)
    {
        var baseline = await _cakeContext.ToJsonAsync<JsonObject>(path);
        return baseline["version"]?.GetValue<int>() == 2 ? Field(baseline, "fingerprints").AsObject()
            : throw new CakeException($"Expected a version 2 clone baseline at {path.FullPath}.");
    }

    /// <summary>jscpd writes token fingerprints to the baseline copy. SARIF still identifies whole lines.</summary>
    private async Task<IReadOnlyList<string>> FindStaleFingerprintsAsync(JsonObject baseline, FilePath copy)
    {
        var found = await ReadBaselineAsync(copy);

        return
        [
            .. baseline
                .Where(entry => (found[entry.Key]?.GetValue<ulong>() ?? 0) < entry.Value?.GetValue<ulong>())
                .Select(entry => entry.Key)
                .Order(StringComparer.Ordinal),
        ];
    }

    private static JsonNode Field(JsonNode? node, string path) =>
        path.Split('.').Aggregate(node, (parent, name) => parent?[name]) ?? throw new CakeException($"A report of jscpd has no '{path}'.");
}
