using System.Text.Json;
using Build.Data.BindingGeneration.Models;
using Build.Host.Paths;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Targets.GenerateBindings.PostProcess.Config;
using Microsoft.CodeAnalysis.CSharp;
using NSubstitute;

namespace Build.Tests.Fixtures;

internal static class PostProcessFixture
{
    public const string GetGlContext = """
        [DllImport("SDL2")]
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_GL_GetCurrentContext();
        """;
    public const string UnexpectedTypedef = """
        [DllImport("SDL2")]
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_Unexpected();
        """;
    public const string GlContextDeclarations = """
        [DllImport("SDL2")]
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_GL_CreateContext(SDL_Window window);
        [DllImport("SDL2")]
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_GL_GetCurrentContext();
        [DllImport("SDL2")]
        public static extern int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] nint context);
        [DllImport("SDL2")]
        public static extern void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] nint context);
        """;
    public const string GlContextPositions = "SDL_GL_CreateContext.$return,SDL_GL_DeleteContext.context,SDL_GL_GetCurrentContext.$return,SDL_GL_MakeCurrent.context";
    public const string CallbackAndTypedefs = """
        [DllImport("SDL2")]
        [return: NativeTypeName("SDL_MetalView")] public static extern nint SDL_Metal_CreateView(SDL_Window window);
        public static extern void SetCallback(delegate* unmanaged[Cdecl]<SDL_Window*, void> callback);
        public static extern int CreateWindow(SDL_Window** window);
        """;
    public const string MakeHandle = """
        [DllImport("SDL2")]
        [return: NativeTypeName("TestHandle")] public static extern nint MakeHandle();
        """;
    public const string ManagedMakeHandle = """[return: NativeTypeName("TestHandle")] public static nint MakeHandle() => 0;""";

    public static string TypedefSource(string ns, string bindingClass, string declarations)
        => $"namespace {ns}; public static partial class {bindingClass} {{\n{declarations}\n}}";

    public static FakeCakeWorld TypedefWorld(string libraryName, string name, string header, string positions, bool excluded = false)
    {
        ArgumentNullException.ThrowIfNull(positions);
        var manifest = ManifestFixture.RealManifest;
        var library = manifest.LibraryManifests.Single(candidate => candidate.Name == libraryName);
        var profile = library.BindingGeneration;
        var handles = profile.OpaqueHandles;
        var entry = new OpaqueHandleEntry { Name = name, Header = header, TypedefPositions = [.. positions.Split(',')] };
        handles = excluded ? handles with { ExcludedCandidates = handles.ExcludedCandidates.Add(entry) }
            : handles with
            {
                ExcludedCandidates = handles.ExcludedCandidates.RemoveAll(candidate => candidate.Name == name),
                ForceOpaqueExceptions = handles.ForceOpaqueExceptions.Add(entry),
            };
        var updated = library with { BindingGeneration = profile with { OpaqueHandles = handles } };
        return World().WithManifestObject(manifest with { LibraryManifests = manifest.LibraryManifests.Replace(library, updated, null) });
    }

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
