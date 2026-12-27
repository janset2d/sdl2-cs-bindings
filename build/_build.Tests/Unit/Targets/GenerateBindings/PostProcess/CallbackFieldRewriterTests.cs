using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class CallbackFieldRewriterTests
{
    private const string AudioSpec = """
        namespace SDL2
        {
            public unsafe partial struct SDL_AudioSpec
            {
                [NativeTypeName("SDL_AudioCallback")]
                public delegate* unmanaged[Cdecl]<nint, byte*, int, void> callback;
                public nint userdata;
            }
        }
        """;

    private const string WrappedAudioSpec = """
        namespace SDL2
        {
            public readonly unsafe partial struct SDL_AudioCallback
            {
                private readonly void* _value;

                public SDL_AudioCallback(delegate* unmanaged[Cdecl]<nint, byte*, int, void> value) => _value = value;

                public delegate* unmanaged[Cdecl]<nint, byte*, int, void> Value => (delegate* unmanaged[Cdecl]<nint, byte*, int, void>)_value;

                public static implicit operator SDL_AudioCallback(delegate* unmanaged[Cdecl]<nint, byte*, int, void> value) => new SDL_AudioCallback(value);

                public static implicit operator delegate* unmanaged[Cdecl]<nint, byte*, int, void>(SDL_AudioCallback value) => value.Value;
            }

            public unsafe partial struct SDL_AudioSpec
            {
                [NativeTypeName("SDL_AudioCallback")]
                public SDL_AudioCallback callback;
                public nint userdata;
            }
        }
        """;

    private const string JoystickDesc = """
        namespace SDL2
        {
            public unsafe partial struct SDL_VirtualJoystickDesc
            {
                [NativeTypeName("void (*)(void *) __attribute__((cdecl))")]
                public delegate* unmanaged[Cdecl]<nint, void> Update;
            }
        }
        """;

    [Test]
    public async Task VisitFieldDeclaration_Should_Replace_A_Typedef_Field_With_Its_Callback_Struct()
    {
        var rewritten = PostProcessFixture.Rewrite(AudioSpec, new CallbackFieldRewriter([]));

        await Assert.That(rewritten).IsEqualTo(WrappedAudioSpec);
        await Assert.That(PostProcessFixture.Rewrite(rewritten, new CallbackFieldRewriter([]))).IsEqualTo(WrappedAudioSpec);
        await Assert.That(PostProcessFixture.Rewrite("", new CallbackFieldRewriter([]))).IsEqualTo("");
        await Assert.That(PostProcessFixture.Rewrite(AudioSpec, new CallbackFieldRewriter(["SDL_AudioCallback"])))
            .Contains("public SDL_AudioSpec_callback callback;")
            .Because("the C name belongs to the delegate");
    }

    [Test]
    public async Task VisitFieldDeclaration_Should_Name_An_Inline_Field_After_Its_Struct_And_Field()
    {
        var rewritten = PostProcessFixture.Rewrite(JoystickDesc, new CallbackFieldRewriter([]));

        await Assert.That(rewritten).Contains("public readonly unsafe partial struct SDL_VirtualJoystickDesc_Update\n");
        await Assert.That(rewritten).Contains("public SDL_VirtualJoystickDesc_Update Update;");
    }

    [Test]
    public async Task VisitFieldDeclaration_Should_Replace_A_Function_Pointer_Buffer_With_One_Callback_Struct()
    {
        var source = FixtureLoader.Load("BindingGeneration/Generation/callback-field-buffer.cs.txt");
        var rewritten = PostProcessFixture.Rewrite(source, new CallbackFieldRewriter([]));
        var structs = SyntaxFactory.ParseCompilationUnit(rewritten).DescendantNodes().OfType<StructDeclarationSyntax>();

        await Assert.That(structs.Select(node => node.Identifier.ValueText))
            .IsEquivalentTo(["SDL_AudioFilter", "SDL_AudioCVT", "_filters_e__FixedBuffer"], CollectionOrdering.Matching);
        await Assert.That(rewritten).Contains("public SDL_AudioFilter e0;");
        await Assert.That(rewritten).Contains("public SDL_AudioFilter e1;");
        await Assert.That(rewritten).Contains("public SDL_AudioFilter e2;");
        await Assert.That(rewritten).Contains("public ref SDL_AudioFilter this[int index]");
        await Assert.That(rewritten).Contains("fixed (SDL_AudioFilter* pThis = &e0)");
    }

    [Test]
    public async Task VisitFieldDeclaration_Should_Refuse_Two_Signatures_For_One_Name()
    {
        const string other = "namespace SDL2 { public unsafe struct OtherSpec { " +
            "[NativeTypeName(\"SDL_AudioCallback\")] public delegate* unmanaged[Cdecl]<void> Callback; } }";

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(other));

        await Assert.That(error?.Message)
            .IsEqualTo("callback-field: 'SDL_AudioCallback' has two signatures: delegate* unmanaged[Cdecl]<nint, byte*, int, void> and delegate* unmanaged[Cdecl]<void>.");
    }

    [Test]
    public async Task VisitFieldDeclaration_Should_Refuse_A_Name_That_Collides_With_A_Declared_Type()
    {
        const string other = "namespace SDL2 { public enum SDL_AudioCallback { Default } }";

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(other));

        await Assert.That(error?.Message).IsEqualTo("callback-field: 'SDL_AudioCallback' collides with a declared type.");
    }

    private static Task ApplyAsync(string other)
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithTextFile("Generated/Z.g.cs", other)
            .WithTextFile("Generated/SDL_audio.g.cs", AudioSpec);
        return CallbackFieldRewriter.ApplyAsync(new GeneratedSyntaxFiles(world.CakeContext), world.RepoRoot.Combine("Generated"), []);
    }
}
