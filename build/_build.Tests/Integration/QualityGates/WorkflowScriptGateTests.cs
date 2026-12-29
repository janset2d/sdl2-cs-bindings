using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.QualityGates;

/// <summary>Build, test, packaging and release logic belongs to Cake or tools.cs, where it is typed, tested and runs on every machine.</summary>
[GitWorkTreeOnly]
public sealed partial class WorkflowScriptGateTests
{
    [Test]
    public async Task Workflows_Should_Leave_Logic_To_Cake()
    {
        var allowed = GateBaseline.Load("workflow-scripts.baseline").Entries;
        var found = WorkflowFiles.Paths
            .SelectMany(path => Find(path, RepositoryFiles.ReadText(path)!))
            .Concat(RepositoryFiles.Tracked.Where(path => Script().IsMatch(path)).Select(path => $"script {path}"))
            .ToHashSet(StringComparer.Ordinal);
        string[] changes = [.. found.Except(allowed, StringComparer.Ordinal), .. allowed.Except(found, StringComparer.Ordinal).Select(entry => $"gone, remove the entry: {entry}")];

        await Assert.That(changes).IsEmpty().Because(
            "logic: move the if or the loop into a Cake target or tools.cs, or give the step an if: of the workflow. " +
            "language: a workflow speaks bash or pwsh, a program is C#. script: write it in Cake or tools.cs.\n" + string.Join('\n', changes));
    }

    [Test]
    [Arguments("run: |\n    for f in *; do\n      echo $f\n    done", "logic w.yml Step")]
    [Arguments("shell: pwsh\n  run: |\n    $a = 1\n    foreach ($x in $a) { $x }", "logic w.yml Step")]
    [Arguments("run: true; if [ -f x ]; then echo x; fi", "logic w.yml Step")]
    [Arguments("shell: python -I {0}\n  run: |\n    print(1)", "language w.yml Step")]
    [Arguments("run: python3 -c 'print(1)'", "language w.yml Step")]
    [Arguments("if: failure()\n  run: >\n    dotnet test\n    --timeout 8m", "")]
    [Arguments("run: |\n    # for every system\n    echo \"one for all\"", "")]
    public async Task A_Step_Should_Be_Read_As_Written(string step, string expected)
    {
        ArgumentNullException.ThrowIfNull(step);
        var text = "steps:\n- name: Step\n  " + step + "\n- name: Next\n  uses: ./x\n";

        await Assert.That(string.Join('\n', Find("w.yml", text))).IsEqualTo(expected);
    }

    private static IEnumerable<string> Find(string path, string text)
    {
        foreach (var step in Step().Matches(text.ReplaceLineEndings("\n")).Select(match => match.Value))
        {
            var name = StepName().Match(step) is { Success: true } match ? match.Groups["name"].Value.Trim() : "(no name)";

            if (Logic().IsMatch(RunOf(step)))
            {
                yield return $"logic {path} {name}";
            }

            if (Language().IsMatch(step))
            {
                yield return $"language {path} {name}";
            }
        }
    }

    /// <summary>The value of the run key: its own line and every deeper one below it.</summary>
    private static string RunOf(string step)
    {
        var lines = step.Split('\n').SkipWhile(line => !RunKey().IsMatch(line)).ToArray();

        if (lines.Length == 0)
        {
            return string.Empty;
        }

        var key = RunKey().Match(lines[0]);
        var body = lines.Skip(1).TakeWhile(line => string.IsNullOrWhiteSpace(line) || line.Length - line.TrimStart().Length > key.Groups["lead"].Length);
        return string.Join('\n', body.Prepend(lines[0][key.Length..]));
    }

    [GeneratedRegex(@"^(?!external/).*\.(sh|bash|ps1|psm1|bat|cmd|py)$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Script();

    [GeneratedRegex(@"^(?<indent>[ ]*)- .*\n(\k<indent>[ ]+.*\n|[ ]*\n)*", RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex Step();

    [GeneratedRegex(@"^[ -]*name:(?<name>.*)$", RegexOptions.Multiline, 1000)]
    private static partial Regex StepName();

    [GeneratedRegex("^(?<lead>[ ]*(- )?)run:", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex RunKey();

    [GeneratedRegex(@"(^[ ]*|[;&|][ ]*)(if|for|foreach|while|until|case|switch|function)\b", RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex Logic();

    [GeneratedRegex(@"shell:[ ]*(?!bash|pwsh)\S|\b(python3?|node|perl|ruby)[ ]+-[-\w]*[ce]\b", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Language();
}
