using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Writes the XML documentation of one member.</summary>
internal static class MemberDocumentation
{
    /// <param name="sections">What the member says.</param>
    /// <param name="method">The method, when the member is one.</param>
    /// <param name="links">The names of the family.</param>
    /// <param name="name">The C name of the member. It gets no link to itself.</param>
    public static string Render(CommentSections sections, MethodDeclarationSyntax? method, DocumentationLinks links, string name)
    {
        var markup = new CommentMarkup(target => target == name ? null : links.Find(target));
        var body = markup.Blocks(sections.Body).ToArray();
        var remarks = body.Skip(1).Concat(sections.Closing.SelectMany(markup.Blocks)).ToArray();
        var parts = new List<string> { Tag("summary", markup.Text(MarkdownBlock.Join(MarkdownBlock.Split(sections.Body).Take(1)))) };

        foreach (var parameter in method?.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText) ?? [])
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

        parts.AddRange(method is null ? [] : Exceptions(method));

        if (remarks.Length > 0)
        {
            parts.Add(Tag("remarks", string.Join('\n', remarks)));
        }

        parts.AddRange(sections.SeeAlso.Select(links.Find).OfType<string>().Distinct(StringComparer.Ordinal).Select(target => $"<seealso cref=\"{target}\"/>"));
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
            : $"<exception cref=\"System.{creation.Type.ToString().Split('.')[^1]}\"><paramref name=\"{parameter}\"/>: {reason}</exception>";

    private static string Tag(string name, string text, string attribute = "") => text.Contains('\n', StringComparison.Ordinal)
        ? $"<{name}{attribute}>\n{text}\n</{name}>"
        : $"<{name}{attribute}>{text}</{name}>";
}
