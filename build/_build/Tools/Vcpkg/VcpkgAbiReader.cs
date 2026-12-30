using System.Security.Cryptography;
using Build.Host.Paths;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Tools.Vcpkg;

public sealed class VcpkgAbiReader(ICakeContext context, IPathService paths)
{
    internal sealed record Inputs(string Abi, string[] Features, Dictionary<string, string> Dependencies, string Compiler, string CompilerVersion);

    internal async Task<Inputs> ReadAsync(VcpkgPackageInfo port, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var path = paths.GetVcpkgPackageShareDir(port.Triplet, port.PackageName).CombineWithFilePath("vcpkg_abi_info.txt");
        await using var stream = context.FileSystem.GetFile(path).OpenRead();
        var abi = Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, ct));

        if (abi != port.Abi)
        {
            throw new InvalidDataException($"Mismatched package ABI for {port.PackageName}:{port.Triplet}.");
        }

        stream.Position = 0;
        using var reader = new StreamReader(stream);
        var lines = (await reader.ReadToEndAsync(ct)).Split('\n', StringSplitOptions.TrimEntries);
        string Field(string key) => lines.SingleOrDefault(line => line.StartsWith(key + " ", StringComparison.Ordinal))?[(key.Length + 1)..]
            ?? throw new InvalidDataException($"Missing {key} in the ABI record for {port.PackageName}:{port.Triplet}.");

        // The hashed record includes core even when x-package-info omits the features array.
        var features = Field("features").Split(';');
        var dependencies = port.DeclaredDependencies.ToDictionary(key => key, key => Field(key.Split(':')[0]), StringComparer.Ordinal);
        var tripletAbi = Field("triplet_abi");
        DirectoryPath[] roots = [paths.VcpkgRoot.Combine("buildtrees"), paths.GetVcpkgInstalledDir.Combine("vcpkg/blds")];

        ct.ThrowIfCancellationRequested();

        foreach (var file in roots.Select(root => root.CombineWithFilePath($"detect_compiler/stdout-{port.Triplet}.log")).Where(context.FileExists))
        {
            await using var logStream = context.FileSystem.GetFile(file).OpenRead();
            using var logReader = new StreamReader(logStream);
            var log = (await logReader.ReadToEndAsync(ct)).Split('\n', StringSplitOptions.TrimEntries);
            ct.ThrowIfCancellationRequested();
            string? Marker(string key) => log.SingleOrDefault(line => line.StartsWith(key, StringComparison.Ordinal))?[key.Length..];

            if (Marker("#COMPILER_HASH#") is { Length: 40 } hash && tripletAbi.EndsWith("-" + hash, StringComparison.Ordinal) &&
                Marker("#COMPILER_C_ID#") is { Length: > 0 } name && Marker("#COMPILER_C_VERSION#") is { Length: > 0 } version)
            {
                return new Inputs(abi, features, dependencies, name, version);
            }
        }

        throw new InvalidDataException($"No matching vcpkg compiler record for {port.PackageName}:{port.Triplet}.");
    }
}
