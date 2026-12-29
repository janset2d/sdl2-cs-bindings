using System.Text;
using System.Text.RegularExpressions;
using Build.Host;
using Build.Host.Runtime;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.VerifyGlibcFloor;

/// <summary>
/// Reads the harvested libraries of one Linux RID, the files that the packages carry. A library names each glibc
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

        var libraries = context.GetFiles($"{context.Paths.HarvestOutput}/*/runtimes/{context.Runtime.Rid}/native/*.so*");

        if (context.Runtime.Family != RuntimeFamily.Linux || libraries.Count == 0)
        {
            throw new CakeException($"VerifyGlibcFloor needs --rid <linux rid> and its harvest output; '{context.Runtime.Rid}' has no library.");
        }

        var tooNew = new List<string>();

        foreach (var path in libraries)
        {
            await using var file = context.FileSystem.GetFile(path).OpenRead();
            using var text = new StreamReader(file, Encoding.Latin1);
            var versions = GlibcVersion().Matches(await text.ReadToEndAsync(context.CancellationToken)).Select(match => Version.Parse(match.Value));
            var version = versions.Max();
            var library = path.GetFilename().FullPath;
            context.Information("{0} needs glibc {1}", library, version?.ToString() ?? "none");

            if (version > Floor)
            {
                tooNew.Add($"{library} needs {version}");
            }
        }

        if (tooNew.Count > 0)
        {
            throw new CakeException($"The packages promise glibc {Floor}: {string.Join(", ", tooNew)}. Was the builder image changed?");
        }
    }

    [GeneratedRegex(@"(?<=GLIBC_)[0-9]+\.[0-9]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex GlibcVersion();
}
