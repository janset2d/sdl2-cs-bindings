using System.Globalization;
using Build.Data.BindingGeneration.Models;
using Build.Host.Cake;
using Build.Tools.ClangSharp;
using Cake.Core;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>
/// Gives every finished declaration the text of SDL. The text stands once, in a file for each header, and one line above a member of each
/// backend includes it.
/// </summary>
internal sealed class DocumentationWriter(ICakeContext context, BindingGenerationConfig profile, IReadOnlyDictionary<string, NativeComment> comments)
{
    private const string Folder = "Documentation";

    private readonly DocumentationDecisions _decisions = new(profile.Documentation);
    private readonly Dictionary<string, CommentSections?> _sections = [with(StringComparer.Ordinal)];
    private readonly SortedDictionary<string, (NativeComment Comment, string Text)> _texts = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    /// <param name="root">The folder with the generated code of both backends.</param>
    /// <returns>What the rules and the entries of the manifest changed, for the report of the run.</returns>
    public async Task<IReadOnlyCollection<string>> WriteAsync(DirectoryPath root)
    {
        var sources = new List<(FilePath Path, CompilationUnitSyntax Root)>();

        foreach (var file in context.FileSystem.GetDirectory(root).GetFiles("*.g.cs", SearchScope.Recursive).Select(file => file.Path))
        {
            sources.Add((file, CSharpSyntaxTree.ParseText(await context.ReadAllTextAsync(file), path: file.FullPath).GetCompilationUnitRoot()));
        }

        var links = new DocumentationLinks(sources.Select(source => source.Root), profile.PrimaryClassName);
        var adapter = new FriendlyTextAdapter(profile, _decisions);

        foreach (var (path, source) in sources)
        {
            var depth = root.GetRelativePath(path).Segments.Length - 1;
            var lines = Describe(source, links, adapter, string.Concat(Enumerable.Repeat("../", depth)));

            if (lines.Count > 0)
            {
                await context.WriteAllTextAsync(path, source.ReplaceNodes(lines.Keys, (member, current) => WithComment(current, lines[member])).ToFullString());
            }
        }

        _errors.UnionWith(adapter.Errors);
        _errors.UnionWith(_decisions.Unused);

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"{profile.FamilyId}:\n{string.Join('\n', _errors)}");
        }

        foreach (var header in _texts.GroupBy(text => HeaderName(text.Value.Comment), StringComparer.Ordinal))
        {
            var members = header
                .OrderBy(text => text.Value.Comment.Line)
                .Select(text => $"<member name=\"{text.Key}\">\n{text.Value.Text}\n</member>\n");
            var content = $"<!-- Adapted from the comments of {header.Key}.h. THIRD-PARTY-NOTICES.txt has its license. -->\n<doc>\n{string.Concat(members)}</doc>\n";
            await context.WriteAllTextAsync(root.Combine(Folder).CombineWithFilePath($"{header.Key}.xml"), content);
        }

        return [string.Create(CultureInfo.InvariantCulture, $"Documentation: {profile.FamilyId}; comments {comments.Count}; texts {_texts.Count}"), .. adapter.Changes];
    }

    private Dictionary<MemberDeclarationSyntax, string> Describe(CompilationUnitSyntax source, DocumentationLinks links, FriendlyTextAdapter adapter, string up)
    {
        var lines = new Dictionary<MemberDeclarationSyntax, string>();
        var stringForms = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var member in source.DescendantNodes().OfType<MemberDeclarationSyntax>())
        {
            var names = DocumentedMember.NativeNames(member, profile.PrimaryClassName);

            if (names.FirstOrDefault(comments.ContainsKey) is not { } name || ReadSections(name) is not { } sections)
            {
                continue;
            }

            var key = name;
            var method = member as MethodDeclarationSyntax;

            if (method is not null)
            {
                string[] parameters = [.. method.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText)];
                sections = AddParameters(name, sections, parameters);

                if (profile.PreformattedFunctions.Contains(name, StringComparer.Ordinal))
                {
                    sections = adapter.AdaptPreformatted(name, sections);
                }
                else if (profile.FriendlyForms.TryGetValue(name, out var kinds) && DocumentedMember.IsFriendlyForm(method, kinds))
                {
                    key = DocumentationLinks.Reference(method);

                    // The form with bytes differs from the one with a string in the type of its texts only.
                    if (DocumentedMember.TakesTextAsBytes(method, kinds) && stringForms.TryGetValue(string.Join(',', parameters.Prepend(name)), out var stringForm))
                    {
                        lines.Add(member, $"/// <inheritdoc cref=\"{stringForm}\"/>");
                        continue;
                    }

                    if (DocumentationLinks.CanRefer(method))
                    {
                        stringForms.TryAdd(string.Join(',', parameters.Prepend(name)), key);
                    }

                    sections = adapter.Adapt(name, sections, parameters);
                }
            }

            Keep(key, comments[name], () => MemberDocumentation.Render(sections, method, links, name));
            lines.Add(member, $"/// <include file='{up}{Folder}/{HeaderName(comments[name])}.xml' path='doc/member[@name=\"{key}\"]/*'/>");
        }

        return lines;
    }

    private CommentSections? ReadSections(string name)
    {
        if (_sections.TryGetValue(name, out var known))
        {
            return known;
        }

        _sections[name] = null;
        Attempt(comments[name], () => _sections[name] = Parse(comments[name]));
        return _sections[name];
    }

    private CommentSections Parse(NativeComment comment)
    {
        var sections = CommentParser.Parse(_decisions.Correct(comment.Name, comment.Text));

        // The macros have no list of their parameters here, and the compiler finds a wrong one.
        var described = comment.Parameters.Count == 0 ? [] : sections.Parameters.Keys.Where(parameter => parameter != "...");

        foreach (var wrong in described.Except(comment.Parameters, StringComparer.Ordinal))
        {
            _errors.Add($"{comment.File}:{comment.Line} {comment.Name}: SDL describes '{wrong}', and the function has no such parameter");
        }

        return sections with { Parameters = sections.Parameters.ToDictionary(text => ManagedName(comment, text.Key), text => text.Value, StringComparer.Ordinal) };
    }

    /// <summary>A text that cannot be translated is one error among others, so that a run names them all.</summary>
    private void Attempt(NativeComment comment, Action translate)
    {
        try
        {
            translate();
        }
        catch (InvalidDataException error)
        {
            _errors.Add($"{comment.File}:{comment.Line} {comment.Name}: {error.Message}");
        }
    }

    /// <summary>The generator gives a parameter with the name <c>param</c> its position.</summary>
    private static string ManagedName(NativeComment comment, string parameter) => parameter == "param" && comment.Parameters.ToList().IndexOf(parameter) is >= 0 and var position
        ? string.Create(CultureInfo.InvariantCulture, $"{parameter}{position}")
        : parameter;

    /// <summary>The compiler refuses a parameter without a text beside others that have one.</summary>
    private CommentSections AddParameters(string name, CommentSections sections, string[] parameters)
    {
        if (sections.Parameters.Count == 0 || profile.PreformattedFunctions.Contains(name, StringComparer.Ordinal))
        {
            return sections;
        }

        var texts = new Dictionary<string, string>(sections.Parameters, StringComparer.Ordinal);

        foreach (var missing in parameters.Except(texts.Keys, StringComparer.Ordinal).ToArray())
        {
            if (_decisions.AddedParameter(name, missing) is { } text)
            {
                texts.Add(missing, text);
            }
            else
            {
                _errors.Add($"{name}: SDL says nothing about the parameter '{missing}': describe it in added_parameters");
            }
        }

        return sections with { Parameters = texts };
    }

    private void Keep(string key, NativeComment comment, Func<string> render) => Attempt(comment, () =>
    {
        var text = render();

        if (text.StartsWith("<summary></summary>", StringComparison.Ordinal))
        {
            throw new InvalidDataException("the text has no summary");
        }

        if (_texts.TryGetValue(key, out var other) && other.Text != text)
        {
            throw new InvalidDataException($"two members with the name '{key}' have different texts");
        }

        _texts[key] = (comment, text);
    });

    private static string HeaderName(NativeComment comment) => new FilePath(comment.File).GetFilenameWithoutExtension().FullPath;

    /// <summary>Before the condition with the platform, because an attribute stands inside it.</summary>
    private static MemberDeclarationSyntax WithComment(MemberDeclarationSyntax member, string line)
    {
        var trivia = member.GetLeadingTrivia();
        var condition = trivia.IndexOf(SyntaxKind.IfDirectiveTrivia);
        var position = condition < 0 ? trivia.Count : condition;
        var indentation = position > 0 && trivia[position - 1].IsKind(SyntaxKind.WhitespaceTrivia) ? trivia[position - 1].ToString() : string.Empty;
        return member.WithLeadingTrivia(trivia.InsertRange(position, SyntaxFactory.ParseLeadingTrivia($"{line}\n{indentation}")));
    }
}
