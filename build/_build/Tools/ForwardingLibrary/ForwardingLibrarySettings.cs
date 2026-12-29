using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.ForwardingLibrary;

public sealed class ForwardingLibrarySettings : ToolSettings
{
    public ForwardingLibrarySettings(FilePath realLibrary, string forwardedName, FilePath output)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(forwardedName);
        RealLibrary = realLibrary ?? throw new ArgumentNullException(nameof(realLibrary));
        ForwardedName = forwardedName;
        Output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public FilePath RealLibrary { get; }
    public string ForwardedName { get; }
    public FilePath Output { get; }
    public string? MacOSArchitecture { get; init; }
}
