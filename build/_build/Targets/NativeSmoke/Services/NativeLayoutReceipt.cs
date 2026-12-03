using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Host.Cake;
using Cake.Common.IO;
using Cake.Core.IO;

namespace Build.Targets.NativeSmoke.Services;

internal static class NativeLayoutReceipt
{
    internal static async Task WriteAsync(BuildContext context, string rid, List<LibraryManifest> libraries, FilePath measurements)
    {
        var native = await context.ToJsonAsync<JsonElement>(measurements);
        var preset = context.Paths.GetNativeSmokeBuildPresetDir(rid);
        var profile = (await context.ReadAllTextAsync(preset.CombineWithFilePath("binding-layout-profile.txt"))).Split('\n', StringSplitOptions.TrimEntries);
        var commands = await context.ToJsonAsync<JsonElement>(preset.CombineWithFilePath("compile_commands.json"));
        var compile = commands.EnumerateArray().Single(row => System.IO.Path.GetFileName(row.GetProperty("file").GetString()) == "binding_layout.c");
        var librariesWithHashes = await Task.WhenAll(libraries
            .OrderBy(item => item.Name, StringComparer.Ordinal)
            .Select(async item => new
            {
                family = item.Name,
                port = item.VcpkgName,
                version = item.VcpkgVersion,
                portVersion = item.VcpkgPortVersion,
                files = (await HashPayloadAsync(context, item.Name, rid))
                    .OrderBy(file => file.Name, StringComparer.Ordinal)
                    .Select(file => new { name = file.Name, sha256 = file.Sha256 }),
            }));
        var receipt = new
        {
            schemaVersion = 1,
            commit = profile[6],
            runId = context.Environment.GetEnvironmentVariable("GITHUB_RUN_ID"),
            runAttempt = context.Environment.GetEnvironmentVariable("GITHUB_RUN_ATTEMPT"),
            rid,
            triplet = profile[3],
            compiler = new { id = profile[0], version = profile[1], path = profile[2], target = native.GetProperty("target"), flags = compile.GetProperty("command") },
            headersSha256 = profile[4],
            configurationSha256 = profile[5],
            libraries = librariesWithHashes,
            rows = native.GetProperty("rows"),
        };
        await context.WriteJsonAsync(measurements, receipt);
    }

    private static async Task<List<(string Name, string Sha256)>> HashPayloadAsync(BuildContext context, string family, string rid)
    {
        var directory = context.Paths.GetHarvestLibraryRidRuntimesDir(family, rid).Combine("native");
        var files = new List<(string Name, string Sha256)>();
        var ct = context.CancellationToken;

        foreach (var path in context.GetFiles($"{directory.FullPath}/**/*"))
        {
            await using var payload = context.FileSystem.GetFile(path).OpenRead();

            if (path.GetFilename().FullPath != "native.tar.gz")
            {
                files.Add((directory.GetRelativePath(path).FullPath, Convert.ToHexStringLower(await SHA256.HashDataAsync(payload, ct))));
                continue;
            }

            await using var archive = new TarReader(new GZipStream(payload, CompressionMode.Decompress, leaveOpen: true));

            while (await archive.GetNextEntryAsync(cancellationToken: ct) is { } entry)
            {
                if (entry.DataStream is { } data)
                {
                    files.Add((entry.Name, Convert.ToHexStringLower(await SHA256.HashDataAsync(data, ct))));
                }
            }
        }

        return files;
    }
}
