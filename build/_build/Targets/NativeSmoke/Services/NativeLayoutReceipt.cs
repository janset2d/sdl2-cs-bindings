using System.Security.Cryptography;
using System.Text.Json;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Runtime;
using Build.Targets.Harvest.Models;
using Build.Targets.Harvest.Services;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.NativeSmoke.Services;

internal static class NativeLayoutReceipt
{
    /// <summary>
    /// The harness links the installed libraries and headers. They must be the ones that vcpkg recorded, and the
    /// harvested copy must be complete and have the same bytes; otherwise the package would ship something else.
    /// </summary>
    internal static Task VerifyLibrariesAsync(BuildContext context, IReadOnlyList<LibraryManifest> libraries) =>
        Task.WhenAll(libraries.Select(library => VerifyInstalledPackageAsync(context, library)));

    internal static async Task WriteAsync(BuildContext context, string rid, FilePath measurements)
    {
        var native = await context.ToJsonAsync<JsonElement>(measurements);
        var preset = context.Paths.GetNativeSmokeBuildPresetDir(rid);
        var profile = (await context.ReadAllTextAsync(preset.CombineWithFilePath("binding-layout-profile.txt"))).Split('\n', StringSplitOptions.TrimEntries);
        var commands = await context.ToJsonAsync<JsonElement>(preset.CombineWithFilePath("compile_commands.json"));
        var compile = commands.EnumerateArray().Single(row => System.IO.Path.GetFileName(row.GetProperty("file").GetString()) == "binding_layout.c");
        var receipt = new
        {
            schemaVersion = 2,
            commit = profile[4],
            producerMatchesCommit = bool.Parse(profile[5]),
            rid,
            compiler = new
            {
                id = profile[0],
                version = profile[1],
                path = profile[2],
                target = native.GetProperty("target"),
                measurementCommand = compile.GetProperty("command"),
            },
            headersSha256 = profile[3],
            rows = native.GetProperty("rows"),
        };
        await context.WriteJsonAsync(measurements, receipt);
    }

    private static async Task VerifyInstalledPackageAsync(BuildContext context, LibraryManifest library)
    {
        var rid = context.Runtime.Rid;
        var triplet = context.Runtime.Triplet;
        var root = context.Paths.GetVcpkgInstalledTripletDir(triplet);
        var infoDir = context.Paths.GetVcpkgInstalledDir.Combine("vcpkg/info");
        var list = context.GetFiles($"{infoDir.FullPath}/{library.VcpkgName}_*_{triplet}.list").Single();
        var owned = (await context.ReadAllTextAsync(list)).Split('\n', StringSplitOptions.TrimEntries);
        var bin = context.Runtime.Family == RuntimeFamily.Windows ? "bin" : "lib";
        var status = await context.ToJsonAsync<RidHarvestStatus>(context.Paths.GetHarvestLibraryRidStatusFile(library.Name, rid));
        var directory = context.Paths.GetHarvestLibraryRidRuntimesDir(library.Name, rid).Combine("native");
        var entries = context.GetFiles($"{directory.FullPath}/**/*");
        var patterns = library.PrimaryBinaries.Single(item => item.Os.Equals(context.Runtime.Family.ToString(), StringComparison.OrdinalIgnoreCase)).Patterns;

        if (!status.Success || status.LibraryName != library.Name || status.Rid != rid || status.Triplet != triplet ||
            status.Statistics is not { PrimaryFilesCount: > 0 } statistics ||
            statistics.InstalledFiles.Count != statistics.PrimaryFilesCount + statistics.RuntimeFilesCount ||
            entries.Count != statistics.InstalledFiles.Count + (statistics.Forwarder is null ? 0 : 1) ||
            entries.Any(path => context.FileSystem.GetFile(path).Attributes.HasFlag(FileAttributes.ReparsePoint)) ||
            statistics.InstalledFiles.Values.Any(name => !owned.Contains($"{triplet}/{bin}/{name}", StringComparer.Ordinal)) ||
            !statistics.InstalledFiles.Values.Any(name => patterns.Any(pattern => BinaryClosureWalker.MatchesPattern(name, pattern))))
        {
            throw new CakeException($"Incomplete harvest closure for '{library.Name}' on '{rid}'.");
        }

        if (statistics.Forwarder is { } forwarder)
        {
            var (real, _) = statistics.InstalledFiles.Single(file => patterns.Any(pattern => BinaryClosureWalker.MatchesPattern(file.Value, pattern)));
            new ForwardingLibraryAction(directory.CombineWithFilePath(real), directory.CombineWithFilePath(forwarder), rid).Verify(context);
        }

        var spdxPath = context.Paths.GetVcpkgPackageShareDir(triplet, library.VcpkgName).CombineWithFilePath("vcpkg.spdx.json");
        Dictionary<string, string?>? hashes = null;

        if (context.FileExists(spdxPath))
        {
            var spdx = await context.ToJsonAsync<JsonElement>(spdxPath);
            hashes = spdx
                .GetProperty("files")
                .EnumerateArray()
                .ToDictionary(file => file.GetProperty("fileName").GetString()!, file =>
                {
                    var checksum = file.GetProperty("checksums").EnumerateArray().Single(hash => hash.GetProperty("algorithm").GetString() == "SHA256");
                    return checksum.GetProperty("checksumValue").GetString();
                }, StringComparer.Ordinal);
        }

        foreach (var (output, name) in statistics.InstalledFiles)
        {
            var sha256 = await HashFileAsync(context, directory.CombineWithFilePath(output));
            var relative = $"{bin}/{name}";
            var installedHash = await HashFileAsync(context, root.CombineWithFilePath(relative));

            if (installedHash != sha256)
            {
                throw new CakeException($"{name}: harvested SHA-256 {sha256}, installed SHA-256 {installedHash}.");
            }

            CheckSpdx(hashes, relative, installedHash);
        }

        foreach (var entry in owned.Where(entry => entry.StartsWith($"{triplet}/include/SDL2/", StringComparison.Ordinal) && entry.EndsWith(".h", StringComparison.Ordinal)))
        {
            var relative = entry[(triplet.Length + 1)..];
            CheckSpdx(hashes, relative, await HashFileAsync(context, root.CombineWithFilePath(relative)));
        }
    }

    private static void CheckSpdx(Dictionary<string, string?>? hashes, string path, string installedHash)
    {
        if (hashes is not null && (!hashes.TryGetValue($"./{path}", out var expected) ||
            !string.Equals(installedHash, expected, StringComparison.OrdinalIgnoreCase)))
        {
            throw new CakeException($"{path}: vcpkg SPDX SHA-256 {expected ?? "missing"}, installed SHA-256 {installedHash}.");
        }
    }

    private static async Task<string> HashFileAsync(BuildContext context, FilePath path)
    {
        if (!context.FileExists(path))
        {
            throw new CakeException($"Installed input is missing: '{path.FullPath}'.");
        }

        await using var stream = context.FileSystem.GetFile(path).OpenRead();
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, context.CancellationToken));
    }
}
