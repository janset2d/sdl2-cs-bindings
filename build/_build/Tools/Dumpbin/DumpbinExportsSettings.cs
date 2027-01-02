using Cake.Core;
using Cake.Core.IO;

namespace Build.Tools.Dumpbin;

public sealed class DumpbinExportsSettings : DumpbinSettings
{
    public DumpbinExportsSettings(FilePath filePath)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        HandleExitCode = code => code == 0 ? true : throw new CakeException(code, $"dumpbin could not read {filePath}.");
    }

    public FilePath FilePath { get; }
}
