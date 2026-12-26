using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class StripVarargsRewriterTests
{
    [Test]
    public async Task VisitMethodDeclaration_Should_Remove_Varargs_And_Preserve_The_Fixed_Prefix()
    {
        var source = PostProcessFixture.Source("varargsSource");
        var output = PostProcessFixture.RewriteToLf(source, new StripVarargsRewriter(["SDL_Log"]));
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("varargsExpected"));
    }

    [Test]
    public async Task VisitMethodDeclaration_Should_Preserve_Empty_Nonmatching_Trivia_And_Repeated_Output()
    {
        var rewriter = new StripVarargsRewriter(["SDL_Log"]);
        await Assert.That(PostProcessFixture.Rewrite("", rewriter)).IsEqualTo("");
        var nonmatching = PostProcessFixture.Source("nonmatching");
        await Assert.That(PostProcessFixture.Rewrite(nonmatching, rewriter)).IsEqualTo(nonmatching);
        var output = PostProcessFixture.RewriteToLf(PostProcessFixture.Source("varargsTrivia"), rewriter);
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("varargsTriviaExpected"));
        rewriter.Reset();
        await Assert.That(PostProcessFixture.Rewrite(output, rewriter)).IsEqualTo(output);
    }

    [Test]
    public async Task VisitClassDeclaration_Should_Map_A_Rostered_Variadic_To_A_Preformatted_Method()
    {
        var rewriter = new StripVarargsRewriter(["SDL_SetError", "SDL_LogMessage"]);
        var output = PostProcessFixture.RewriteToLf(PostProcessFixture.Source("preformattedSource"), rewriter);
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("preformattedExpected"));
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }

    [Test]
    public async Task VisitClassDeclaration_Should_Refuse_A_Variadic_Outside_The_Roster()
    {
        var rewriter = new StripVarargsRewriter(["SDL_SetError"]);
        var error = Assert.Throws<InvalidOperationException>(() => PostProcessFixture.Rewrite(PostProcessFixture.Source("preformattedSource"), rewriter));
        await Assert.That(error.Message).IsEqualTo(
            "strip-varargs: variadic 'SDL_LogMessage' has no preformatted contract; exclude it or add it to preformatted_functions.");
    }

    [Test]
    public async Task VisitClassDeclaration_Should_Refuse_A_Prefix_Without_A_Byte_Pointer_Format()
    {
        foreach (var fixture in new[] { "varargsWithoutFormat", "varargsWithoutPrefix" })
        {
            var rewriter = new StripVarargsRewriter(["SDL_Count"]);
            var error = Assert.Throws<InvalidOperationException>(() => PostProcessFixture.Rewrite(PostProcessFixture.Source(fixture), rewriter));
            await Assert.That(error.Message).IsEqualTo("strip-varargs: 'SDL_Count' must end its fixed prefix with a byte* format.");
        }
    }
}
