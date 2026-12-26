using Build.Tests.Fixtures.QualityGates;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Fixtures.QualityGates;

public sealed class SuppressionShapeTests
{
    private const string Source = "src/P/A.cs";
    private const string Lowered = "dotnet_diagnostic.CA1000.severity = none";
    private const string Raised = "dotnet_diagnostic.CA1000.severity = error";
    private const string Pragma = "#pragma warning disable CA1000\ninternal sealed class A;";
    private const string Overlap = $"{Source}: CA1000 is suppressed through editorconfig, pragma";
    private const string NoWarn = "<Project><PropertyGroup><NoWarn>CA1000</NoWarn></PropertyGroup></Project>";

    [Test]
    [Arguments("[src/P/A.cs]\n" + Lowered, Overlap)]
    [Arguments("[*.cs]\n" + Lowered, Overlap)]
    [Arguments("[src/Q/B.cs]\n" + Lowered, "")]
    [Arguments("[*.cs]\n" + Lowered + "\n[src/P/A.cs]\n" + Raised, "")]
    public async Task FindOverlaps_Should_Resolve_The_Analyzer_Configuration_As_The_Build_Does(string config, string expected)
    {
        var overlaps = SuppressionShape.FindOverlaps([(".editorconfig", config), (Source, Pragma), ("src/Q/B.cs", "internal sealed class B;")]);

        await Assert.That(string.Join('\n', overlaps)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("", Pragma, $"{Source}: CA1000 is suppressed through globalconfig, pragma")]
    [Arguments("[*.cs]\n" + Lowered, "internal sealed class A;", $"{Source}: CA1000 is suppressed through editorconfig, globalconfig")]
    [Arguments("[*.cs]\n" + Raised, Pragma, "")]
    public async Task FindOverlaps_Should_Let_The_Setting_Of_A_File_Win_Over_A_Global_One(string config, string source, string expected)
    {
        var overlaps = SuppressionShape.FindOverlaps(
            [(".globalconfig", "is_global = true\ndotnet_diagnostic.ca1000.severity = none"), (".editorconfig", config), (Source, source)]);

        await Assert.That(string.Join('\n', overlaps)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("src/P/P.csproj", Source)]
    [Arguments("src/P/P.csproj", "src/P/Nested/A.cs")]
    [Arguments("src/Directory.Build.props", Source)]
    [Arguments("build/msbuild/Assets.targets", Source)]
    public async Task FindOverlaps_Should_Reach_The_Files_Of_A_Warning_List(string list, string source)
    {
        var overlaps = SuppressionShape.FindOverlaps([(list, NoWarn), (source, Pragma)]);

        await Assert.That(overlaps).IsEquivalentTo([$"{source}: CA1000 is suppressed through no-warn, pragma"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task FindOverlaps_Should_Leave_The_Files_Of_Another_Project_Alone()
    {
        await Assert.That(SuppressionShape.FindOverlaps([("src/P/P.csproj", NoWarn), ("src/Q/B.cs", Pragma)])).IsEmpty();
    }

    [Test]
    [Arguments("../Shared/**/*.cs")]
    [Arguments("../Shared/*Harness*.cs")]
    public async Task FindOverlaps_Should_Reach_A_File_That_A_Project_Links_From_Another_Folder(string include)
    {
        var project = NoWarn.Replace("</Project>", $"<ItemGroup><Compile Include=\"{include}\" /></ItemGroup></Project>", StringComparison.Ordinal);

        var overlaps = SuppressionShape.FindOverlaps([("tests/P/P.csproj", project), ("tests/Shared/Harness/X.cs", Pragma)]);

        await Assert.That(overlaps).IsEquivalentTo(["tests/Shared/Harness/X.cs: CA1000 is suppressed through no-warn, pragma"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task FindOverlaps_Should_Match_A_Numeric_Pragma_And_A_Prefixed_Warning_List_Entry()
    {
        var overlaps = SuppressionShape.FindOverlaps(
        [
            ("src/P/P.csproj", NoWarn.Replace("CA1000", "CS0618", StringComparison.Ordinal)),
            (Source, Pragma.Replace("CA1000", "618", StringComparison.Ordinal)),
        ]);

        await Assert.That(overlaps).IsEquivalentTo([$"{Source}: CS0618 is suppressed through no-warn, pragma"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task FindOverlaps_Should_Report_A_Slopwatch_Suppression_That_The_Baseline_Also_Covers()
    {
        var overlaps = SuppressionShape.FindOverlaps(
        [
            (Source, "internal sealed class A\n{\n    [SlopwatchSuppress(\"SW003\", \"r\")]\n    public void M() { }\n}"),
            (".slopwatch/baseline.json", $$"""{ "entries": [{ "hash": "9f2c", "ruleId": "SW003", "filePath": "{{Source}}" }] }"""),
        ]);

        await Assert.That(overlaps).IsEquivalentTo([$"{Source}: SW003 is suppressed through slopwatch-baseline, slopwatch-suppress"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("[src/Here.cs]\n[src/Here.cs]", ".editorconfig: [src/Here.cs] is declared twice")]
    [Arguments("[src/Here.cs]\n[src/Gone.cs]", ".editorconfig: [src/Gone.cs] matches no file")]
    [Arguments("[Here.cs]\n[Gone.cs]", ".editorconfig: [Gone.cs] matches no file")]
    [Arguments("[src/{Here,Gone}.cs]", ".editorconfig: [src/{Here,Gone}.cs] matches no file through 'src/Gone.cs'")]
    [Arguments("[{Top.cs,src/Here.cs}]", ".editorconfig: [{Top.cs,src/Here.cs}] matches no file through 'Top.cs'")]
    [Arguments("[*.sh]\n[**/*.ps1]", ".editorconfig: [**/*.ps1] matches no file")]
    [Arguments("[src/**/*.cs]", "")]
    public async Task FindIdleSections_Should_Name_Each_Section_That_Repeats_Or_Reaches_Nothing(string config, string expected)
    {
        var sections = SuppressionShape.FindIdleSections([(".editorconfig", config), ("src/Here.cs", ""), ("src/Deep/Er/Here.cs", ""), ("deep/Top.cs", "")]);

        await Assert.That(string.Join('\n', sections)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("{a,{b,c}}/x.cs", "a/x.cs b/x.cs c/x.cs")]
    [Arguments("src/{{Here,Gone}}.cs", "src/{Here}.cs src/{Gone}.cs")]
    [Arguments("src/{1..3}.cs", "src/{1..3}.cs")]
    [Arguments(@"src/\{a,b\}.cs", @"src/\{a,b\}.cs")]
    [Arguments("src/[{a,b}].cs", "src/[{a,b}].cs")]
    public async Task ExpandAlternatives_Should_Expand_Each_Group_With_A_Comma(string glob, string expected)
    {
        ArgumentNullException.ThrowIfNull(glob);

        await Assert.That(string.Join(' ', SuppressionShape.ExpandAlternatives(glob))).IsEqualTo(expected);
    }
}
