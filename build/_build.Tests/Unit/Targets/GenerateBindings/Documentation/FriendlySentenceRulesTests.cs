using Build.Targets.GenerateBindings.Documentation;
using Build.Targets.GenerateBindings.PostProcess;

namespace Build.Tests.Unit.Targets.GenerateBindings.Documentation;

public sealed class FriendlySentenceRulesTests
{
    /// <summary>An array knows its length, has no zero at its end and is nothing to free.</summary>
    [Test]
    [Arguments("Load all the data.", "Load all the data.")]
    [Arguments("The data should be freed with SDL_free().", "")]
    [Arguments("Call SDL_FreeSound() to dispose of it.", "")]
    [Arguments("Its length in bytes goes to `length`.", "")]
    [Arguments("The data is null terminated.", "")]
    public async Task InBody_Should_Drop_What_Is_Only_True_For_The_Memory_Of_SDL(string sentence, string expected)
    {
        var kinds = new Dictionary<string, FriendlyFormKind>(StringComparer.Ordinal)
        {
            ["samples"] = FriendlyFormKind.Parse("bytes(length,SDL_FreeSound)"),
            ["length"] = FriendlyFormKind.Parse("out"),
        };

        await Assert.That(new FriendlySentenceRules(kinds, ["samples"]).InBody(sentence)).IsEqualTo(expected);
    }
}
