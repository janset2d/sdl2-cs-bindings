using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;
using Microsoft.CodeAnalysis.CSharp;

namespace Build.Tests.Scenarios.GenerateBindings.PostProcess;

public sealed class UniformOpaqueHandlesTests
{
    [Test]
    public async Task ApplyAsync_Should_Emit_Only_Owned_Handles_And_Rewrite_Satellite_Pointers()
    {
        var world = PostProcessFixture.World().WithTextFile("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs", PostProcessFixture.Source("opaqueTtf"));
        var config = await PostProcessFixture.ConfigAsync(world);
        var files = new GeneratedSyntaxFiles(world.CakeContext);
        var directory = world.RepoRoot.Combine("Janset.SDL2.Ttf/Generated/Modern");
        var discovered = await OpaqueHandleEmitRewriter.DiscoverAutoDetectedHandlesAsync(files, directory);
        await Assert.That(discovered).Contains("TTF_Font");
        var (ownedAuto, ownedForce) = config.OpaqueHandles("ttf", false);
        var (applied, forced) = config.OpaqueHandles("ttf", true);
        applied.UnionWith(forced);
        OpaqueHandleEmitRewriter.ReportDrift(new HashSet<string>(["TTF_Font", "SDL_RWops"], StringComparer.Ordinal), ownedAuto, applied, config.PackageFamilyId("ttf"), world.Log);
        await Assert.That(world.Log.Entries).IsEmpty();
        ownedAuto.UnionWith(ownedForce);
        await UniformOpaqueOwnerMode.EmitConsolidatedHandlesFileIfOwnerAsync(files, directory, ownedAuto, true, "SDL2.Ttf");
        var content = world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/Handles.g.cs");
        await Assert.That(content).Contains("namespace SDL2.Ttf");
        await Assert.That(content).Contains("public readonly partial struct TTF_Font");
        await Assert.That(content).DoesNotContain("SDL_Window");
        await Assert.That(content).DoesNotContain("SDL_RWops");
        var built = OpaqueHandleEmitRewriter.BuildHandlesFileContent(["TTF_Font"], "SDL2.Ttf");
        await Assert.That(built).Contains("namespace SDL2.Ttf");
        await Assert.That(built).Contains("public readonly partial struct TTF_Font");
        await UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2.Ttf");
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs"))
            .Contains("public static partial TTF_Font TTF_OpenFont(byte* file, int ptsize);");
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs")).DoesNotContain("public partial struct TTF_Font");
    }

    [Test]
    public async Task ApplyAsync_Should_Preserve_Empty_Nonmatching_Trivia_And_Repeated_Configured_Output()
    {
        var nonmatching = PostProcessFixture.Source("nonmatching");
        var world = PostProcessFixture.World()
            .WithTextFile("Janset.SDL2.Ttf/Generated/Modern/Empty.g.cs", "")
            .WithTextFile("Janset.SDL2.Ttf/Generated/Modern/Other.g.cs", nonmatching)
            .WithTextFile("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs", PostProcessFixture.Source("opaqueTrivia"));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine("Janset.SDL2.Ttf/Generated/Modern");
        await UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, null, "SDL2.Ttf");
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/Empty.g.cs")).IsEqualTo("");
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/Other.g.cs")).IsEqualTo(nonmatching);
        var output = world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs");
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("opaqueTriviaExpected"));
        var handles = world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/Handles.g.cs");
        await Assert.That(handles).Contains("public readonly partial struct TTF_Font");
        await UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, null, "SDL2.Ttf");
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/SDL_ttf.g.cs")).IsEqualTo(output);
        await Assert.That(world.ReadAllText("Janset.SDL2.Ttf/Generated/Modern/Handles.g.cs")).IsEqualTo(handles);
    }

    [Test]
    public async Task Visit_Should_Rewrite_Callback_Handles_Alongside_Typedef_Positions()
    {
        const string callback = "public static extern void SetCallback(delegate* unmanaged[Cdecl]<SDL_Window*, void> callback);";
        const string metal = """[return: NativeTypeName("SDL_MetalView")] public static extern nint SDL_Metal_CreateView(SDL_Window window);""";
        var syntax = SyntaxFactory.ParseCompilationUnit($"public static class SDL {{\n{GlContextDeclarations}\n{metal}\n{callback}\n}}");
        var rewriter = new OpaqueHandleEmitRewriter(
            new HashSet<string>(["SDL_GLContext", "SDL_MetalView", "SDL_Window"], StringComparer.Ordinal), ["SDL_GLContext", "SDL_MetalView"]);
        var output = rewriter.Visit(syntax).ToFullString();
        await Assert.That(output).Contains("SetCallback(delegate* unmanaged[Cdecl]<SDL_Window, void> callback);");
        await Assert.That(output).Contains("[return: NativeTypeName(\"SDL_GLContext\")] public static extern SDL_GLContext SDL_GL_CreateContext");
        await Assert.That(output).Contains("[NativeTypeName(\"SDL_GLContext\")] SDL_GLContext context");
        await Assert.That(output).Contains("[return: NativeTypeName(\"SDL_MetalView\")] public static extern SDL_MetalView SDL_Metal_CreateView");
    }

    [Test]
    [Arguments("SDL_GL_GetCurrentContext", "SDL_GLContext SDL_GL_GetCurrentContext.$return")]
    [Arguments("SDL_Unexpected", "SDL_GLContext SDL_Unexpected.$return")]
    public async Task ApplyAsync_Should_Refuse_Missing_Or_Extra_Handle_Typedef_Positions(string method, string slot)
    {
        var manifest = WithTypedefPositions("SDL_RWops", "SDL_GLContext",
                """["SDL_GL_CreateContext.$return","SDL_GL_DeleteContext.context","SDL_GL_GetCurrentContext.$return","SDL_GL_MakeCurrent.context"]""")
            .Replace("\"header\": \"SDL_rwops.h\"", "\"header\": \"SDL_video.h\"", StringComparison.Ordinal);
        var world = PostProcessFixture.World().WithManifestFile(manifest);
        var source = GlContextDeclarations;
        source = string.Equals(method, "SDL_Unexpected", StringComparison.Ordinal)
            ? source + "\n" + UnexpectedTypedef
            : source.Replace("[return: NativeTypeName(\"SDL_GLContext\")] public static extern nint SDL_GL_GetCurrentContext();", "", StringComparison.Ordinal);
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        world.WithTextFile($"{folder}/SDL_video.g.cs", "namespace SDL2; public static partial class SDL {\n" + source + "\n}");
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));
        var disposition = string.Equals(method, "SDL_Unexpected", StringComparison.Ordinal) ? "Unexpected" : "Missing";
        await Assert.That(error?.Message).IsEqualTo($"{disposition} handle typedef position: {slot}");
    }

    [Test]
    [Arguments("SDL_RWops", "SDL_rwops", """["MissingFunction.$return","MakeHandle.$return"]""",
        "Missing handle typedef position: TestHandle MissingFunction.$return")]
    [Arguments("SDL_RWops", "SDL_rwops", """["MakeHandle.missing","MakeHandle.$return"]""",
        "Missing handle typedef position: TestHandle MakeHandle.missing")]
    [Arguments("SDL_RWops", "SDL_rwops", """["MakeHandle.$return","MakeHandle.$return"]""",
        "Handle typedef position is listed twice: TestHandle MakeHandle.$return")]
    [Arguments("SDL_GLContext", "SDL_video", """["MakeHandle.$return"]""",
        "Handle typedef position is not owned by family 'sdl2-core': TestHandle MakeHandle.$return")]
    [Arguments("SDL_RWops", "AnotherHeader", """["MakeHandle.$return"]""",
        "Missing handle typedef position: TestHandle MakeHandle.$return\nUnexpected handle typedef position: TestHandle MakeHandle.$return")]
    public async Task ApplyAsync_Should_Refuse_Invalid_Configured_Typedef_Positions(string replacedHandle, string header, string positions, string message)
    {
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        var manifest = WithTypedefPositions(replacedHandle, "TestHandle", positions);
        var world = PostProcessFixture.World()
            .WithManifestFile(manifest)
            .WithTextFile($"{folder}/{header}.g.cs", """
                namespace SDL2;
                public static partial class SDL
                {
                    [return: NativeTypeName("TestHandle")] public static extern nint MakeHandle();
                }
                """);
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));

        await Assert.That(error?.Message).IsEqualTo(message);
    }

    private static string WithTypedefPositions(string replacedHandle, string handle, string positions) =>
        FixtureLoader.Load("Manifest/manifest-real.json")
            .Replace($"\"name\": \"{replacedHandle}\",", $"\"name\": \"{handle}\", \"typedef_positions\": {positions},", StringComparison.Ordinal);

    private const string GlContextDeclarations = """
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_GL_CreateContext(SDL_Window window);
        [return: NativeTypeName("SDL_GLContext")] public static extern nint SDL_GL_GetCurrentContext();
        public static extern int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] nint context);
        public static extern void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] nint context);
        """;

    private const string UnexpectedTypedef = "[return: NativeTypeName(\"SDL_GLContext\")] public static extern nint SDL_Unexpected();";
}
