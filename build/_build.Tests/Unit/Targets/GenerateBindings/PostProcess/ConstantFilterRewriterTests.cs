using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class ConstantFilterRewriterTests
{
    [Test]
    public async Task VisitClassDeclaration_Should_Remove_Frozen_Aliases_And_Platform_Controls()
    {
        var rewriter = new ConstantFilterRewriter();
        var output = PostProcessFixture.Rewrite(PostProcessFixture.Source("constantFilterSource"), rewriter);
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("constantFilterExpected"));
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }

    [Test]
    public async Task VisitClassDeclaration_Should_Preserve_Empty_Nonmatching_And_Repeated_Output()
    {
        var rewriter = new ConstantFilterRewriter();
        await Assert.That(PostProcessFixture.Rewrite("", rewriter)).IsEqualTo("");
        var nonmatching = PostProcessFixture.Source("constantFilterNonmatching");
        await Assert.That(PostProcessFixture.Rewrite(nonmatching, rewriter)).IsEqualTo(nonmatching);
        await Assert.That(rewriter.AnyChanges).IsFalse();
        var filtered = PostProcessFixture.Source("constantFilterExpected");
        await Assert.That(PostProcessFixture.Rewrite(filtered, rewriter)).IsEqualTo(filtered);
        await Assert.That(rewriter.AnyChanges).IsFalse();
    }

    [Test]
    public async Task VisitClassDeclaration_Should_Keep_The_Trivia_Of_Remaining_Members()
    {
        var output = PostProcessFixture.Rewrite(PostProcessFixture.Source("constantFilterTrivia"), new ConstantFilterRewriter());
        await Assert.That(output).IsEqualTo(PostProcessFixture.Source("constantFilterTriviaExpected"));
    }
}
