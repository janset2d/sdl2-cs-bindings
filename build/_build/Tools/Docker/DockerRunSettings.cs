using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Docker;

public sealed class DockerRunSettings : ToolSettings
{
    public required string Image { get; init; }
    public required IReadOnlyDictionary<string, DirectoryPath> ReadOnlyMounts { get; init; }
    public required IReadOnlyList<string> ContainerEnvironment { get; init; }
    public required IReadOnlyList<string> Command { get; init; }
}
