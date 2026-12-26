using Build.Tests.Fixtures.RepositoryGates;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.RepositoryGates;

public sealed class TestSourceRulesTests
{
    [Test]
    [Arguments("await Assert.That(xs).IsEquivalentTo(ys);", "order-blind a.cs 1")]
    [Arguments("await Assert.That(xs).IsEquivalentTo(\"CollectionOrdering\");", "order-blind a.cs 1")]
    [Arguments("await Assert.That(xs.Any(x => x > 1)).IsTrue();", "collapsed a.cs 1")]
    [Arguments("await Assert.That(xs.SequenceEqual(ys)).IsFalse();", "collapsed a.cs 1")]
    [Arguments("#if NET11_0\nawait Assert.That(xs).IsEquivalentTo(ys);\n#elif NETFRAMEWORK\nawait Assert.That(xs).IsEquivalentTo(zs);\n#endif", "order-blind a.cs 2")]
    [Arguments("await Assert.That(xs).IsEquivalentTo(ys, CollectionOrdering.Matching);", "")]
    [Arguments("await Assert.That(File.Exists(path)).IsTrue();", "")]
    [Arguments("// await Assert.That(xs).IsEquivalentTo(ys);", "")]
    public async Task Find_Should_Report_Assertions_That_Hide_Order_Or_Content(string statement, string expected)
    {
        var found = string.Join('\n', TestSourceRules.Find("a.cs", statement + "\n"));

        await Assert.That(found).IsEqualTo(expected);
    }

    [Test]
    [Arguments(800, 0)]
    [Arguments(801, 1)]
    public async Task Find_Should_Report_A_File_Over_The_Limit(int lines, int expected)
    {
        var found = TestSourceRules.Find("a.cs", string.Join('\n', Enumerable.Repeat("//", lines)) + "\n");

        await Assert.That(found).IsEquivalentTo(Enumerable.Repeat("long a.cs 1", expected), CollectionOrdering.Matching);
    }
}
