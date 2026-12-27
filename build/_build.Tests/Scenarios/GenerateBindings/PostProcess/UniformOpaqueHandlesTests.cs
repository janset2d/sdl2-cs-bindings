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
        await Assert.That(() => OpaqueHandleEmitRewriter.RefuseDrift(Names("TTF_Font", "SDL_RWops"), ownedAuto, applied, "sdl2-ttf")).ThrowsNothing();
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
    [Arguments("TTF_Text", "TTF_Font", "new handles: TTF_Text; entries that no handle matches: ")]
    [Arguments("TTF_Font", "TTF_Old", "new handles: ; entries that no handle matches: TTF_Old")]
    public async Task RefuseDrift_Should_Name_A_New_Handle_Or_An_Entry_That_Is_Gone(string alsoFound, string alsoListed, string finding)
    {
        var found = Names("TTF_Font", alsoFound);
        var roster = Names("TTF_Font", alsoListed);

        var error = await Assert.That(() => OpaqueHandleEmitRewriter.RefuseDrift(found, roster, roster, "sdl2-ttf")).Throws<InvalidOperationException>();

        await Assert.That(error!.Message).IsEqualTo($"uniform-opaque: sdl2-ttf: {finding}. Audit them in opaque_handles.");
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
        var source = PostProcessFixture.GlContextDeclarations + "\n" + PostProcessFixture.CallbackAndTypedefs;
        var syntax = SyntaxFactory.ParseCompilationUnit(PostProcessFixture.TypedefSource("SDL2", "SDL", source));
        var rewriter = new OpaqueHandleEmitRewriter(
            new HashSet<string>(["SDL_GLContext", "SDL_MetalView", "SDL_Window"], StringComparer.Ordinal), ["SDL_GLContext", "SDL_MetalView"], "SDL", "SDL2");
        var output = rewriter.Visit(syntax).ToFullString();
        await Assert.That(output).Contains("SetCallback(delegate* unmanaged[Cdecl]<SDL_Window, void> callback);");
        await Assert.That(output).Contains("CreateWindow(SDL_Window* window);");
        await Assert.That(output).Contains("[return: NativeTypeName(\"SDL_GLContext\")] public static extern SDL_GLContext SDL_GL_CreateContext");
        await Assert.That(output).Contains("[NativeTypeName(\"SDL_GLContext\")] SDL_GLContext context");
        await Assert.That(output).Contains("[return: NativeTypeName(\"SDL_MetalView\")] public static extern SDL_MetalView SDL_Metal_CreateView");
    }

    [Test]
    [Arguments("SDL_GL_GetCurrentContext", "Missing handle typedef position: SDL_GLContext SDL_GL_GetCurrentContext.$return")]
    [Arguments("SDL_Unexpected", "Unexpected handle typedef position: SDL_GLContext SDL_Unexpected.$return")]
    public async Task ApplyAsync_Should_Refuse_Missing_Or_Extra_Handle_Typedef_Positions(string method, string diagnostic)
    {
        var world = PostProcessFixture.TypedefWorld("SDL2", "SDL_GLContext", "SDL_video.h", PostProcessFixture.GlContextPositions);
        var source = PostProcessFixture.GlContextDeclarations;
        source = string.Equals(method, "SDL_Unexpected", StringComparison.Ordinal)
            ? source + "\n" + PostProcessFixture.UnexpectedTypedef
            : source.Replace(PostProcessFixture.GetGlContext, "", StringComparison.Ordinal);
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        world.WithTextFile($"{folder}/SDL_video.g.cs", PostProcessFixture.TypedefSource("SDL2", "SDL", source));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));
        await Assert.That(error?.Message).IsEqualTo(diagnostic);
    }

    [Test]
    [Arguments(false, "SDL_rwops", "MissingFunction.$return,MakeHandle.$return",
        "Missing handle typedef position: TestHandle MissingFunction.$return")]
    [Arguments(false, "SDL_rwops", "MakeHandle.missing,MakeHandle.$return",
        "Missing handle typedef position: TestHandle MakeHandle.missing")]
    [Arguments(false, "SDL_rwops", "MakeHandle.$return,MakeHandle.$return",
        "Handle typedef position is listed twice: TestHandle MakeHandle.$return")]
    [Arguments(true, "SDL_video", "MakeHandle.$return",
        "Handle typedef position is not owned by family 'sdl2-core': TestHandle MakeHandle.$return")]
    [Arguments(false, "AnotherHeader", "MakeHandle.$return",
        "Missing handle typedef position: TestHandle MakeHandle.$return in SDL_rwops.g.cs\n" +
        "Unexpected handle typedef position: TestHandle MakeHandle.$return in AnotherHeader.g.cs (expected SDL_rwops.g.cs)")]
    public async Task ApplyAsync_Should_Refuse_Invalid_Configured_Typedef_Positions(bool excluded, string header, string positions, string message)
    {
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        var world = PostProcessFixture.TypedefWorld("SDL2", "TestHandle", "SDL_rwops.h", positions, excluded)
            .WithTextFile($"{folder}/{header}.g.cs", PostProcessFixture.TypedefSource("SDL2", "SDL", PostProcessFixture.MakeHandle));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));

        await Assert.That(error?.Message).IsEqualTo(message);
    }

    [Test]
    public async Task ApplyAsync_Should_Name_Both_Files_When_A_Typedef_Position_Is_Duplicated()
    {
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        var source = PostProcessFixture.TypedefSource("SDL2", "SDL", PostProcessFixture.MakeHandle);
        var world = PostProcessFixture.TypedefWorld("SDL2", "TestHandle", "SDL_rwops.h", "MakeHandle.$return")
            .WithTextFile($"{folder}/SDL_rwops.g.cs", source)
            .WithTextFile($"{folder}/AnotherHeader.g.cs", source);
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));
        await Assert.That(error?.Message).IsEqualTo(
            "Unexpected handle typedef position: TestHandle MakeHandle.$return in AnotherHeader.g.cs (expected SDL_rwops.g.cs)");
    }

    [Test]
    [Arguments("SDL2_image", "SDL2.Image", "SDL_image", false, "TestHandle", "Handle typedef position is not owned by family 'sdl2-image': TestHandle MakeHandle.$return")]
    [Arguments("SDL2_ttf", "SDL2.Ttf", "SDL_ttf", true, "SDL_RWops", "Handle typedef position is not owned by family 'sdl2-ttf': SDL_RWops MakeHandle.$return")]
    public async Task ApplyAsync_Should_Refuse_Typedef_Positions_Without_Ownership(string library, string ns, string bindingClass, bool owner, string handle, string diagnostic)
    {
        const string folder = "Generated/Modern";
        var source = PostProcessFixture.MakeHandle.Replace("TestHandle", handle, StringComparison.Ordinal);
        var world = PostProcessFixture.TypedefWorld(library, handle, "SDL_rwops.h", "MakeHandle.$return")
            .WithTextFile($"{folder}/SDL_rwops.g.cs", PostProcessFixture.TypedefSource(ns, bindingClass, source));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, owner, ns));
        await Assert.That(error?.Message).IsEqualTo(diagnostic);
    }

    [Test]
    [Arguments("Helper", PostProcessFixture.MakeHandle)]
    [Arguments("SDL", PostProcessFixture.ManagedMakeHandle)]
    public async Task ApplyAsync_Should_Refuse_A_Typedef_Position_On_A_Same_Named_Helper(string bindingClass, string source)
    {
        const string folder = "Janset.SDL2.Core/Generated/Modern";
        var world = PostProcessFixture.TypedefWorld("SDL2", "TestHandle", "SDL_rwops.h", "MakeHandle.$return")
            .WithTextFile($"{folder}/SDL_rwops.g.cs", PostProcessFixture.TypedefSource("SDL2", bindingClass, source));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine(folder);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => UniformOpaqueHandles.ApplyAsync(world.CakeContext, directory, directory, config, true, "SDL2"));
        await Assert.That(error?.Message).IsEqualTo("Missing handle typedef position: TestHandle MakeHandle.$return");
    }

    private static HashSet<string> Names(params string[] names) => names.ToHashSet(StringComparer.Ordinal);
}
