using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Nm;

public sealed class NmTool(ICakeContext context)
    : Tool<NmSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    protected override string GetToolName() => "nm";

    protected override IEnumerable<string> GetToolExecutableNames() => ["nm"];

    /// <summary>The names as C knows them: Mach-O puts an underscore before each.</summary>
    public IReadOnlyList<string> ReadExports(NmSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var arguments = new ProcessArgumentBuilder().Append("-gU").AppendQuoted(settings.FilePath.FullPath);
        string[] output = [];
        Run(settings, arguments, new ProcessSettings { RedirectStandardOutput = true }, process => output = [.. process.GetStandardOutput()]);

        // address, type, name; a name that comes from another library has no address: I _name (indirect for _name).
        var lines = output.Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return [.. lines.Where(fields => fields.Length >= 3).Select(fields => fields[fields[0] == "I" ? 1 : 2][1..])];
    }
}
