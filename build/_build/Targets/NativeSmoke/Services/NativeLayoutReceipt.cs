using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Runtime;
using Build.Targets.Harvest.Services;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.NativeSmoke.Services;

internal static class NativeLayoutReceipt
{
    internal static Task<object[]> ReadLibrariesAsync(BuildContext context, List<LibraryManifest> libraries) =>
        Task.WhenAll(libraries.OrderBy(library => library.Name, StringComparer.Ordinal).Select(library => ReadInstalledPackageAsync(context, library)));

    internal static async Task WriteAsync(BuildContext context, string rid, object[] libraries, FilePath measurements)
    {
        var native = await context.ToJsonAsync<JsonElement>(measurements);
        var preset = context.Paths.GetNativeSmokeBuildPresetDir(rid);
        var profile = (await context.ReadAllTextAsync(preset.CombineWithFilePath("binding-layout-profile.txt"))).Split('\n', StringSplitOptions.TrimEntries);
        var commands = await context.ToJsonAsync<JsonElement>(preset.CombineWithFilePath("compile_commands.json"));
        var compile = commands.EnumerateArray().Single(row => System.IO.Path.GetFileName(row.GetProperty("file").GetString()) == "binding_layout.c");
        var receipt = new
        {
            schemaVersion = 2,
            commit = profile[6],
            producerSourcesSha256 = profile[7],
            producerMatchesCommit = bool.Parse(profile[8]),
            runId = context.Environment.GetEnvironmentVariable("GITHUB_RUN_ID"),
            runAttempt = context.Environment.GetEnvironmentVariable("GITHUB_RUN_ATTEMPT"),
            rid,
            triplet = profile[3],
            compiler = new
            {
                id = profile[0],
                version = profile[1],
                path = profile[2],
                target = native.GetProperty("target"),
                measurementCommand = compile.GetProperty("command"),
            },
            headersSha256 = profile[4],
            configurationSha256 = profile[5],
            libraries,
            rows = native.GetProperty("rows"),
        };
        await context.WriteJsonAsync(measurements, receipt);
    }

    private static async Task<object> ReadInstalledPackageAsync(BuildContext context, LibraryManifest library)
    {
        var rid = context.Runtime.Rid;
        var triplet = context.Runtime.Triplet;
        var root = context.Paths.GetVcpkgInstalledTripletDir(triplet);
        var share = context.Paths.GetVcpkgPackageShareDir(triplet, library.VcpkgName);
        var infoDir = context.Paths.GetVcpkgInstalledDir.Combine("vcpkg/info");
        var list = context.GetFiles($"{infoDir.FullPath}/{library.VcpkgName}_*_{triplet}.list").Single();
        var owned = (await context.ReadAllTextAsync(list)).Split('\n', StringSplitOptions.TrimEntries);
        var bin = context.Runtime.Family == RuntimeFamily.Windows ? "bin" : "lib";
        var status = await context.ToJsonAsync<RidHarvestStatus>(context.Paths.GetHarvestLibraryRidStatusFile(library.Name, rid));
        var entries = new HashSet<string>(StringComparer.Ordinal);
        var files = await HashPayloadAsync(context, library.Name, rid, entries);
        var patterns = library.PrimaryBinaries.Single(item => item.Os.Equals(context.Runtime.Family.ToString(), StringComparison.OrdinalIgnoreCase)).Patterns;

        if (!status.Success || status.LibraryName != library.Name || status.Rid != rid || status.Triplet != triplet ||
            status.Statistics is not { PrimaryFilesCount: > 0 } statistics ||
            entries.Count != statistics.PrimaryFilesCount + statistics.RuntimeFilesCount ||
            entries.Any(name => !owned.Contains($"{triplet}/{bin}/{name}", StringComparer.Ordinal)) ||
            !files.Any(file => patterns.Any(pattern => BinaryClosureWalker.MatchesPattern(file.Name, pattern))))
        {
            throw new CakeException($"Incomplete harvest closure for '{library.Name}' on '{rid}'.");
        }

        var abiFile = share.CombineWithFilePath("vcpkg_abi_info.txt");
        var abi = (await context.ReadAllTextAsync(abiFile)).Split('\n', StringSplitOptions.TrimEntries);
        var builtTriplet = abi.Single(line => line.StartsWith("triplet ", StringComparison.Ordinal))["triplet ".Length..];
        var tripletAbi = abi.Single(line => line.StartsWith("triplet_abi ", StringComparison.Ordinal))["triplet_abi ".Length..];
        var spdxPath = share.CombineWithFilePath("vcpkg.spdx.json");
        var spdx = context.FileExists(spdxPath) ? await context.ToJsonAsync<JsonElement>(spdxPath) : default;
        var spdxVerified = spdx.ValueKind != JsonValueKind.Undefined;
        var version = list.GetFilename().FullPath[(library.VcpkgName.Length + 1)..^(triplet.Length + ".list".Length + 1)];
        Dictionary<string, string?>? hashes = null;

        if (spdxVerified)
        {
            var package = spdx.GetProperty("packages").EnumerateArray().Single(item => item.GetProperty("name").GetString() == library.VcpkgName);
            version = package.GetProperty("versionInfo").GetString();
            hashes = spdx
                .GetProperty("files")
                .EnumerateArray()
                .ToDictionary(file => file.GetProperty("fileName").GetString()!, file =>
                {
                    var checksum = file.GetProperty("checksums").EnumerateArray().Single(hash => hash.GetProperty("algorithm").GetString() == "SHA256");
                    return checksum.GetProperty("checksumValue").GetString();
                }, StringComparer.Ordinal);
        }

        foreach (var (name, sha256) in files)
        {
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

        return new
        {
            family = library.Name,
            port = library.VcpkgName,
            version = library.VcpkgVersion,
            portVersion = library.VcpkgPortVersion,
            installedPackage = new { abiInfoSha256 = await HashFileAsync(context, abiFile), triplet = builtTriplet, tripletAbi, version, spdxVerified },
            files = files.OrderBy(file => file.Name, StringComparer.Ordinal).Select(file => new { name = file.Name, sha256 = file.Sha256 }),
        };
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

    private static async Task<List<(string Name, string Sha256)>> HashPayloadAsync(
        BuildContext context, string family, string rid, HashSet<string> entries)
    {
        var directory = context.Paths.GetHarvestLibraryRidRuntimesDir(family, rid).Combine("native");
        var files = new List<(string Name, string Sha256)>();
        var ct = context.CancellationToken;

        foreach (var path in context.GetFiles($"{directory.FullPath}/**/*"))
        {
            await using var payload = context.FileSystem.GetFile(path).OpenRead();

            if (path.GetFilename().FullPath != "native.tar.gz")
            {
                entries.Add(directory.GetRelativePath(path).FullPath);
                files.Add((directory.GetRelativePath(path).FullPath, Convert.ToHexStringLower(await SHA256.HashDataAsync(payload, ct))));
                continue;
            }

            await using var archive = new TarReader(new GZipStream(payload, CompressionMode.Decompress, leaveOpen: true));

            while (await archive.GetNextEntryAsync(cancellationToken: ct) is { } entry)
            {
                if (!entries.Add(entry.Name))
                {
                    throw new CakeException($"Duplicate harvest closure entry '{entry.Name}' for '{family}'.");
                }

                if (entry.DataStream is { } data)
                {
                    files.Add((entry.Name, Convert.ToHexStringLower(await SHA256.HashDataAsync(data, ct))));
                }
            }
        }

        return files;
    }
}
