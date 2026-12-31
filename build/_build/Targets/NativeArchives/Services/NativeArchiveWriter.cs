using System.Formats.Tar;
using System.IO.Compression;
using Cake.Core.IO;

namespace Build.Targets.NativeArchives.Services;

/// <summary>Writes a zip, or a compressed tar for libraries with symbolic links, which a zip loses.</summary>
internal sealed class NativeArchiveWriter(IFileSystem fileSystem)
{
    internal const string ZipExtension = ".zip";
    private const UnixFileMode Executable = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    internal sealed record Entry(string Name, byte[] Content, bool IsLibrary = false);

    internal async Task WriteAsync(FilePath path, string folder, IReadOnlyList<Entry> files, IReadOnlyDictionary<string, string> links, CancellationToken ct)
    {
        await using var stream = fileSystem.GetFile(path).Open(FileMode.Create, FileAccess.Write, FileShare.None);

        if (path.GetExtension() == ZipExtension)
        {
            await using var zip = new ZipArchive(stream, ZipArchiveMode.Create);

            foreach (var file in files)
            {
                await using var target = await zip.CreateEntry($"{folder}/{file.Name}").OpenAsync(ct);
                await target.WriteAsync(file.Content, ct);
            }

            return;
        }

        await using var gzip = new GZipStream(stream, CompressionLevel.SmallestSize);
        await using var tar = new TarWriter(gzip);

        foreach (var file in files)
        {
            using var source = new MemoryStream(file.Content);
            var entry = new PaxTarEntry(TarEntryType.RegularFile, $"{folder}/{file.Name}") { DataStream = source };
            entry.Mode = file.IsLibrary ? Executable : entry.Mode;
            await tar.WriteEntryAsync(entry, ct);
        }

        foreach (var (name, target) in links)
        {
            await tar.WriteEntryAsync(new PaxTarEntry(TarEntryType.SymbolicLink, $"{folder}/{name}") { LinkName = target, Mode = Executable }, ct);
        }
    }
}
