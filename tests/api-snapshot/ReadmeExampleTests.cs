using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Janset.SDL2.ApiSnapshot;

public sealed partial class ReadmeExampleTests
{
    private const string ImplicitUsings = "global using System; global using System.IO; global using System.Linq; "
        + "global using System.Collections.Generic; global using System.Threading; global using System.Threading.Tasks;";

    [Test]
    public async Task Examples_Should_Compile(CancellationToken ct)
    {
        using var reader = new StreamReader(typeof(ReadmeExampleTests).Assembly.GetManifestResourceStream("README.md")!);
        var readme = await reader.ReadToEndAsync(ct);
        var examples = Example().Matches(readme).Select(match => match.Groups["code"].Value).ToArray();

        // An example that shows only the using lines has no entry point.
        var framework = $"net{Environment.Version.ToString(2)}";
        var errors = examples
            .SelectMany(code => NamedGroupConsumerTests.Errors([ImplicitUsings, code], LanguageVersion.Latest, OutputKind.ConsoleApplication, framework, ct))
            .Where(error => !string.Equals(error.Id, "CS5001", StringComparison.Ordinal));

        await Assert.That(examples).IsNotEmpty();
        await Assert.That(errors).IsEmpty();
    }

    [GeneratedRegex(@"^[ \t]*```(?:csharp|cs|c#)\s*\n(?<code>.*?)^[ \t]*```", RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.ExplicitCapture, Timeout.Infinite)]
    private static partial Regex Example();
}
