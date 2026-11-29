using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class SdlBoolStructRewriterTests
{
    [Test]
    public async Task VisitEnumDeclaration_Should_Replace_The_Native_Enum_With_The_Bool_Struct()
    {
        var rewriter = new SdlBoolStructRewriter();
        var output = PostProcessFixture.Rewrite(PostProcessFixture.Source("boolStructSource"), rewriter);
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("boolStructExpected"));
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }

    [Test]
    public async Task VisitEnumDeclaration_Should_Preserve_Empty_Nonmatching_And_Repeated_Output()
    {
        var rewriter = new SdlBoolStructRewriter();
        await Assert.That(PostProcessFixture.Rewrite("", rewriter)).IsEqualTo("");
        var nonmatching = PostProcessFixture.Source("nonmatching");
        await Assert.That(PostProcessFixture.Rewrite(nonmatching, rewriter)).IsEqualTo(nonmatching);
        await Assert.That(rewriter.AnyChanges).IsFalse();
        var expected = PostProcessFixture.Source("boolStructExpected");
        await Assert.That(PostProcessFixture.Rewrite(expected, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsFalse();
    }

    [Test]
    [Arguments("public enum SDL_bool : uint { SDL_FALSE = 0, SDL_TRUE = 1, }")]
    [Arguments("public enum SDL_bool { SDL_FALSE = 0, SDL_TRUE = 2, }")]
    [Arguments("public enum SDL_bool { SDL_TRUE = 1, SDL_FALSE = 0, }")]
    [Arguments("public enum SDL_bool { SDL_FALSE, SDL_TRUE, }")]
    [Arguments("[System.Flags] public enum SDL_bool { SDL_FALSE = 0, SDL_TRUE = 1, }")]
    public async Task VisitEnumDeclaration_Should_Refuse_An_SDL_bool_Enum_With_Another_Shape(string declaration)
    {
        var rewriter = new SdlBoolStructRewriter();
        var exception = Assert.Throws<InvalidOperationException>(() => PostProcessFixture.Rewrite($"namespace SDL2 {{ {declaration} }}", rewriter));
        await Assert.That(exception.Message).IsEqualTo(
            $"bool-struct: SDL_bool must be an int enum with exactly SDL_FALSE = 0 and SDL_TRUE = 1; found '{declaration}'.");
    }
}
