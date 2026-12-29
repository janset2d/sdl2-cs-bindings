using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Jscpd;

/// <summary>One run of the clone detector over the paths and patterns of a configuration file.</summary>
public sealed class JscpdSettings(FilePath script, FilePath config, DirectoryPath output) : ToolSettings
{
    /// <summary>The detector's own start script, which Node runs.</summary>
    public FilePath Script { get; } = script ?? throw new ArgumentNullException(nameof(script));

    public FilePath Config { get; } = config ?? throw new ArgumentNullException(nameof(config));

    /// <summary>The folder that receives the JSON and SARIF reports.</summary>
    public DirectoryPath Output { get; } = output ?? throw new ArgumentNullException(nameof(output));

    /// <summary>Rewrites the baseline that the configuration names, in place of failing on a new clone.</summary>
    public bool UpdateBaseline { get; init; }

    /// <summary>During verification, rewrite only this copy to obtain the current fingerprint counts.</summary>
    public FilePath? BaselineCopy { get; init; }
}
