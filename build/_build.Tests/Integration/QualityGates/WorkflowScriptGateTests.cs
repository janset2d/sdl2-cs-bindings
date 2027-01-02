using System.Text.RegularExpressions;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.QualityGates;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.QualityGates;

/// <summary>Build, test, packaging and release logic belongs to Cake, where it is typed, tested and runs on every machine.</summary>
[GitWorkTreeOnly]
public sealed partial class WorkflowScriptGateTests
{
    [Test]
    public async Task Workflows_Should_Leave_Logic_To_Cake()
    {
        var allowed = GateBaseline.Load("workflow-scripts.baseline").Entries;
        var found = WorkflowFiles.Paths
            .SelectMany(path => Find(path, RepositoryFiles.ReadText(path)!))
            .Concat(RepositoryFiles.Tracked.Where(path => !path.StartsWith("external/", StringComparison.Ordinal) && Script().IsMatch(path)).Select(path => $"script {path}"))
            .GroupBy(entry => entry, StringComparer.Ordinal)
            .Select(same => same.Count() == 1 ? same.Key : $"{same.Key} ({same.Count()} times)")
            .ToHashSet(StringComparer.Ordinal);
        string[] changes = [.. found.Except(allowed, StringComparer.Ordinal), .. allowed.Except(found, StringComparer.Ordinal).Select(entry => $"gone, remove the entry: {entry}")];

        await Assert.That(changes).IsEmpty().Because(
            "logic: move the if or the loop into a Cake target, or give the step an if: of the workflow. " +
            "language: a workflow speaks bash or pwsh, a program is C#. script: write it in Cake, or in tools.cs when only local work needs it.\n" + string.Join('\n', changes));
    }

    [Test]
    [Arguments("run: |\n    for f in *; do\n      echo $f\n    done", "logic w.yml Step")]
    [Arguments("shell: pwsh\n  run: |\n    $a = 1\n    foreach ($x in $a) { $x }", "logic w.yml Step")]
    [Arguments("run: true; if [ -f x ]; then echo x; fi", "logic w.yml Step")]
    [Arguments("shell: python -I {0}\n  run: |\n    print(1)", "language w.yml Step")]
    [Arguments("run: python3 -c 'print(1)'", "language w.yml Step")]
    [Arguments("run: 'If ($a) { $b }'", "logic w.yml Step")]
    [Arguments("shell: pwsh\n  run: 1..3 | ForEach-Object { $_ }", "logic w.yml Step")]
    [Arguments("run: |\n    [[ -f x ]] && echo x", "logic w.yml Step")]
    [Arguments("run: |\n    python3 - <<'X'\n    print(1)\n    X", "language w.yml Step")]
    [Arguments("shell: \"bash\"\n  run: brew update || true; echo python3-jinja2", "")]
    [Arguments("if: failure()\n  run: >\n    dotnet test\n    --timeout 8m", "")]
    [Arguments("run: |\n    # for every system\n    echo \"one for all\"", "")]
    public async Task A_Step_Should_Be_Read_As_Written(string step, string expected)
    {
        ArgumentNullException.ThrowIfNull(step);
        var text = "steps:\n- name: Step\n  " + step + "\n-  run: echo x\ndefaults:\n  run:\n    shell: bash\n";

        await Assert.That(string.Join('\n', Find("w.yml", text))).IsEqualTo(expected);
    }

    /// <summary>A workflow by its lines: enough for the keys name, run and shell, and no parser of YAML or of a shell.</summary>
    private static IEnumerable<string> Find(string path, string text)
    {
        var lines = text.ReplaceLineEndings("\n").Split('\n');
        var name = "(no name)";
        var column = 0;

        var index = 0;

        while (index < lines.Length)
        {
            if (Key().Match(lines[index++]) is not { Success: true } key)
            {
                continue;
            }

            var lead = key.Groups["lead"].Length;
            var value = key.Groups["value"].Value.Trim();
            (name, column) = key.Groups["item"].Success ? ("(no name)", lead) : (name, column);

            switch (key.Groups["key"].Value)
            {
                case "name" when lead == column:
                    name = value;
                    break;
                case "shell" when !Shell().IsMatch(value):
                    yield return $"language {path} {name}";
                    break;
                case "run" when value.Length > 0:
                    var body = lines.Skip(index).TakeWhile(line => string.IsNullOrWhiteSpace(line) || line.Length - line.TrimStart().Length > lead).ToArray();
                    var script = string.Join('\n', body.Prepend(value.TrimStart('\'', '"')).Where(line => !line.TrimStart().StartsWith('#', StringComparison.Ordinal)));
                    index += body.Length;

                    if (Logic().IsMatch(script))
                    {
                        yield return $"logic {path} {name}";
                    }

                    if (Interpreter().IsMatch(script))
                    {
                        yield return $"language {path} {name}";
                    }

                    break;
            }
        }
    }

    [GeneratedRegex(@"\.(sh|bash|ps1|psm1|bat|cmd|py|pl|rb)$", RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout.Infinite)]
    private static partial Regex Script();

    [GeneratedRegex("^(?<lead>[ ]*(?<item>-[ ]+)?)(?<key>[\\w-]+):(?<value>( .*)?)$", RegexOptions.ExplicitCapture, Timeout.Infinite)]
    private static partial Regex Key();

    [GeneratedRegex("^[\"']?(bash|pwsh)[\"']?([ ]+#.*)?$", RegexOptions.ExplicitCapture, Timeout.Infinite)]
    private static partial Regex Shell();

    [GeneratedRegex(
        @"(^[ ]*|[;&|(][ ]*)((if|for|foreach|while|until|case|switch|function|xargs)\b|\[\[? |test )",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout.Infinite)]
    private static partial Regex Logic();

    [GeneratedRegex(
        @"(^[ ]*|[;&|(][ ]*)(python[0-9.]*|node|perl|ruby)(?![-\w])",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout.Infinite)]
    private static partial Regex Interpreter();
}
