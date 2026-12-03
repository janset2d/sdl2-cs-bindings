using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class FixedBufferRewriterTests
{
    [Test]
    public async Task VisitStructDeclaration_Should_Emit_A_Fixed_Buffer_For_A_Primitive_InlineArray()
    {
        var rewriter = new FixedBufferRewriter();
        var source = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-primitive.cs.txt");
        var expected = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-primitive-expected.cs.txt");
        await Assert.That(PostProcessFixture.Rewrite(source, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }

    [Test]
    public async Task VisitStructDeclaration_Should_Emit_An_Element_Wrapper_For_A_Struct_InlineArray()
    {
        var rewriter = new FixedBufferRewriter();
        var source = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-struct.cs.txt");
        var expected = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-struct-expected.cs.txt");
        await Assert.That(PostProcessFixture.Rewrite(source, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsTrue();
    }

    [Test]
    public async Task VisitStructDeclaration_Should_Preserve_Empty_Nonmatching_And_Repeated_Output()
    {
        var rewriter = new FixedBufferRewriter();
        var source = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-primitive.cs.txt");
        var expected = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-primitive-expected.cs.txt");
        var rewritten = PostProcessFixture.Rewrite(source, rewriter);
        rewriter.Reset();

        await Assert.That(PostProcessFixture.Rewrite("", rewriter)).IsEqualTo("");
        await Assert.That(rewriter.AnyChanges).IsFalse();

        var nonmatching = FixtureLoader.Load("BindingGeneration/Generation/fixed-buffer-nonmatching.cs.txt");
        await Assert.That(PostProcessFixture.Rewrite(nonmatching, rewriter)).IsEqualTo(nonmatching);
        await Assert.That(rewriter.AnyChanges).IsFalse();

        await Assert.That(PostProcessFixture.Rewrite(rewritten, rewriter)).IsEqualTo(expected);
        await Assert.That(rewriter.AnyChanges).IsFalse();
    }
}
