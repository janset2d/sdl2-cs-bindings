using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Host.Runtime;
using Build.Targets.Harvest.Services;
using Build.Tools.Dumpbin;
using Build.Tools.Ldd;
using Build.Tools.Otool;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.InspectHarvestedDependencies.Services;

public sealed class HarvestPayloadInspector(ICakeContext cakeContext, ICakeLog log, IPathService pathService)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly ICakeLog _log = log ?? throw new ArgumentNullException(nameof(log));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));

    public async Task InspectAsync(LibraryManifest library, IRuntimeProfile runtime)
    {
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(runtime);
        var rid = runtime.Rid;

        var harvestNativeDir = _pathService.GetHarvestLibraryRidRuntimesDir(library.Name, rid).Combine("native");

        if (!_cakeContext.DirectoryExists(harvestNativeDir))
        {
            throw new CakeException(
                $"Inspect precondition failed: '{harvestNativeDir.FullPath}' missing for library '{library.Name}'. " +
                $"Run '--target Harvest --rid {rid}' first.");
        }

        var patterns = library.PrimaryBinaries.SingleOrDefault(p => p.Os.Equals(runtime.Family.ToString(), StringComparison.OrdinalIgnoreCase))?.Patterns
            ?? throw new CakeException($"Library '{library.Name}' has no primary_binaries entry for OS '{runtime.Family}'.");
        IReadOnlyDictionary<string, string>? installedFiles = null;

        if (runtime.Family != RuntimeFamily.Windows)
        {
            var status = await _cakeContext.ToJsonAsync<RidHarvestStatus>(_pathService.GetHarvestLibraryRidStatusFile(library.Name, rid));

            if (!status.Success || status.LibraryName != library.Name || status.Rid != rid || status.Triplet != runtime.Triplet ||
                status.Statistics?.InstalledFiles is not { } files)
            {
                throw new CakeException($"Invalid harvest receipt for '{library.Name}' on '{rid}'.");
            }

            // Unix may rename a library. Its installed name matches the manifest; the forwarder has no installed file.
            installedFiles = files;
        }

        bool IsPrimary(FilePath file)
        {
            var name = file.GetFilename().FullPath;
            var installed = installedFiles is null ? name : installedFiles.GetValueOrDefault(name);
            return installed is not null && patterns.Any(pattern => BinaryClosureWalker.MatchesPattern(installed, pattern));
        }

        var candidates = _cakeContext.GetFiles($"{harvestNativeDir}/*").Where(IsPrimary).ToArray();

        if (candidates.Length != 1)
        {
            var reason = candidates.Length == 0 ? "no primary binary matched" : "multiple primary binaries matched";
            throw new CakeException($"Inspect failed: {reason} [{string.Join(", ", patterns)}] under '{harvestNativeDir}'.");
        }

        var primary = candidates[0];
        _log.Information("[{0}] Primary binary resolved: {1}", library.Name, primary.FullPath);
        InvokePlatformScanner(library.Name, runtime.Family, primary);
    }

    private void InvokePlatformScanner(string libraryName, RuntimeFamily platform, FilePath primary)
    {
        switch (platform)
        {
            case RuntimeFamily.Windows:
                {
                    var output = _cakeContext.DumpbinDependents(new DumpbinDependentsSettings(primary.FullPath));
                    _log.Information("[{0}] dumpbin /dependents:{1}{2}", libraryName, Environment.NewLine, output ?? "(no output)");
                    break;
                }

            case RuntimeFamily.Linux:
                {
                    var deps = _cakeContext.LddDependencies(new LddSettings(primary));
                    LogDependencyMap(libraryName, "ldd", deps);
                    break;
                }

            case RuntimeFamily.OSX:
                {
                    var deps = _cakeContext.OtoolDependencies(new OtoolSettings(primary));
                    LogDependencyMap(libraryName, "otool -L", deps);
                    break;
                }

            default:
                throw new CakeException($"Inspect scanner dispatch does not cover platform '{platform}' (library '{libraryName}').");
        }

        void LogDependencyMap(string libName, string scanner, IReadOnlyDictionary<string, string> deps)
        {
            if (deps.Count == 0)
            {
                _log.Warning("[{0}] {1}: no dependencies reported.", libName, scanner);
                return;
            }

            _log.Information("[{0}] {1} ({2} deps):", libName, scanner, deps.Count);

            foreach (var (soname, resolved) in deps.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            {
                _log.Information("    {0} => {1}", soname, resolved);
            }
        }
    }
}
