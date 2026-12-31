using System.Security.Cryptography;
using Build.Data.Harvest;
using Build.Host.Paths;
using Build.Targets.Harvest.Models;
using Build.Tools.Git;
using Build.Tools.Vcpkg;
using Cake.Core;
using Cake.Core.IO;
using Cake.Git;

namespace Build.Targets.Harvest.Services;

public sealed class NativeFingerprintBuilder(ICakeContext context, IPathService paths, VcpkgAbiReader reader, Func<string>? resolveCommit = null, Func<bool>? readStatus = null)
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
        var changed = GitCheckout.HasChanges(context, paths.RepoRoot, readStatus);
        var files = new List<NativeFile>();

        foreach (var file in statistics.PrimaryFiles)
        {
            files.Add(await DescribeAsync(file.FilePath, file.InstalledName, "library", ct));
        }

        foreach (var file in statistics.RuntimeFiles)
        {
            files.Add(await DescribeAsync(file.FilePath, file.InstalledName, "dependency", ct));
        }

        if (statistics.Forwarder is { } name)
        {
            var path = statistics.PrimaryFiles[0].FilePath.GetDirectory().CombineWithFilePath(name);
            files.Add(await DescribeAsync(path, null, "forwarder", ct));
        }

        // LinkTarget records each hop. Resolving the final target would lose the intermediate aliases.
        ct.ThrowIfCancellationRequested();
        var links = closure.PrimaryFiles
            .Select(path => context.FileSystem.GetFile(new FilePath(path)))
            .Where(file => file.Attributes.HasFlag(FileAttributes.ReparsePoint))
            .ToDictionary(file => file.Path.GetFilename().FullPath,
                file => new FileInfo(file.Path.FullPath).LinkTarget ?? throw new InvalidDataException($"Missing link target for {file.Path}."), StringComparer.Ordinal);
        return new NativeFingerprint(port.Triplet, port.Version, port.PortVersion, inputs.Abi, inputs.Features, inputs.Dependencies,
            inputs.Compiler, inputs.CompilerVersion, commit, changed, files, links);
    }

    private async Task<NativeFile> DescribeAsync(FilePath path, string? installed, string role, CancellationToken ct)
    {
        await using var stream = context.FileSystem.GetFile(path).OpenRead();
        var hash = await SHA512.HashDataAsync(stream, ct);
        return new NativeFile(installed, path.GetFilename().FullPath, role, Convert.ToHexStringLower(hash));
    }
}
