using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Build.Tests.Fixtures.RepositoryGates;

/// <summary>Finds test code that can pass for the wrong reason or report a failure without its cause.</summary>
internal static class TestSourceRules
{
    public const string OrderBlind = "order-blind";
    public const string Collapsed = "collapsed";
    public const string Clock = "clock";
    public const string CliHome = "cli-home";
    public const string Long = "long";

    private const int MaximumLines = 800;

    /// <summary>The analyzer bans the clock by symbol in every other test project. This one is exempt for the deadline of a child process.</summary>
    private const string WithoutClockBan = "spikes/binding-generators/clangsharp/tests/abi-tests/";

    /// <summary>In two parts, so that this file does not report itself.</summary>
    private const string CliHomeVariable = "DOTNET_CLI" + "_HOME";

    private static readonly string[] Questions =
        ["Any", "All", "SequenceEqual", "SetEquals", "ReferenceEquals", "DeepEquals", "TrueForAll", "Exists", "Contains", "ContainsKey"];

    /// <summary>One entry for each broken rule and file, with the number of places: <c>rule path count</c>.</summary>
    public static IEnumerable<string> Find(string path, string source)
    {
        var text = SourceText.From(source);
        var nodes = Regions(text).SelectMany(Nodes).ToArray();
        var lines = text.Lines.Count - (text.Lines[^1].Span.IsEmpty ? 1 : 0);
        (string Rule, int Count)[] findings =
        [
            (OrderBlind, nodes.OfType<InvocationExpressionSyntax>().Count(IsOrderBlind)),
            (Collapsed, nodes.OfType<InvocationExpressionSyntax>().Count(IsCollapsed)),
            (Clock, path.StartsWith(WithoutClockBan, StringComparison.Ordinal) ? nodes.Count(ReadsTheClock) : 0),
            (CliHome, nodes.OfType<LiteralExpressionSyntax>().Count(literal => string.Equals(literal.Token.ValueText, CliHomeVariable, StringComparison.OrdinalIgnoreCase))),
            (Long, lines > MaximumLines ? 1 : 0),
        ];

        return findings.Where(finding => finding.Count > 0).Select(finding => $"{finding.Rule} {path} {finding.Count}");
    }

    /// <summary>The parser keeps the code of an inactive <c>#if</c> as text, so that text is parsed as well.</summary>
    private static IEnumerable<SyntaxNode> Regions(SourceText text)
    {
        var root = CSharpSyntaxTree.ParseText(text).GetCompilationUnitRoot();
        var inactive = root.DescendantTrivia().Where(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia));

        return inactive.SelectMany(trivia => Regions(SourceText.From(trivia.ToString()))).Prepend(root);
    }

    private static IEnumerable<SyntaxNode> Nodes(SyntaxNode node) =>
        node.DescendantNodes(child => child is not LiteralExpressionSyntax and not InterpolatedStringExpressionSyntax);

    private static bool IsOrderBlind(InvocationExpressionSyntax call) =>
        call.Expression is MemberAccessExpressionSyntax or MemberBindingExpressionSyntax
        && NameOf(call.Expression) == "IsEquivalentTo"
        && !Nodes(call.ArgumentList).OfType<SimpleNameSyntax>().Any(name => name.Identifier.ValueText == "CollectionOrdering");

    /// <summary>A failure of <c>Assert.That(items.Any(…)).IsTrue()</c> reports only "false", not the items.</summary>
    private static bool IsCollapsed(InvocationExpressionSyntax call) =>
        call.Expression is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "Assert" }, Name.Identifier.ValueText: "That" }
        && call.Parent is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "IsTrue" or "IsFalse", Parent: InvocationExpressionSyntax }
        && Nodes(call.ArgumentList).OfType<InvocationExpressionSyntax>().Any(question => Questions.Contains(NameOf(question.Expression), StringComparer.Ordinal));

    private static bool ReadsTheClock(SyntaxNode node) => node switch
    {
        SimpleNameSyntax { Identifier.ValueText: "Stopwatch" } => !node.Ancestors().OfType<UsingDirectiveSyntax>().Any(),
        MemberAccessExpressionSyntax { Name.Identifier.ValueText: "UtcNow" } => true,
        ObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: > 0 } creation => NameOf(creation.Type) == "CancellationTokenSource",
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Delay" } delay } => NameOf(delay.Expression) == "Task",
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax or MemberBindingExpressionSyntax } call => NameOf(call.Expression) == "CancelAfter",
        _ => false,
    };

    private static string NameOf(ExpressionSyntax expression) => expression switch
    {
        MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText,
        MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax alias => alias.Name.Identifier.ValueText,
        SimpleNameSyntax name => name.Identifier.ValueText,
        _ => string.Empty,
    };
}
