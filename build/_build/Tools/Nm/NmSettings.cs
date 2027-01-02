using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Nm;

public sealed class NmSettings : ToolSettings
{
    public NmSettings(FilePath filePath)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        HandleExitCode = code => code == 0 ? true : throw new CakeException(code, $"nm could not read {filePath}.");
    }

    public FilePath FilePath { get; }
}
