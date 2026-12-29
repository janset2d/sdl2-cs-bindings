using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Tar;

public sealed class TarCreateTool(ICakeContext context)
    : Tool<TarCreateSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    private readonly ICakeEnvironment _environment = context.Environment;

    protected override string GetToolName() => "tar";

    protected override IEnumerable<string> GetToolExecutableNames() => ["tar", "tar.exe"];

    public void Create(TarCreateSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        // tar starts in the base directory, so a relative path would mean another file there.
        var arguments = new ProcessArgumentBuilder()
            .Append("-czf")
            .AppendQuoted(settings.ArchivePath.MakeAbsolute(_environment).FullPath)
            .Append("-T")
            .AppendQuoted(settings.FileList.MakeAbsolute(_environment).FullPath);

        Run(settings, arguments);
    }
}
