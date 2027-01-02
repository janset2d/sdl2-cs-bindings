using Build.Host;
using Build.Targets.Harvest.Services;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LibraryExports;

[TaskName("Library-Exports")]
[TaskDescription("Prints the functions that a native library of this system shows to others")]
public sealed class LibraryExportsTask(IRuntimeScanner scanner) : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Dlls.Count == 0)
        {
            throw new CakeException("Library-Exports requires --dll <path>. Example: --dll path/to/libSDL2_ttf.so");
        }

        foreach (FilePath file in context.Dlls)
        {
            if (!context.FileExists(file))
            {
                throw new CakeException($"File not found: {file}");
            }

            var exports = await Task.Run(() => scanner.ReadExports(file), context.CancellationToken);
            context.Information($"{file}: {exports.Count}");
            context.Information(string.Join('\n', exports.Order(StringComparer.Ordinal)));
        }
    }
}
