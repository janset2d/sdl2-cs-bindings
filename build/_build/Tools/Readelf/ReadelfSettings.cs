using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Readelf;

public sealed class ReadelfSettings : ToolSettings
{
    public ReadelfSettings(FilePath filePath)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        HandleExitCode = code => code == 0 ? true : throw new CakeException(code, $"readelf could not read {filePath}.");
        EnvironmentVariables = new Dictionary<string, string?>(StringComparer.Ordinal) { ["LC_ALL"] = "C" };
    }

    public FilePath FilePath { get; }
}
