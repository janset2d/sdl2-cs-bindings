using Cake.Core.IO;

namespace Build.Tests.Fixtures;

internal static class LayoutValidationData
{
    private static readonly string[] SupportedFrameworks = ["netstandard2.0", "net472", "net10.0", "net11.0"];

    private const string FrameworkPolicyInvocation = "msbuild /getProperty:AllTargetFrameworks /nologo \"C:/repo/Directory.Build.props\"";
    private const string Project = "C:/repo/tests/layout-proof/LayoutProof.csproj";

    /// <summary>A world whose comparisons succeed and write their result, except for the <paramref name="silent"/> framework.</summary>
    public static FakeCakeWorld World(string rid, string silent = "", string? standardAsset = null) => FakeCakeWorld
        .CreateWindows()
        .WithRid(rid)
        .WithToolPath(new FilePath("C:/tools/dotnet.exe"))
        .WithTextFile($"artifacts/binding-layout/{rid}/native.json", "{}")
        .WithProcessResult("dotnet.exe", exitCode: 0, stdOut: string.Empty)
        .WithProcessResult("dotnet.exe", FrameworkPolicyInvocation, exitCode: 0, stdOut: string.Join(';', SupportedFrameworks))
        .WithProcessSideEffect("dotnet.exe", world =>
        {
            foreach (var framework in SupportedFrameworks.Where(framework => framework != silent))
            {
                if (world.ProcessInvocations[^1].Arguments.Contains($"LayoutAssetFramework={framework} ", StringComparison.Ordinal))
                {
                    var asset = framework == "netstandard2.0" ? standardAsset ?? framework : framework;
                    world.WithTextFile($"artifacts/binding-layout/{rid}/{framework}.json", $$"""{"assetFramework":"{{asset}}"}""");
                }
            }
        });

    public static string Invocation(string rid, string framework, string architecture) =>
        $"test --project \"{Project}\" --configuration Release --no-build --runtime {rid} /property:LayoutAssetFramework={framework} " +
        $"/property:ArtifactsPath=C:/repo/artifacts/binding-layout-build/{rid}/{framework} /property:UseSharedCompilation=false " +
        $"--test-parameter \"native-receipt=C:/repo/artifacts/binding-layout/{rid}/native.json\" " +
        $"--test-parameter expected-architecture={architecture}";
}
