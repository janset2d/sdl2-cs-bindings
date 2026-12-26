using Cake.Core.IO;

namespace Build.Tests.Fixtures;

internal static class LayoutValidationData
{
    private const string Project = "C:/repo/spikes/binding-generators/clangsharp/tests/layout-proof/LayoutProof.csproj";

    /// <summary>A world whose comparisons succeed and write their result, except for the <paramref name="silent"/> framework.</summary>
    public static FakeCakeWorld World(string rid, string silent = "") => FakeCakeWorld
        .CreateWindows()
        .WithRid(rid)
        .WithToolPath(new FilePath("C:/tools/dotnet.exe"))
        .WithTextFile($"artifacts/binding-layout/{rid}/native.json", "{}")
        .WithProcessResult("dotnet.exe", exitCode: 0, stdOut: string.Empty)
        .WithProcessResult("dotnet.exe", PackageValidationLogData.FrameworkPolicyInvocation, exitCode: 0, stdOut: string.Join(';', PackageAssemblyFixture.SupportedFrameworks))
        .WithProcessSideEffect("dotnet.exe", world =>
        {
            foreach (var framework in PackageAssemblyFixture.SupportedFrameworks.Where(framework => framework != silent))
            {
                if (world.ProcessInvocations[^1].Arguments.Contains($"LayoutAssetFramework={framework} ", StringComparison.Ordinal))
                {
                    world.WithTextFile($"artifacts/binding-layout/{rid}/{framework}.json", "{}");
                }
            }
        });

    public static string Invocation(string rid, string framework, string stage, string architecture) =>
        $"test --project \"{Project}\" --configuration Release --runtime {rid} /property:LayoutAssetFramework={framework} " +
        $"/property:ArtifactsPath=C:/repo/artifacts/binding-layout-build/{rid}/{framework} /property:UseSharedCompilation=false " +
        $"--test-parameter \"native-receipt=C:/repo/artifacts/binding-layout/{rid}/native.json\" " +
        $"--test-parameter stage={stage} --test-parameter expected-architecture={architecture}";
}
