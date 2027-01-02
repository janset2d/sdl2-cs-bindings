using System.Collections.Immutable;
using Build.Tools.Nm;
using Build.Tools.Otool;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Services;

public sealed class MacOtoolScanner : IRuntimeScanner
{
    private readonly ICakeContext _context;
    private readonly ICakeLog _log;

    public MacOtoolScanner(ICakeContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _log = context.Log;
    }

    public IReadOnlyList<string> ReadExports(FilePath binary) => _context.ReadMachOExports(binary);

    public async Task<IReadOnlySet<FilePath>> ScanAsync(FilePath binary, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(binary);

        var settings = new OtoolSettings(binary);
        var dependencies = await Task.Run(() => _context.OtoolDependencies(settings), ct);

        if (dependencies.Count == 0)
        {
            throw new CakeException($"otool did not list the dependencies of '{binary.GetFilename()}'.");
        }

        var result = new HashSet<FilePath>();

        foreach (var (libName, libPath) in dependencies)
        {
            // For @rpath/@loader_path references, we need to try to resolve them
            var resolvedPath = ResolveLibraryPath(libPath, binary);

            if (resolvedPath != null && _context.FileExists(resolvedPath))
            {
                result.Add(resolvedPath);
                _log.Verbose("Added dependency: {0} => {1}", libName, resolvedPath);
            }
            else if (!libPath.StartsWith("/System/", StringComparison.Ordinal) && !libPath.StartsWith("/usr/lib/", StringComparison.Ordinal))
            {
                // macOS keeps its own libraries in a cache and not as files.
                throw new CakeException($"'{binary.GetFilename()}' depends on '{libName}', which does not exist (otool: {libPath}).");
            }
        }

        _log.Verbose("Otool scan of {0} found {1} dependencies", binary.GetFilename(), result.Count);
        return result.ToImmutableHashSet();
    }

    private FilePath? ResolveLibraryPath(string libPath, FilePath binary)
    {
        // Handle different path types:
        // Absolute paths: return as-is if they exist
        if (!libPath.StartsWith('@', StringComparison.Ordinal))
        {
            var absolutePath = new FilePath(libPath);

            if (!absolutePath.IsRelative)
            {
                return absolutePath;
            }
        }

        // @rpath: Try to resolve relative to binary's directory
        if (libPath.StartsWith("@rpath/", StringComparison.Ordinal))
        {
            var relativePath = libPath["@rpath/".Length..];
            var binaryDir = binary.GetDirectory();
            var resolvedPath = binaryDir.CombineWithFilePath(relativePath);

            if (_context.FileExists(resolvedPath))
            {
                return resolvedPath;
            }

            // Try lib subdirectory
            var libSubDir = binaryDir.Combine("../lib").CombineWithFilePath(relativePath);

            if (_context.FileExists(libSubDir))
            {
                return libSubDir;
            }
        }

        // @loader_path: Resolve relative to the binary's directory
        if (libPath.StartsWith("@loader_path/", StringComparison.Ordinal))
        {
            var relativePath = libPath["@loader_path/".Length..];
            var binaryDir = binary.GetDirectory();
            var resolvedPath = binaryDir.CombineWithFilePath(relativePath);

            if (_context.FileExists(resolvedPath))
            {
                return resolvedPath;
            }
        }

        // @executable_path: For now, treat similar to @loader_path
        if (libPath.StartsWith("@executable_path/", StringComparison.Ordinal))
        {
            var relativePath = libPath["@executable_path/".Length..];
            var binaryDir = binary.GetDirectory();
            var resolvedPath = binaryDir.CombineWithFilePath(relativePath);

            if (_context.FileExists(resolvedPath))
            {
                return resolvedPath;
            }
        }

        return null;
    }
}
