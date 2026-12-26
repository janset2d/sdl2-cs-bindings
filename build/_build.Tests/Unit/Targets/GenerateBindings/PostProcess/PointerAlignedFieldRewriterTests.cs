using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class PointerAlignedFieldRewriterTests
{
    [Test]
    public async Task VisitStructDeclaration_Should_Put_64_Bit_Fields_Behind_Pointer_Aligned_Storage()
    {
        var rewriter = new PointerAlignedFieldRewriter();
        var source = FixtureLoader.Load("BindingGeneration/Generation/pointer-aligned.cs.txt");
        var expected = FixtureLoader.Load("BindingGeneration/Generation/pointer-aligned-expected.cs.txt");

        await Assert.That(PostProcessFixture.RewriteToLf(source, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }
}
