using Build.Host;
using Build.Tools.Ldd;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LddDependents;

[TaskName("Ldd-Dependents")]
public sealed class LddDependentsTask : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Dlls.Count == 0)
        {
            throw new CakeException("Ldd-Dependents requires --dll <path>. Example: --dll path/to/libSDL2.so");
        }

        foreach (FilePath file in context.Dlls)
        {
            if (!context.FileExists(file))
            {
                throw new CakeException($"File not found: {file}");
            }

            var settings = new LddSettings(file);
            var deps = await Task.Run(() => context.LddDependencies(settings), context.CancellationToken);
            context.Information($"{file}:");

            foreach (var pair in deps)
            {
                context.Information($"{pair.Key} => {pair.Value}");
            }
        }
    }
}
