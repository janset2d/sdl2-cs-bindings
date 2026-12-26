using PublicApiGenerator;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.ApiSnapshot;

public sealed class CallbackFidelityTests
{
    private static readonly string FixtureAssemblyPath = typeof(CallbackShapes).Assembly.Location;

    [Test]
    public async Task GeneratePublicApi_Should_Render_Changed_Callbacks_Identically()
    {
        var original = RenderFixture(typeof(CallbackShapes), typeof(CallbackShapeFields));
        var changed = RenderFixture(typeof(CallbackShapesChanged), typeof(CallbackShapeFieldsChanged))
            .Replace("CallbackShapesChanged", "CallbackShapes", StringComparison.Ordinal)
            .Replace("CallbackShapeFieldsChanged", "CallbackShapeFields", StringComparison.Ordinal);

        await Assert.That(original).Contains("public static void Parameter(method callback) { }");
        await Assert.That(original).Contains("public static unsafe void PointerToCallback(method* slot) { }");
        await Assert.That(original).Contains("public static method Return() { }");
        await Assert.That(original).Contains("public method callback;");
        await Assert.That(changed).IsEqualTo(original);
    }

    [Test]
    public async Task FunctionPointerSignatures_Should_Show_Convention_And_Signature()
    {
        string[] expected =
        [
            "field Janset.SDL2.ApiSnapshot.CallbackShapeFields.callback: delegate* unmanaged[Cdecl]<nint, byte*, int, void>",
            "method Janset.SDL2.ApiSnapshot.CallbackShapes.Parameter(delegate* unmanaged[Cdecl]<int, nint, void> callback): void",
            "method Janset.SDL2.ApiSnapshot.CallbackShapes.PointerToCallback(delegate* unmanaged[Cdecl]<int, void>* slot): void",
            "method Janset.SDL2.ApiSnapshot.CallbackShapes.Return(): delegate* unmanaged[Cdecl]<nint, int>",
        ];

        await Assert.That(FixtureSignatures(typeof(CallbackShapes), typeof(CallbackShapeFields))).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task FunctionPointerSignatures_Should_Change_When_Callback_Changes()
    {
        string[] expected =
        [
            "field Janset.SDL2.ApiSnapshot.CallbackShapeFieldsChanged.callback: delegate* unmanaged[Cdecl]<nint, byte*, uint, void>",
            "method Janset.SDL2.ApiSnapshot.CallbackShapesChanged.Parameter(delegate* unmanaged[Stdcall]<int, nint, void> callback): void",
            "method Janset.SDL2.ApiSnapshot.CallbackShapesChanged.PointerToCallback(delegate* unmanaged[Cdecl]<int, int, void>* slot): void",
            "method Janset.SDL2.ApiSnapshot.CallbackShapesChanged.Return(): delegate* unmanaged[Cdecl]<nint, uint>",
        ];

        await Assert.That(FixtureSignatures(typeof(CallbackShapesChanged), typeof(CallbackShapeFieldsChanged)))
            .IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    private static string RenderFixture(params Type[] types)
    {
        return ApiSnapshotAssets.RenderPublicApi(FixtureAssemblyPath, new ApiGeneratorOptions { IncludeTypes = types });
    }

    private static IReadOnlyList<string> FixtureSignatures(params Type[] types)
    {
        return
        [
            .. FunctionPointerSignatures.List(FixtureAssemblyPath)
                .Where(line => types.Any(type => line.StartsWith($"field {type.FullName}.", StringComparison.Ordinal)
                    || line.StartsWith($"method {type.FullName}.", StringComparison.Ordinal))),
        ];
    }
}
