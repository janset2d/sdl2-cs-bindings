using Build.Host;
using Build.Tools.Git;
using Cake.Common.Build;
using Cake.Common.Diagnostics;
using Cake.Frosting;

namespace Build.Targets.NativePackagesAffected;

[TaskName("NativePackagesAffected")]
[TaskDescription("Says whether HEAD changed what the native packages depend on, compared with its first parent")]
public sealed class NativePackagesAffectedTask(GitCheckout checkout) : FrostingTask<BuildContext>
{
    private static readonly string[] Inputs =
    [
        "src/", "build/", "tests/smoke-tests/", "tests/fixtures/", "tests/abi-tests/", "vcpkg", "external/vcpkg", "docker/", "Directory.",
        "global.json", "nuget.config", "tools.cs", ".github/",
    ];

    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var inputs = checkout.ChangedInHead().Where(IsInput).ToArray();
        context.Information("Native packages affected: {0}", inputs.Length == 0 ? "no" : string.Join(", ", inputs));

        if (context.GitHubActions().IsRunningOnGitHubActions)
        {
            context.GitHubActions().Commands.SetOutputParameter("affected", inputs.Length == 0 ? "false" : "true");
        }
    }

    private static bool IsInput(string path) =>
        Array.Exists(Inputs, input => path.StartsWith(input, StringComparison.Ordinal)) && !path.StartsWith("build/jscpd/", StringComparison.Ordinal);
}
