using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class ElementIndexerRewriterTests
{
    [Test]
    public async Task VisitIndexerDeclaration_Should_Check_The_Index_And_Copy_The_Element()
    {
        var rewriter = new ElementIndexerRewriter();
        var source = FixtureLoader.Load("BindingGeneration/Generation/element-indexer.cs.txt");
        var expected = FixtureLoader.Load("BindingGeneration/Generation/element-indexer-expected.cs.txt");

        await Assert.That(PostProcessFixture.RewriteToLf(source, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }
}
