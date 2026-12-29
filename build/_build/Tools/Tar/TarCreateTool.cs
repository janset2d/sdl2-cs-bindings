using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Tar;

public sealed class TarCreateTool(ICakeContext context)
    : Tool<TarCreateSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    protected override string GetToolName() => "tar";

    protected override IEnumerable<string> GetToolExecutableNames() => ["tar", "tar.exe"];

    public void Create(TarCreateSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var arguments = new ProcessArgumentBuilder()
            .Append("-czf")
            .AppendQuoted(settings.ArchivePath.FullPath)
            .Append("-T")
            .AppendQuoted(settings.FileList.FullPath);

        Run(settings, arguments);
    }
}
