using Build.Tests.Fixtures.RepositoryGates;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Fixtures.RepositoryGates;

public sealed class MirrorRuleTests
{
    [Test]
    [Arguments("build/_build.Tests/Unit/", "build/_build/")]
    [Arguments("build/_build.Tests/Unit/Fixtures/", "build/_build.Tests/Fixtures/")]
    public async Task Find_Should_Name_The_Folder_Of_The_Subject(string mirror, string source)
    {
        var found = MirrorRule.Find(["build/_build.Tests/Unit/Wrong/XTests.cs", $"{source}Right/X.Part.cs", $"{source}Right/X.Other.cs"]);

        await Assert.That(found).IsEquivalentTo([$"mirror build/_build.Tests/Unit/Wrong/XTests.cs belongs in {mirror}Right/"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("Right", "Right", "Right")]
    [Arguments("Wrong", "Right", "Other")]
    public async Task Find_Should_Accept_The_Folder_Of_The_Subject_And_A_Subject_In_Two_Folders(string testFolder, string firstHome, string secondHome)
    {
        var found = MirrorRule.Find(
        [
            $"build/_build.Tests/Unit/{testFolder}/XTests.cs", $"build/_build/{firstHome}/X.cs", $"build/_build/{secondHome}/X.Part.cs",
            "build/_build.Tests/Unit/UnknownTests.cs",
        ]);

        await Assert.That(found).IsEmpty();
    }
}
