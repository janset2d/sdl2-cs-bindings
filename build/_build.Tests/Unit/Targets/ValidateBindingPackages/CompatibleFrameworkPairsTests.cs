using Build.Targets.ValidateBindingPackages;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.ValidateBindingPackages;

public sealed class CompatibleFrameworkPairsTests
{
    [Test]
    public async Task Derive_Should_Pair_Each_Framework_With_Its_Nearest_Compatible_Asset()
    {
        var pairs = CompatibleFrameworkPairs.Derive(["net11.0", "net472", "net10.0", "netstandard2.0"]);

        await Assert.That(pairs)
            .IsEquivalentTo([("netstandard2.0", "net472"), ("netstandard2.0", "net10.0"), ("net10.0", "net11.0")], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Derive_Should_Return_No_Pair_For_A_Single_Framework()
    {
        var pairs = CompatibleFrameworkPairs.Derive(["net10.0"]);

        await Assert.That(pairs).IsEmpty();
    }
}
