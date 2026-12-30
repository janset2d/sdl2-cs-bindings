using Build.Data.Harvest;
using Build.Host.Paths;
using Build.Targets.Harvest.Models;
using Build.Tools.Vcpkg;
using Cake.Common.Security;
using Cake.Core;
using Cake.Core.IO;
using Cake.Git;

namespace Build.Targets.Harvest.Services;

public sealed class NativeFingerprintBuilder(ICakeContext context, IPathService paths, VcpkgAbiReader reader, Func<string>? resolveCommit = null)
{
    internal async Task<NativeFingerprint> CaptureAsync(BinaryClosure closure, DeploymentStatistics statistics, CancellationToken ct)
    {
        if (closure.Port is not { Version.Length: > 0 } port)
        {
            throw new InvalidDataException($"Missing installed port or version for {statistics.LibraryName}.");
        }

        var inputs = await reader.ReadAsync(port, ct);
        var commit = (resolveCommit is null ? context.GitLogTip(paths.RepoRoot)?.Sha : resolveCommit())
            ?? throw new InvalidDataException($"Missing source commit for {port.PackageName}.");
        ct.ThrowIfCancellationRequested();
        var files = statistics.PrimaryFiles
            .Select(file => Describe(file.FilePath, file.InstalledName, "library"))
            .Concat(statistics.RuntimeFiles.Select(file => Describe(file.FilePath, file.InstalledName, "dependency")))
            .ToList();

        if (statistics.Forwarder is { } name)
        {
            files.Add(Describe(statistics.PrimaryFiles[0].FilePath.GetDirectory().CombineWithFilePath(name), null, "forwarder"));
        }

        // LinkTarget records each hop. Resolving the final target would lose the intermediate aliases.
        ct.ThrowIfCancellationRequested();
        var links = closure.PrimaryFiles
            .Select(path => context.FileSystem.GetFile(new FilePath(path)))
            .Where(file => file.Attributes.HasFlag(FileAttributes.ReparsePoint))
            .ToDictionary(file => file.Path.GetFilename().FullPath,
                file => new FileInfo(file.Path.FullPath).LinkTarget ?? throw new InvalidDataException($"Missing link target for {file.Path}."), StringComparer.Ordinal);
        return new NativeFingerprint(port.Triplet, port.Version, port.PortVersion, inputs.Abi, inputs.Features, inputs.Dependencies,
            inputs.Compiler, inputs.CompilerVersion, commit, files, links);
    }

    private NativeFile Describe(FilePath path, string? installed, string role) =>
        new(installed, path.GetFilename().FullPath, role, context.CalculateFileHash(path, HashAlgorithm.SHA512).ToHex().ToLowerInvariant());
}
