using System.Reflection;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.ApiSnapshot;

/// <summary>Release metadata keeps no native annotations, so the graphics slots are read from the generated sources.</summary>
public sealed class GraphicsHandleSourceTests
{
    private static readonly string Sources = typeof(GraphicsHandleSourceTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "CoreGeneratedSources").Value!;

    [Test]
    [Arguments("Compat", "extern"), Arguments("Modern", "partial")]
    public async Task GraphicsHandles_Should_Keep_NativeTypeName_On_Their_Source_Signatures(string backend, string modifier)
    {
        var gl = await AnnotatedSlotsAsync(backend, modifier, "SDL_video.g.cs", "SDL_GLContext");
        var metal = await AnnotatedSlotsAsync(backend, modifier, "SDL_metal.g.cs", "SDL_MetalView");

        await Assert.That(gl).IsEquivalentTo(
            [
                """[return: NativeTypeName("SDL_GLContext")] SDL_GLContext SDL_GL_CreateContext(SDL_Window window);""",
                """int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] SDL_GLContext context);""",
                """[return: NativeTypeName("SDL_GLContext")] SDL_GLContext SDL_GL_GetCurrentContext();""",
                """void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] SDL_GLContext context);""",
            ],
            CollectionOrdering.Matching);
        await Assert.That(metal).IsEquivalentTo(
            [
                """[return: NativeTypeName("SDL_MetalView")] SDL_MetalView SDL_Metal_CreateView(SDL_Window window);""",
                """void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);""",
                """nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);""",
            ],
            CollectionOrdering.Matching);
    }

    private static async Task<IEnumerable<string>> AnnotatedSlotsAsync(string backend, string modifier, string header, string handle)
    {
        var lines = (await File.ReadAllLinesAsync(Path.Combine(Sources, backend, header))).Select(line => line.Trim()).ToArray();

        return Enumerable.Range(0, lines.Length)
            .Where(i => lines[i].Contains($"""NativeTypeName("{handle}")""", StringComparison.Ordinal))
            .Select(i => lines[i].StartsWith("[return:", StringComparison.Ordinal) ? $"{lines[i]} {lines[i + 1]}" : lines[i])
            .Select(line => line.Replace($"public static {modifier} ", "", StringComparison.Ordinal));
    }
}
