using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Writes the XML documentation of one member.</summary>
internal static class MemberDocumentation
{
    /// <param name="sections">What the member says.</param>
    /// <param name="member">The member as the last pass leaves it.</param>
    /// <param name="link">The <c>cref</c> of a C name, or nothing when the family has no such name.</param>
    /// <param name="name">The C name of the member. It gets no link to itself.</param>
    public static string Render(CommentSections sections, MemberDeclarationSyntax member, Func<string, string?> link, string name)
    {
        var markup = new CommentMarkup(target => target == name ? null : link(target));
        var body = markup.Blocks(sections.Body).ToArray();
        var own = DocumentedMember.OwnText(member).Select(text => $"<para>{text}</para>");
        var remarks = own.Concat(body.Skip(1)).Concat(sections.Closing.SelectMany(markup.Blocks)).ToArray();
        var parts = new List<string> { Tag("summary", markup.Text(MarkdownBlock.Join(MarkdownBlock.Split(sections.Body).Take(1)))) };

        foreach (var parameter in DocumentedMember.Parameters(member)?.Parameters.Select(parameter => parameter.Identifier.ValueText) ?? [])
        {
            if (sections.Parameters.GetValueOrDefault(parameter) is { Length: > 0 } text)
            {
                parts.Add(Tag("param", markup.Text(text), $" name=\"{parameter}\""));
            }
        }

        if (sections.Returns.Length > 0)
        {
            parts.Add(Tag("returns", markup.Text(sections.Returns)));
        }

        parts.AddRange(member is not MethodDeclarationSyntax method ? [] : Exceptions(method).Concat(PixelExceptions(method)).Distinct(StringComparer.Ordinal));

        if (remarks.Length > 0)
        {
            parts.Add(Tag("remarks", string.Join('\n', remarks)));
        }

        parts.AddRange(sections.SeeAlso.Select(link).OfType<string>().Distinct(StringComparer.Ordinal).Select(target => $"<seealso cref=\"{target}\"/>"));
        return string.Join('\n', parts);
    }

    /// <summary>
    /// SDL knows nothing of the exceptions of a form, so its code says when it throws one. A <c>null</c> for a text is no news, because the
    /// type of the parameter forbids it.
    /// </summary>
    private static IEnumerable<string> Exceptions(MethodDeclarationSyntax method) =>
        from refusal in method.DescendantNodes().OfType<ThrowStatementSyntax>()
        let text = refusal.ToString()
        let creation = refusal.Expression as ObjectCreationExpressionSyntax
        let values = creation?.ArgumentList?.Arguments.Select(argument => argument.Expression).ToArray() ?? []
        let parameter = values.OfType<InvocationExpressionSyntax>().FirstOrDefault()?.ArgumentList.Arguments[0].ToString()
        let reason = values.OfType<LiteralExpressionSyntax>().FirstOrDefault()?.Token.ValueText
        select creation is null || parameter is null || reason is null
            ? throw new InvalidDataException($"no rule says what '{text}' tells the reader")
            : Refusal(creation.Type.ToString().Split('.')[^1], parameter, reason);

    /// <summary>
    /// <c>PixelBuffer</c> throws for the forms with pixels: when the span is too short, and for what C accepts although SDL can leave the buffer then.
    /// </summary>
    private static IEnumerable<string> PixelExceptions(MethodDeclarationSyntax method)
    {
        var checks = method.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(call => call.Expression.ToString() == "PixelBuffer.Require");

        foreach (var arguments in checks.Select(check => check.ArgumentList.Arguments))
        {
            var buffer = ((InvocationExpressionSyntax)arguments[2].Expression).ArgumentList.Arguments[0];
            var layout = ((InvocationExpressionSyntax)arguments[1].Expression).ArgumentList.Arguments;
            yield return Refusal(nameof(ArgumentException), buffer.ToString(), "SDL needs more bytes than the span has.");
            yield return Refusal(nameof(ArgumentOutOfRangeException), layout[^1].ToString(), "It is negative or shorter than a row.");

            // A rectangle is cut to the texture before, so only a size of the caller can be wrong.
            foreach (var size in layout.Select(argument => argument.ToString()).Where(name => name is "width" or "height"))
            {
                yield return Refusal(nameof(ArgumentOutOfRangeException), size, "It is negative, or it is zero for a YUV format.");
            }
        }
    }

    private static string Refusal(string exception, string parameter, string reason) =>
        $"<exception cref=\"System.{exception}\"><paramref name=\"{parameter}\"/>: {reason}</exception>";

    private static string Tag(string name, string text, string attribute = "") => text.Contains('\n', StringComparison.Ordinal)
        ? $"<{name}{attribute}>\n{text}\n</{name}>"
        : $"<{name}{attribute}>{text}</{name}>";
}
