using Build.Host;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Core;

namespace Build.Targets.ValidateBindingLayouts;

/// <summary>The library target frameworks declared by the repository's build properties.</summary>
internal static class SupportedFrameworks
{
    public static string[] Read(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var props = context.Paths.RepoRoot.CombineWithFilePath("Directory.Build.props");
        var settings = new DotNetMSBuildSettings { NoLogo = true };
        settings.GetProperties.Add("AllTargetFrameworks");
        var lines = new List<string>();
        context.DotNetMSBuild(props.FullPath, settings, lines.AddRange);
        var frameworks = string.Concat(lines).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return frameworks.Length > 0
            ? frameworks
            : throw new CakeException("Directory.Build.props: AllTargetFrameworks evaluated to an empty framework set.");
    }
}
