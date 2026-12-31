using System.CommandLine;

namespace Build.Host.Cli.Options;

/// <summary>
/// The version file that the resolve targets write and every target after them reads.
/// </summary>
public static class StageVersionsOptions
{
    /// <summary>
    /// Path to a flat <c>{ "family": "semver", ... }</c> JSON file.
    /// </summary>
    public static readonly Option<string?> VersionsFileOption = new("--versions-file")
    {
        Description = "Path to the flat {family: semver} JSON that ResolveVersionsFromManifest and ResolveVersionsFromExplicit write and the later targets read.",
    };
}
