using System.Text.Json;
using Build.Host.Paths;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Targets.GenerateBindings.PostProcess.Config;
using Microsoft.CodeAnalysis.CSharp;
using NSubstitute;

namespace Build.Tests.Fixtures;

internal static class PostProcessFixture
{
    public static string[] Lines(string name)
    {
        using var data = JsonDocument.Parse(FixtureLoader.Load("PostProcess/self-tests.json"));
        return [.. data.RootElement.GetProperty(name).EnumerateArray().Select(line => line.GetString()!)];
    }

    public static string Source(string name) => string.Join('\n', Lines(name));

    public static string Rewrite(string source, CSharpSyntaxRewriter rewriter)
    {
        var root = CSharpSyntaxTree.ParseText(source, CSharpParseOptions.Default).GetCompilationUnitRoot();
        return rewriter.Visit(root).ToFullString();
    }

    public static string RewriteToLf(string source, CSharpSyntaxRewriter rewriter)
        => GeneratedSyntaxFiles.NormalizeLineEndings(Rewrite(source, rewriter));

    public static FakeCakeWorld World()
    {
        return FakeCakeWorld.CreateWindows().WithManifestFile(FixtureLoader.Load("Manifest/manifest-real.json"));
    }

    public static Task<FamilyConfig> ConfigAsync(FakeCakeWorld world)
    {
        var paths = Substitute.For<IPathService>();
        paths.RepoRoot.Returns(world.RepoRoot);
        paths.GetManifestFile().Returns(world.RepoRoot.CombineWithFilePath("build/manifest.json"));
        return FamilyConfig.LoadAsync(world.CakeContext, paths);
    }
}
