using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Readelf;

public sealed class ReadelfTool(ICakeContext context)
    : Tool<ReadelfSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    protected override string GetToolName() => "readelf";

    protected override IEnumerable<string> GetToolExecutableNames() => ["readelf"];

    public ElfLibrary Read(ReadelfSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var arguments = new ProcessArgumentBuilder().Append("-d -lW").AppendQuoted(settings.FilePath.FullPath);
        var capture = new ProcessSettings { RedirectStandardOutput = true };
        string[] output = [];
        Run(settings, arguments, capture, process => output = [.. process.GetStandardOutput()]);

        return ElfLibrary.Parse(settings.FilePath, output);
    }
}
