using System.IO.Compression;
using System.Text;
using Build.Data.Harvest;
using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Data.PackageFeed;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.GenerateMatrix.Models;
using Build.Targets.NativeArchives.Services;
using Build.Validation.Conventions;
using Build.Validation.Packaging;
using Cake.Common.Build;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.NativeArchives;

[TaskName("NativeArchives")]
[TaskDescription("Writes the libraries of the native packages with their original names and links, one archive for each library and system")]
public sealed class NativeArchivesTask(
    IManifestRepository manifests,
    IVersionFileRepository versionFiles,
    PackedPackageLocator packages,
    INativePackageMetadataRepository metadata) : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var versions = versionFiles.Load(context.VersionsFilePath ?? throw new CakeException("NativeArchives requires --versions-file <path>."));
        var manifest = manifests.Load();
        var selection = FamilyTopologyHelpers.ResolveFamilies(manifest, versions);
        var families = selection.IsSuccess ? selection.Value : throw new CakeException($"NativeArchives: {selection.Error}");
        var output = context.Paths.ArtifactsDir.Combine("native-archives");
        context.CleanDirectory(output);
        var writer = new NativeArchiveWriter(context.FileSystem);

        foreach (var family in families)
        {
            var library = manifest.LibraryManifests.Single(item => item.Name == family.LibraryRef);
            var package = packages.Require(FamilyIdentifierConventions.NativePackageId(family.Name), versions.RequireVersion(new PackageFamilyId(family.Name)));
            var read = await metadata.ReadFromPackageAsync(package, context.CancellationToken);
            var info = read.IsSuccess ? read.Value : throw new CakeException(read.Error.Message);
            var runtimes = info.Runtimes ?? throw new CakeException($"{package.GetFilename()} does not record its native files.");
            await using var stream = context.FileSystem.GetFile(package).OpenRead();
            await using var content = new ZipArchive(stream, ZipArchiveMode.Read);

            foreach (var (rid, fingerprint) in runtimes)
            {
                var files = await ReadFilesAsync(content, rid, fingerprint, runtimes.Keys, context.CancellationToken);
                var readme = Readme(context, library, manifest.CoreLibrary, rid, package.GetFilenameWithoutExtension(), info.BuildCommit);
                files.Add(new("README.txt", Encoding.UTF8.GetBytes(readme)));
                var file = output.CombineWithFilePath(FileName(library, rid));
                await writer.WriteAsync(file, FolderName(library, rid), files, fingerprint.Links, context.CancellationToken);
                context.Information("Wrote {0}.", file.GetFilename());
            }
        }
    }

    private static string FolderName(LibraryManifest library, string rid) => $"{library.Name}-{library.VcpkgVersion}-{rid}";

    private static string FileName(LibraryManifest library, string rid) =>
        FolderName(library, rid) + (MatrixOutput.IsDestination(rid) ? ".tar.gz" : NativeArchiveWriter.ZipExtension);

    private static async Task<List<NativeArchiveWriter.Entry>> ReadFilesAsync(
        ZipArchive package, string rid, NativeFingerprint fingerprint, IEnumerable<string> rids, CancellationToken ct)
    {
        var entries = new List<NativeArchiveWriter.Entry>();

        foreach (var file in fingerprint.Files)
        {
            // Only a forwarder has no installed name; Package refuses any other file without one.
            if (file.InstalledName is { } name)
            {
                entries.Add(new(name, await ReadAsync($"runtimes/{rid}/native/{file.PackageName}"), IsLibrary: true));
            }
        }

        foreach (var path in package.Entries.Select(entry => entry.FullName).Where(path => path.StartsWith("licenses/", StringComparison.Ordinal)))
        {
            // Consolidation writes a text that differs between systems once for each, with the system in the file name.
            var system = rids.FirstOrDefault(other => path.Contains($".{other}", StringComparison.Ordinal));

            if (system is null || system == rid)
            {
                entries.Add(new(path.Replace($".{rid}", string.Empty, StringComparison.Ordinal), await ReadAsync(path)));
            }
        }

        entries.Add(new("licenses/LICENSE.janset", await ReadAsync("LICENSE")));
        return entries;

        async Task<byte[]> ReadAsync(string path)
        {
            var entry = package.GetEntry(path) ?? throw new CakeException($"The native package has no {path}.");
            await using var source = await entry.OpenAsync(ct);
            using var bytes = new MemoryStream();
            await source.CopyToAsync(bytes, ct);
            return bytes.ToArray();
        }
    }

    private static string Readme(BuildContext context, LibraryManifest library, LibraryManifest core, string rid, FilePath package, string commit)
    {
        var workflow = context.GitHubActions().Environment.Workflow;
        var run = context.GitHubActions().IsRunningOnGitHubActions ? $"{workflow.ServerUrl}/{workflow.Repository}/actions/runs/{workflow.RunId}" : "Local build";
        var needs = library.IsCoreLib ? string.Empty : $"""

            It needs {core.Name}, which is an archive of its own here: {FileName(core, rid)}. Unpack both and put their libraries,
            with any links, into one folder. Keep the licenses of both.

            """;

        return $"""
            {library.Name} {library.VcpkgVersion} for {rid}

            The native library of the NuGet package {package}, for programs outside of .NET. No support of its own.
            {needs}
            The licenses of everything inside are in the folder licenses.
            What we changed against the original releases: https://github.com/janset2d/sdl2-cs-bindings/blob/{commit}/docs/architecture/native-build.md#repairs-that-we-carry

            Commit {commit}
            {run}

            """;
    }
}
