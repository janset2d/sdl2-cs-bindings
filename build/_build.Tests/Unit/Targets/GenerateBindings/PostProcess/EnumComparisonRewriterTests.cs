using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class EnumComparisonRewriterTests
{
    [Test]
    [Arguments("((X) >> 24) == SDL_PIXELTYPE_INDEX1", "(int)((X) >> 24) == (int)SDL_PIXELTYPE_INDEX1")]
    [Arguments("X == ONE || X == TWO", "(int)X == (int)ONE || (int)X == (int)TWO")]
    [Arguments("X == Y", "X == Y")]
    [Arguments("X == limit", "X == limit")]
    [Arguments("(X & 256) == 0", "(X & 256) == 0")]
    [Arguments("X != 0 && X < ONE", "X != 0 && X < ONE")]
    public async Task VisitBinaryExpression_Should_Compare_An_Enumerator_As_An_Integer(string body, string expected)
    {
        var rewriter = new EnumComparisonRewriter();

        var output = PostProcessFixture.Rewrite(Method(body), rewriter);

        await Assert.That(output).IsEqualTo(Method(expected));
        await Assert.That(rewriter.AnyChanges).IsEqualTo(!string.Equals(body, expected, StringComparison.Ordinal));
    }

    private static string Method(string body) => $"class SDL {{ static bool Is(uint X, uint Y) {{ ulong limit = 1; return {body}; }} }}";
}
