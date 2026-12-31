using Build.Host;
using Build.Tools.Dumpbin;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.DumpbinDependents;

[TaskName("Dumpbin-Dependents")]
public sealed class DumpbinDependentsTask : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Dlls.Count == 0)
        {
            throw new CakeException("Dumpbin-Dependents requires --dll <path>. Example: --dll path/to/SDL2.dll");
        }

        foreach (FilePath file in context.Dlls)
        {
            if (!context.FileExists(file))
            {
                throw new CakeException($"File not found: {file}");
            }

            var settings = new DumpbinDependentsSettings(file.FullPath)
            {
                SetupProcessSettings = ps =>
                {
                    ps.RedirectStandardOutput = true;
                    ps.RedirectStandardError = true;
                },
            };

            var rawOutput = await Task.Run(() => context.DumpbinDependents(settings) ?? string.Empty, context.CancellationToken);
            context.Information(rawOutput);
        }
    }
}
