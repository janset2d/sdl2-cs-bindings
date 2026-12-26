using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Tests.Fixtures.RepositoryGates;

/// <summary>Finds test code that can pass for the wrong reason or report a failure without its cause.</summary>
internal static class TestSourceRules
{
    public const string OrderBlind = "order-blind";
    public const string Collapsed = "collapsed";
    public const string Long = "long";

    private const int MaximumLines = 800;

    /// <summary>The parser sees code under an <c>#if</c> only with the symbols of a framework that compiles it.</summary>
    private static readonly CSharpParseOptions[] Frameworks =
    [
        CSharpParseOptions.Default.WithPreprocessorSymbols(
            "NET", "NET5_0_OR_GREATER", "NET6_0_OR_GREATER", "NET10_0", "NET10_0_OR_GREATER", "NET11_0", "NET11_0_OR_GREATER"),
        CSharpParseOptions.Default.WithPreprocessorSymbols("NETFRAMEWORK", "NET472"),
    ];

    private static readonly string[] CollectionQuestions =
        ["All", "Any", "Contains", "ContainsKey", "SequenceEqual", "SetEquals", "TrueForAll"];

    /// <summary>One entry for each broken rule and file, with the number of places: <c>rule path count</c>.</summary>
    public static IEnumerable<string> Find(string path, string source)
    {
        var calls = Frameworks
            .SelectMany(options => SyntaxFactory.ParseCompilationUnit(source, options: options).DescendantNodes())
            .OfType<InvocationExpressionSyntax>()
            .DistinctBy(call => call.Span)
            .ToArray();
        (string Rule, int Count)[] findings =
        [
            (OrderBlind, calls.Count(IsOrderBlind)),
            (Collapsed, calls.Count(IsCollapsed)),
            (Long, source.TrimEnd().Split('\n').Length > MaximumLines ? 1 : 0),
        ];

        return findings.Where(finding => finding.Count > 0).Select(finding => $"{finding.Rule} {path} {finding.Count}");
    }

    private static bool IsOrderBlind(InvocationExpressionSyntax call) => NameOf(call) == "IsEquivalentTo"
        && !call.ArgumentList.DescendantNodes().OfType<IdentifierNameSyntax>().Any(name => name.Identifier.ValueText == "CollectionOrdering");

    /// <summary>A failure of <c>Assert.That(items.Any(…)).IsTrue()</c> reports only "false", not the items.</summary>
    private static bool IsCollapsed(InvocationExpressionSyntax call) => NameOf(call) is "IsTrue" or "IsFalse"
        && call.Expression is MemberAccessExpressionSyntax { Expression: InvocationExpressionSyntax assertion }
        && NameOf(assertion) == "That"
        && assertion.ArgumentList.Arguments is [{ Expression: InvocationExpressionSyntax question }]
        && CollectionQuestions.Contains(NameOf(question), StringComparer.Ordinal);

    private static string NameOf(InvocationExpressionSyntax call) =>
        call.Expression is MemberAccessExpressionSyntax member ? member.Name.Identifier.ValueText : string.Empty;
}
