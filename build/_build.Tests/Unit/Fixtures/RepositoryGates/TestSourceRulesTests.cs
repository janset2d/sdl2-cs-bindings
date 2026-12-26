using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Unit.Fixtures.RepositoryGates;

public sealed class TestSourceRulesTests
{
    private const string AbiSuite = "spikes/binding-generators/clangsharp/tests/abi-tests/";

    [Test]
    [Arguments("xs.IsEquivalentTo(ys);", "order-blind a.cs 1")]
    [Arguments("xs?.IsEquivalentTo(ys);", "order-blind a.cs 1")]
    [Arguments("xs.IsEquivalentTo(\"CollectionOrdering\");", "order-blind a.cs 1")]
    [Arguments("xs.IsEquivalentTo(ys /* CollectionOrdering */);", "order-blind a.cs 1")]
    [Arguments("xs.IsEquivalentTo(otherCollectionOrdering);", "order-blind a.cs 1")]
    [Arguments("a.IsEquivalentTo(b); c.IsEquivalentTo(d);", "order-blind a.cs 2")]
    [Arguments("#if NET11_0\nxs.IsEquivalentTo(ys);\n#elif NETFRAMEWORK\nxs.IsEquivalentTo(zs);\n#endif", "order-blind a.cs 2")]
    [Arguments("xs.IsEquivalentTo(ys, CollectionOrdering.Matching);", "")]
    [Arguments("// xs.IsEquivalentTo(ys);", "")]
    [Arguments("var s = \"xs.IsEquivalentTo(ys);\";", "")]
    [Arguments("var s = $\"{xs.IsEquivalentTo(ys)}\";", "")]
    public async Task Find_Should_Report_An_Equivalence_That_Does_Not_Name_The_Order(string source, string expected)
    {
        await Assert.That(Found(source)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("Any")]
    [Arguments("All")]
    [Arguments("SequenceEqual")]
    [Arguments("SetEquals")]
    [Arguments("ReferenceEquals")]
    [Arguments("DeepEquals")]
    [Arguments("TrueForAll")]
    [Arguments("Exists")]
    [Arguments("Contains")]
    [Arguments("ContainsKey")]
    public async Task Find_Should_Report_Each_Question_That_An_Assertion_Reduces_To_True(string question)
    {
        await Assert.That(Found($"Assert.That(xs.{question}(x)).IsTrue();")).IsEqualTo("collapsed a.cs 1");
    }

    [Test]
    [Arguments("#if NEVER_DEFINED\nAssert . That(\n xs.Any<T>() || ys.All(x)).IsFalse();\n#endif\n", "collapsed a.cs 1")]
    [Arguments("Assert.That(xs?.Any() ?? false).IsTrue();", "collapsed a.cs 1")]
    [Arguments("// Assert.That(xs.Any()).IsTrue();", "")]
    [Arguments("var s = \"Assert.That(xs.Any()).IsTrue();\";", "")]
    [Arguments("var s = \"\"\"Assert.That(xs.Any()).IsTrue();\"\"\";", "")]
    [Arguments("var s = $\"{Assert.That(xs.Any()).IsTrue()}\";", "")]
    [Arguments("Assert.That(xs.Any()).Because(why).IsTrue();", "")]
    [Arguments("Assert.That(value).IsFalse();", "")]
    public async Task Find_Should_Report_An_Assertion_That_Reduces_A_Collection_To_True_Or_False(string source, string expected)
    {
        await Assert.That(Found(source)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("Stopwatch.StartNew();", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("Stopwatch<T>.StartNew();", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("new CancellationTokenSource(timeout);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("cts.CancelAfter(timeout);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("Task.Delay(timeout);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("new System.Threading.CancellationTokenSource(timeout);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("System.Threading.Tasks.Task.Delay(timeout, fakeTime);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("cts?.CancelAfter(timeout);", "clock " + AbiSuite + "a.cs 1")]
    [Arguments("Stopwatch watch = new Stopwatch();", "clock " + AbiSuite + "a.cs 2")]
    [Arguments("using Watch = System.Diagnostics.Stopwatch;", "")]
    [Arguments("new CancellationTokenSource();", "")]
    [Arguments("// Stopwatch.StartNew(); new CancellationTokenSource(10); cts.CancelAfter(10); Task.Delay(10);", "")]
    [Arguments("var s = \"Stopwatch.StartNew(); new CancellationTokenSource(10); cts.CancelAfter(10); Task.Delay(10);\";", "")]
    [Arguments("var s = $\"{Stopwatch.StartNew()}\";", "")]
    [Arguments("Thread.Sleep(10); task.WaitAsync(timeout); var t = TimeProvider.System;", "")]
    [Arguments("var now = DateTimeOffset.UtcNow;", "clock " + AbiSuite + "a.cs 1")]
    public async Task Find_Should_Report_A_Use_Of_The_Real_Clock_Where_No_Analyzer_Does(string source, string expected)
    {
        await Assert.That(Found(source, AbiSuite + "a.cs")).IsEqualTo(expected);
        await Assert.That(Found(source)).IsEmpty();
    }

    [Test]
    [Arguments("environment[\"dotnet_cli_home\"] = home;", "cli-home a.cs 1")]
    [Arguments("// DOTNET_CLI_HOME", "")]
    public async Task Find_Should_Report_A_Test_That_Moves_The_Dotnet_Home(string source, string expected)
    {
        await Assert.That(Found(source)).IsEqualTo(expected);
    }

    [Test]
    [Arguments(801, "\n", true, "long a.cs 1")]
    [Arguments(801, "\n", false, "long a.cs 1")]
    [Arguments(801, "\r\n", true, "long a.cs 1")]
    [Arguments(801, "\r\n", false, "long a.cs 1")]
    [Arguments(800, "\n", true, "")]
    [Arguments(800, "\n", false, "")]
    [Arguments(800, "\r\n", true, "")]
    [Arguments(800, "\r\n", false, "")]
    [Arguments(0, "", false, "")]
    public async Task Find_Should_Report_A_File_Over_The_Limit(int lines, string newline, bool finalNewline, string expected)
    {
        var source = string.Join(newline, Enumerable.Repeat("//", lines)) + (finalNewline ? newline : string.Empty);

        await Assert.That(Found(source)).IsEqualTo(expected);
    }

    private static string Found(string source, string path = "a.cs") => string.Join('\n', TestSourceRules.Find(path, source));
}
