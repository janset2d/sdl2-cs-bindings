using System.Collections.Immutable;
using Build.Tools.Ldd;
using Build.Tools.Readelf;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Services;

public sealed class LinuxLddScanner(ICakeContext context) : IRuntimeScanner
{
    private readonly ICakeContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ICakeLog _log = context.Log;

    public IReadOnlyList<string> ReadExports(FilePath binary) => _context.ReadElfExports(binary);

    public async Task<IReadOnlySet<FilePath>> ScanAsync(FilePath binary, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(binary);

        var settings = new LddSettings(binary);
        var dependencies = await Task.Run(() => _context.LddDependencies(settings), ct);

        var result = new HashSet<FilePath>();

        foreach (var (libName, libPath) in dependencies)
        {
            var filePath = new FilePath(libPath);

            if (_context.FileExists(filePath))
            {
                result.Add(filePath);
                _log.Verbose("Added dependency: {0} => {1}", libName, libPath);
            }
            else if (!libName.StartsWith("linux-vdso.so", StringComparison.Ordinal))
            {
                // The kernel itself supplies linux-vdso, so that one has no file.
                throw new CakeException($"'{binary.GetFilename()}' depends on '{libName}', which does not exist (ldd: {libName} => {libPath}).");
            }
        }

        if (result.Count == 0)
        {
            throw new CakeException($"ldd did not list the dependencies of '{binary.GetFilename()}'.");
        }

        _log.Verbose("LDD scan of {0} found {1} dependencies", binary.GetFilename(), result.Count);
        return result.ToImmutableHashSet();
    }
}
