using Build.Targets.GenerateBindings.Documentation;
using Build.Targets.GenerateBindings.PostProcess;

namespace Build.Tests.Unit.Targets.GenerateBindings.Documentation;

public sealed class FriendlySentenceRulesTests
{
    /// <summary>An array knows its length, has no zero at its end and is nothing to free.</summary>
    [Test]
    [Arguments("Load all the data.", false)]
    [Arguments("Call SDL_FreeSound() to dispose of it.", true)]
    [Arguments("Its length in bytes goes to `length`.", true)]
    [Arguments("The data is null terminated.", true)]
    public async Task IsAboutMemory_Should_Name_What_An_Array_Never_Says(string sentence, bool expected)
    {
        var kinds = new Dictionary<string, FriendlyFormKind>(StringComparer.Ordinal)
        {
            ["samples"] = FriendlyFormKind.Parse("bytes(length,SDL_FreeSound)"),
            ["length"] = FriendlyFormKind.Parse("out"),
        };

        await Assert.That(new FriendlySentenceRules(kinds, ["samples"]).IsAboutMemory(sentence)).IsEqualTo(expected);
    }
}
