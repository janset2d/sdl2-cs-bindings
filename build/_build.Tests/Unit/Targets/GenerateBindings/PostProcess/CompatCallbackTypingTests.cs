using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class CompatCallbackTypingTests
{
    [Test]
    public async Task ApplyAsync_Should_Type_Parameters_Slots_Returns_And_Fields_From_Modern()
    {
        var compat = LoadFixture("slots-compat");
        var modern = LoadFixture("slots-modern");
        var expected = LoadFixture("slots-expected");
        var world = SeedBackends(compat, modern);

        await ApplyAsync(world);

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(expected);
        await Assert.That(world.ReadAllText("Generated/Modern/SDL.g.cs")).IsEqualTo(modern);
    }

    [Test]
    public async Task ApplyAsync_Should_Type_A_Function_Pointer_Buffer_And_Its_Indexer()
    {
        var compat = LoadFixture("buffer-compat");
        var typed = LoadFixture("buffer-typed");
        var world = SeedBackends(compat, typed);

        await Assert.That(() => ApplyAsync(world)).ThrowsNothing();
        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(typed);
    }

    [Test]
    public async Task ApplyAsync_Should_Remove_Every_Compat_Delegate()
    {
        var delegates = LoadFixture("delegates");
        const string retained = """public struct Watch { [NativeTypeName("SDL_EventFilter")] public nint Filter; }""";
        var world = SeedBackends(delegates + "\n" + retained, retained);

        await ApplyAsync(world);

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(retained);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_A_Slot_Without_A_Modern_Function_Pointer()
    {
        var world = SeedBackends("public partial struct Spec { public IntPtr Callback; }", "public partial struct Spec { public nint Callback; }")
            .WithTextFile("Generated/Modern/Platforms/GDK/SDL.g.cs", "public unsafe partial struct Spec { public delegate* unmanaged[Cdecl]<void> Callback; }");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world));

        await Assert.That(error?.Message).IsEqualTo("callback-typing: Compat callback slot 'SDL.g.cs|Spec.Callback' has no typed Modern counterpart.");
    }

    [Test]
    public async Task ApplyAsync_Should_Accept_Equivalent_Modern_Signatures_For_A_Slot()
    {
        var compat = LoadFixture("overloads-compat");
        var modern = LoadFixture("overloads-modern").Replace("long, void> cb", "int,  void> cb", StringComparison.Ordinal);
        var expected = compat
            .Replace("public static partial class", "public static unsafe partial class", StringComparison.Ordinal)
            .Replace("IntPtr cb", "delegate* unmanaged[Cdecl]<int,  void> cb", StringComparison.Ordinal);
        var world = SeedBackends(compat, modern);

        await Assert.That(() => ApplyAsync(world)).ThrowsNothing();

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(expected);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_Conflicting_Modern_Signatures_For_A_Slot()
    {
        var world = SeedBackends(LoadFixture("overloads-compat"), LoadFixture("overloads-modern"));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world));

        await Assert.That(error?.Message).IsEqualTo(
            "callback-typing: Modern callback slot 'SDL.g.cs|SDL.Set(cb)' has conflicting types 'delegate* unmanaged[Cdecl]<int, void>' and 'delegate* unmanaged[Cdecl]<long, void>'.");
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_A_Buffer_Field_Without_A_Modern_Counterpart()
    {
        var world = SeedBackends(LoadFixture("buffer-compat"), LoadFixture("buffer-shorter-modern"));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world));

        await Assert.That(error?.Message).IsEqualTo(
            "callback-typing: Compat callback slot 'SDL.g.cs|SDL_AudioCVT._filters_e__FixedBuffer.e2' has no typed Modern counterpart.");
    }

    [Test]
    public async Task ApplyAsync_Should_Accept_Equivalent_Modern_Signatures_In_A_Buffer()
    {
        var modern = LoadFixture("buffer-typed").Replace("ushort, void> e1;", "ushort,  void> e1;", StringComparison.Ordinal);
        var world = SeedBackends(LoadFixture("buffer-compat"), modern);

        await Assert.That(() => ApplyAsync(world)).ThrowsNothing();

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(modern);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_A_Modern_Buffer_Field_With_A_Different_Element_Type()
    {
        var modern = LoadFixture("buffer-typed").Replace("ushort, void> e1;", "uint, void> e1;", StringComparison.Ordinal);
        var world = SeedBackends(LoadFixture("buffer-compat"), modern);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world));

        await Assert.That(error?.Message).IsEqualTo(
            "callback-typing: Modern callback buffer slot 'SDL.g.cs|SDL_AudioCVT._filters_e__FixedBuffer.e1' has type 'delegate* unmanaged[Cdecl]<SDL_AudioCVT*, uint, void>', expected element type 'delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void>'.");
    }

    private static string LoadFixture(string name) => FixtureLoader.Load($"BindingGeneration/Generation/compat-callback-{name}.cs.txt");

    private static FakeCakeWorld SeedBackends(string compat, string modern) =>
        FakeCakeWorld.CreateLinux()
            .WithTextFile("Generated/Compat/SDL.g.cs", compat)
            .WithTextFile("Generated/Modern/SDL.g.cs", modern);

    private static Task ApplyAsync(FakeCakeWorld world) =>
        CompatCallbackTyping.ApplyAsync(new GeneratedSyntaxFiles(world.CakeContext), world.RepoRoot.Combine("Generated").Combine("Compat"));
}
