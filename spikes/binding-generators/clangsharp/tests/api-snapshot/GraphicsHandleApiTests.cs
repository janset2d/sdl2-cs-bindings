using System.Reflection;
using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot;

public sealed class GraphicsHandleApiTests
{
    [Test]
    [Arguments("net472"), Arguments("netstandard2.0"), Arguments("net10.0"), Arguments("net11.0")]
    public async Task VulkanSurface_Should_Use_An_Eight_Byte_Output_On_Each_Backend(string framework)
    {
        using var metadata = OpenMetadata();
        var sdl = LoadCore(metadata, framework).GetType("SDL2.SDL", throwOnError: true)!;
        var slots = sdl.GetMethod("SDL_Vulkan_CreateSurface")!.GetParameters();
        await AssertSlot(slots[2], "System.UInt64*");
        await AssertSlot(slots[1], "System.IntPtr");
    }

    [Test]
    [Arguments("net472"), Arguments("netstandard2.0"), Arguments("net10.0"), Arguments("net11.0")]
    public async Task GlContext_Should_Use_The_Core_Handle_In_All_Four_Slots(string framework)
    {
        using var metadata = OpenMetadata();
        var core = LoadCore(metadata, framework);
        var sdl = core.GetType("SDL2.SDL", throwOnError: true)!;
        await AssertSlot(sdl.GetMethod("SDL_GL_CreateContext")!.ReturnParameter, "SDL2.SDL_GLContext");
        await AssertSlot(sdl.GetMethod("SDL_GL_GetCurrentContext")!.ReturnParameter, "SDL2.SDL_GLContext");
        await AssertSlot(sdl.GetMethod("SDL_GL_MakeCurrent")!.GetParameters()[1], "SDL2.SDL_GLContext");
        await AssertSlot(sdl.GetMethod("SDL_GL_DeleteContext")!.GetParameters()[0], "SDL2.SDL_GLContext");
        await AssertHandle(core, "SDL2.SDL_GLContext");
    }

    [Test]
    [Arguments("net472"), Arguments("netstandard2.0"), Arguments("net10.0"), Arguments("net11.0")]
    public async Task MetalView_Should_Use_The_Core_Handle_In_All_Three_Slots(string framework)
    {
        using var metadata = OpenMetadata();
        var core = LoadCore(metadata, framework);
        var sdl = core.GetType("SDL2.SDL", throwOnError: true)!;
        await AssertSlot(sdl.GetMethod("SDL_Metal_CreateView")!.ReturnParameter, "SDL2.SDL_MetalView");
        await AssertSlot(sdl.GetMethod("SDL_Metal_DestroyView")!.GetParameters()[0], "SDL2.SDL_MetalView");
        var getLayer = sdl.GetMethod("SDL_Metal_GetLayer")!;
        await AssertSlot(getLayer.GetParameters()[0], "SDL2.SDL_MetalView");
        await AssertSlot(getLayer.ReturnParameter, "System.IntPtr");
        await AssertHandle(core, "SDL2.SDL_MetalView");
    }

    [Test]
    [Arguments("Compat", "extern"), Arguments("Modern", "partial")]
    public async Task GraphicsHandles_Should_Keep_NativeTypeName_On_Their_Source_Signatures(string backend, string modifier)
    {
        var gl = await AnnotatedSlotsAsync(backend, modifier, "SDL_video.g.cs", "SDL_GLContext");
        await Assert.That(gl).IsEquivalentTo([
            """[return: NativeTypeName("SDL_GLContext")] SDL_GLContext SDL_GL_CreateContext(SDL_Window window);""",
            """int SDL_GL_MakeCurrent(SDL_Window window, [NativeTypeName("SDL_GLContext")] SDL_GLContext context);""",
            """[return: NativeTypeName("SDL_GLContext")] SDL_GLContext SDL_GL_GetCurrentContext();""",
            """void SDL_GL_DeleteContext([NativeTypeName("SDL_GLContext")] SDL_GLContext context);""",
        ], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        var metal = await AnnotatedSlotsAsync(backend, modifier, "SDL_metal.g.cs", "SDL_MetalView");
        await Assert.That(metal).IsEquivalentTo([
            """[return: NativeTypeName("SDL_MetalView")] SDL_MetalView SDL_Metal_CreateView(SDL_Window window);""",
            """void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);""",
            """nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);""",
        ], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    private static async Task<IEnumerable<string>> AnnotatedSlotsAsync(string backend, string modifier, string header, string handle)
    {
        var output = Path.GetDirectoryName(ApiSnapshotAssets.PathOf("Core", "net11.0"))!;
        var path = Path.Combine(output, "../../../Generated", backend, header);
        var lines = (await File.ReadAllLinesAsync(path)).Select(line => line.Trim()).ToArray();
        return Enumerable.Range(0, lines.Length)
            .Where(i => lines[i].Contains($"""NativeTypeName("{handle}")""", StringComparison.Ordinal))
            .Select(i => lines[i].StartsWith("[return:", StringComparison.Ordinal) ? $"{lines[i]} {lines[i + 1]}" : lines[i])
            .Select(line => line.Replace($"public static {modifier} ", "", StringComparison.Ordinal));
    }

    private static MetadataLoadContext OpenMetadata() =>
        new(new PathAssemblyResolver(Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")));

    private static Assembly LoadCore(MetadataLoadContext metadata, string framework) =>
        metadata.LoadFromAssemblyPath(ApiSnapshotAssets.PathOf("Core", framework));

    private static async Task AssertSlot(ParameterInfo slot, string managedType) =>
        await Assert.That(slot.ParameterType.FullName).IsEqualTo(managedType);

    private static async Task AssertHandle(Assembly core, string name)
    {
        var handle = core.GetType(name, throwOnError: true)!;
        await Assert.That(handle.IsPublic).IsTrue();
        await Assert.That(handle.IsValueType).IsTrue();
        await Assert.That(handle.IsLayoutSequential).IsTrue();
        var fields = handle.GetTypeInfo().DeclaredFields.Where(field => !field.IsStatic).ToArray();
        await Assert.That(fields.Select(field => field.FieldType.FullName ?? ""))
            .IsEquivalentTo(["System.IntPtr"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(fields.Single().IsInitOnly).IsTrue();
        var methods = handle.GetMethods(BindingFlags.Public | BindingFlags.Static);
        await Assert.That(methods.Where(method => method.Name == "op_Implicit")).IsEmpty();
        await Assert.That(methods.Where(method => method.Name == "op_Explicit").Select(method => method.ReturnType.FullName ?? "").Order(StringComparer.Ordinal))
            .IsEquivalentTo([name, "System.IntPtr"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }
}
