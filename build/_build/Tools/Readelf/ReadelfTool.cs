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

        return ElfLibrary.Parse(settings.FilePath, Inspect(settings, "-d -lW"));
    }

    public void VerifyNoCode(ReadelfSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var symbols = Inspect(settings, "-WsV");

        if (!symbols.Any(line => line.Contains("Symbol table '.dynsym'", StringComparison.Ordinal)) ||
            symbols.Any(line => line.Contains("GLIBC_", StringComparison.Ordinal) || line.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [_, _, _, "FUNC" or "IFUNC", ..]))
        {
            throw new InvalidDataException($"Expected a function-free forwarding library without glibc versions: {settings.FilePath}.");
        }
    }

    public IReadOnlyList<string> ReadExports(ReadelfSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        // number, value, size, type, binding, visibility, section, name. Assembler code often gives no type, so the type decides nothing.
        return
        [
            .. Inspect(settings, "-W --dyn-syms")
                .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Where(fields => fields is [_, _, _, _, "GLOBAL" or "WEAK" or "UNIQUE", _, not ("UND" or "Ndx"), _, ..])
                .Select(fields => fields[7].Split('@')[0]),
        ];
    }

    private string[] Inspect(ReadelfSettings settings, string options)
    {
        var arguments = new ProcessArgumentBuilder().Append(options).AppendQuoted(settings.FilePath.FullPath);
        var capture = new ProcessSettings { RedirectStandardOutput = true };
        string[] output = [];
        Run(settings, arguments, capture, process => output = [.. process.GetStandardOutput()]);

        return output;
    }
}
