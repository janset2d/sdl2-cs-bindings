using System.IO.Compression;
using System.Xml.Linq;
using Build.Host.Paths;
using Build.Host.Runtime;
using Build.Validation.Conventions;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;
using NuGet.Versioning;

namespace Build.Targets.PackageConsumerSmoke.Services;

/// <summary>Only the private first wave changes. The second uses the packages exactly as produced by Pack.</summary>
internal sealed class PreviousWave(ICakeContext context, IRuntimeProfile runtime)
{
    internal const string Version = "0.0.0-prior";

    internal async Task CreateAsync(IPathService paths, DirectoryPath previous, IReadOnlyDictionary<string, string> current)
    {
        context.EnsureDirectoryExists(previous);
        var packages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (key, version) in current)
        {
            if (NuGetVersion.Parse(version) <= NuGetVersion.Parse(Version))
            {
                throw new CakeException($"{key} version {version} must follow {Version}.");
            }

            packages.Add(FamilyIdentifierConventions.ManagedPackageId(key), version);
            packages.Add(FamilyIdentifierConventions.NativePackageId(key), version);
        }

        foreach (var (id, version) in packages)
        {
            var copy = previous.CombineWithFilePath(paths.GetPackageOutputFile(id, Version).GetFilename());
            context.CopyFile(paths.GetPackageOutputFile(id, version), copy);
            await ChangeAsync(copy, packages);
        }
    }

    private async Task ChangeAsync(FilePath copy, Dictionary<string, string> packages)
    {
        await using var stream = context.FileSystem.GetFile(copy).Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Update);
        var spec = archive.Entries.Single(file => file.Name.EndsWith(".nuspec", StringComparison.Ordinal));

        await using (var xml = await spec.OpenAsync())
        {
            var document = await XDocument.LoadAsync(xml, LoadOptions.None, CancellationToken.None);
            var ns = document.Root!.Name.Namespace;
            document.Descendants(ns + "version").Single().Value = Version;

            foreach (var dependency in document.Descendants(ns + "dependency"))
            {
                var id = dependency.Attribute("id")?.Value ?? throw new InvalidDataException($"Missing dependency ID in {copy}.");

                if (packages.ContainsKey(id))
                {
                    dependency.SetAttributeValue("version", $"[{Version}]");
                }
            }

            xml.SetLength(0);
            await document.SaveAsync(xml, SaveOptions.None, CancellationToken.None);
        }

        foreach (var entry in archive.Entries.Where(file => file.FullName.StartsWith($"runtimes/{runtime.Rid}/native/", StringComparison.Ordinal)))
        {
            entry.LastWriteTime = entry.LastWriteTime.AddDays(-1);
            await using var bytes = await entry.OpenAsync();

            if (runtime.Family == RuntimeFamily.OSX)
            {
                await SignAsync(bytes, copy.GetDirectory().CombineWithFilePath(entry.Name));
            }
            else
            {
                bytes.Position = bytes.Length;
                bytes.WriteByte(1);
            }
        }
    }

    private async Task SignAsync(Stream bytes, FilePath path)
    {
        var file = context.FileSystem.GetFile(path);

        await using (var output = file.Open(FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await bytes.CopyToAsync(output);
        }

        new CodeSign(context).Sign(path);
        bytes.SetLength(0);
        await using var input = file.OpenRead();
        await input.CopyToAsync(bytes);
    }

    private sealed class CodeSign(ICakeContext cake) : Tool<ToolSettings>(cake.FileSystem, cake.Environment, cake.ProcessRunner, cake.Tools)
    {
        protected override string GetToolName() => "codesign";
        protected override IEnumerable<string> GetToolExecutableNames() => ["codesign"];

        internal void Sign(FilePath path) =>
            Run(new ToolSettings(), new ProcessArgumentBuilder().Append("-f -s - -i janset.previous").AppendQuoted(path.FullPath));
    }
}
