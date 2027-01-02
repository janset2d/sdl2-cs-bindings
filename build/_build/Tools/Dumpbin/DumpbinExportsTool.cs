using Cake.Core;
using Cake.Core.IO;

namespace Build.Tools.Dumpbin;

public sealed class DumpbinExportsTool(ICakeContext cakeContext) : DumpbinTool(cakeContext)
{
    public IReadOnlyList<string> ReadExports(DumpbinExportsSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var arguments = new ProcessArgumentBuilder().Append("/nologo").Append("/exports").AppendQuoted(settings.FilePath.FullPath);
        string[] output = [];
        Run(settings, arguments, new ProcessSettings { RedirectStandardOutput = true }, process => output = [.. process.GetStandardOutput()]);

        // ordinal, hint, address, name; beside a PDB the line goes on with the name of the code.
        return
        [
            .. output
                .SkipWhile(line => !line.Contains("ordinal hint", StringComparison.Ordinal))
                .Skip(1)
                .TakeWhile(line => !line.Contains("Summary", StringComparison.Ordinal))
                .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Where(fields => fields.Length >= 4)
                .Select(fields => fields[3]),
        ];
    }
}
