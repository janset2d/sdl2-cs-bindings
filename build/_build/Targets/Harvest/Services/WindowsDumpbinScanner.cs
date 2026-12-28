using System.Collections.Immutable;
using Build.Host.Runtime;
using Build.Tools.Dumpbin;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Services;

public sealed class WindowsDumpbinScanner(ICakeContext context, IRuntimeProfile profile) : IRuntimeScanner
{
    private const string StartMarker = "Image has the following dependencies:";

    private readonly ICakeContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IRuntimeProfile _profile = profile ?? throw new ArgumentNullException(nameof(profile));

    public async Task<IReadOnlySet<FilePath>> ScanAsync(FilePath binary, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(binary);

        var dumpbinSettings = new DumpbinDependentsSettings(binary.FullPath)
        {
            ToolPath = _context.Tools.Resolve("dumpbin.exe"),
            SetupProcessSettings = settings =>
            {
                settings.RedirectStandardOutput = true;
                settings.RedirectStandardError = true;
            },
        };

        var rawOutput = await Task.Run(() => _context.DumpbinDependents(dumpbinSettings) ?? string.Empty, ct);

        if (!rawOutput.Contains(StartMarker, StringComparison.OrdinalIgnoreCase))
        {
            throw new CakeException($"dumpbin did not list the dependencies of '{binary.GetFilename()}'.");
        }

        var dependentDllNames = ExtractDependentDlls(rawOutput.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries));

        var dependentPaths = new HashSet<FilePath>();
        var binaryDirectory = binary.GetDirectory();

        foreach (var depDllName in dependentDllNames)
        {
            var depDllPath = binaryDirectory.CombineWithFilePath(depDllName);

            if (_context.FileSystem.GetFile(depDllPath).Exists)
            {
                dependentPaths.Add(depDllPath);
            }
            else if (!_profile.IsSystemFile(depDllName))
            {
                throw new CakeException($"'{binary.GetFilename()}' depends on '{depDllName}', which is no system library and does not exist at '{depDllPath}'.");
            }
            else
            {
                _context.Log.Write(
                    Verbosity.Verbose,
                    LogLevel.Verbose,
                    "Runtime dependency \"{0}\" listed by dumpbin for \"{1}\" not found at \"{2}\".",
                    depDllName,
                    binary.GetFilename(),
                    depDllPath);
            }
        }

        return dependentPaths.ToImmutableHashSet();
    }

    private static IReadOnlyList<string> ExtractDependentDlls(IEnumerable<string> lines)
    {
        const string endMarker = "Summary";
        const string dllSuffix = ".dll";

        return
        [
            .. lines
                .SkipWhile(line => !line.Contains(StartMarker, StringComparison.OrdinalIgnoreCase))
                .Skip(1) // Skip the marker line itself
                .TakeWhile(line => !line.Contains(endMarker, StringComparison.OrdinalIgnoreCase))
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line) && line.EndsWith(dllSuffix, StringComparison.OrdinalIgnoreCase)),
        ];
    }
}
