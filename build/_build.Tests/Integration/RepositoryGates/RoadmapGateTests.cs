using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

[GitWorkTreeOnly]
public sealed partial class RoadmapGateTests
{
    [Test]
    public async Task Roadmap_Should_Link_The_Board_And_Name_No_Single_Issue()
    {
        var roadmap = RepositoryFiles.ReadText("docs/ROADMAP.md")!;

        await Assert.That(roadmap).Contains("](https://github.com/orgs/janset2d/projects/1)");
        await Assert.That(SingleIssue().Matches(roadmap).Select(match => match.Value))
            .IsEmpty()
            .Because("the issue says what is missing and the project board when it comes; a list here would be a second copy");
    }

    [GeneratedRegex(@"(/issues/|#)[1-9]\d*", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex SingleIssue();
}
