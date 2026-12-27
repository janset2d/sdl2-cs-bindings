using System.Formats.Tar;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Build.Host;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.VerifyGlibcFloor;

/// <summary>
/// Reads the harvested archives of one Linux RID, the files that the packages carry. A library names each glibc
/// version that it needs in its string table, so the newest name in the file is the oldest system it loads on.
/// Only the release run calls this: a local harvest binds to the glibc of the developer's machine.
/// </summary>
[TaskName("VerifyGlibcFloor")]
[TaskDescription("Fails when a harvested Linux library needs a newer glibc than .NET itself")]
public sealed partial class VerifyGlibcFloorTask : AsyncFrostingTask<BuildContext>
{
    /// <summary>What .NET 10 and 11 need on x64 and arm64.</summary>
    private static readonly Version Floor = new(2, 27);

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var archives = context.GetFiles($"{context.Paths.HarvestOutput}/*/runtimes/{context.Runtime.Rid}/native/native.tar.gz");

        if (!context.Runtime.Rid.StartsWith("linux-", StringComparison.Ordinal) || archives.Count == 0)
        {
            throw new CakeException($"VerifyGlibcFloor needs --rid <linux rid> and its harvest output; '{context.Runtime.Rid}' has no archive.");
        }

        var tooNew = new List<string>();

        foreach (var archive in archives)
        {
            await foreach (var (library, version) in ReadNeededVersionsAsync(context, archive, context.CancellationToken))
            {
                context.Information("{0} needs glibc {1}", library, version);

                if (version > Floor)
                {
                    tooNew.Add($"{library} needs {version}");
                }
            }
        }

        if (tooNew.Count > 0)
        {
            throw new CakeException($"The packages promise glibc {Floor}: {string.Join(", ", tooNew)}. Was the builder image changed?");
        }
    }

    private static async IAsyncEnumerable<(string Library, Version Version)> ReadNeededVersionsAsync(
        BuildContext context,
        FilePath archive,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using var file = context.FileSystem.GetFile(archive).OpenRead();
        await using var unpacked = new GZipStream(file, CompressionMode.Decompress);
        await using var reader = new TarReader(unpacked);

        while (await reader.GetNextEntryAsync(copyData: true, cancellationToken) is { } entry)
        {
            if (entry.DataStream is null)
            {
                continue;
            }

            using var text = new StreamReader(entry.DataStream, Encoding.Latin1);
            var versions = GlibcVersion().Matches(await text.ReadToEndAsync(cancellationToken)).Select(match => Version.Parse(match.Value));
            yield return (entry.Name, versions.DefaultIfEmpty(new Version(0, 0)).Max()!);
        }
    }

    [GeneratedRegex(@"(?<=GLIBC_)[0-9]+\.[0-9]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex GlibcVersion();
}
