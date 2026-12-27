using System.Globalization;
using System.Text.RegularExpressions;
using Build.Data.BindingGeneration.Models;
using Build.Host.Cake;
using Build.Targets.GenerateBindings.PostProcess;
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
internal sealed partial class DocumentationWriter(ICakeContext context, BindingGenerationConfig profile, IReadOnlyList<NativeComment> comments)
{
    private const string Folder = "Documentation";

    private readonly DocumentationDecisions _decisions = new(profile.Documentation);
    private readonly Dictionary<string, (NativeComment Comment, CommentSections Sections)> _described = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _report = [with(StringComparer.Ordinal)];
    private readonly SortedDictionary<string, (NativeComment Comment, string Text)> _texts = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    /// <param name="root">The folder with the generated code of both backends.</param>
    /// <returns>What the rules and the entries of the manifest changed, for the report of the run.</returns>
    public async Task<IReadOnlyCollection<string>> WriteAsync(DirectoryPath root)
    {
        ParseComments();
        var sources = new List<(FilePath Path, CompilationUnitSyntax Root)>();

        foreach (var file in context.FileSystem.GetDirectory(root).GetFiles("*.g.cs", SearchScope.Recursive).Select(file => file.Path))
        {
            sources.Add((file, CSharpSyntaxTree.ParseText(await context.ReadAllTextAsync(file), path: file.FullPath).GetCompilationUnitRoot()));
        }

        var links = new DocumentationLinks(sources.Select(source => source.Root), profile.PrimaryClassName);
        var adapter = new FriendlyTextAdapter(_decisions);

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

        var summary = string.Create(CultureInfo.InvariantCulture, $"Documentation: {profile.FamilyId}; comments {_described.Count}; texts {_texts.Count}");
        return [summary, .. _report, .. adapter.Changes];
    }

    private Dictionary<MemberDeclarationSyntax, string> Describe(CompilationUnitSyntax source, DocumentationLinks links, FriendlyTextAdapter adapter, string up)
    {
        var lines = new Dictionary<MemberDeclarationSyntax, string>();
        var stringForms = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var member in source.DescendantNodes().OfType<MemberDeclarationSyntax>())
        {
            var names = DocumentedMember.NativeNames(member, profile.PrimaryClassName);

            if (names.FirstOrDefault(_described.ContainsKey) is not { } name)
            {
                continue;
            }

            var (comment, sections) = _described[name];
            var key = name;

            if (DocumentedMember.Parameters(member) is { } list)
            {
                string[] parameters = [.. list.Parameters.Select(parameter => parameter.Identifier.ValueText)];
                var nativeNames = sections.Parameters.Keys.Concat(comment.Parameters).Distinct(StringComparer.Ordinal);
                sections = AddParameters(comment, sections, parameters);

                if (profile.PreformattedFunctions.Contains(name, StringComparer.Ordinal))
                {
                    sections = adapter.AdaptPreformatted(name, sections);
                }
                else if (member is DelegateDeclarationSyntax)
                {
                    sections = adapter.Adapt(name, sections, FormKinds.OfDelegate(profile, name, list, nativeNames), parameters);
                }
                else if (member is MethodDeclarationSyntax method && DocumentedMember.IsFriendlyForm(method, name, profile))
                {
                    key = DocumentationLinks.Reference(method);

                    // The form with bytes differs from the one with a string in the type of its texts only.
                    if (DocumentedMember.TakesTextAsBytes(method, name, profile) && stringForms.TryGetValue(string.Join(',', parameters.Prepend(name)), out var stringForm))
                    {
                        lines.Add(member, $"/// <inheritdoc cref=\"{stringForm}\"/>");
                        continue;
                    }

                    if (DocumentationLinks.CanRefer(method))
                    {
                        stringForms.TryAdd(string.Join(',', parameters.Prepend(name)), key);
                    }

                    sections = adapter.Adapt(name, sections, FormKinds.OfFunction(profile, name, list, nativeNames), parameters, key);
                }
            }

            Keep(key, comment, () => MemberDocumentation.Render(sections, member, target => links.Find(LinkTarget(name, target)), name));
            lines.Add(member, $"/// <include file='{up}{Folder}/{HeaderName(comment)}.xml' path='doc/member[@name=\"{key}\"]/*'/>");
        }

        return lines;
    }

    /// <summary>What a function takes back came from the pointer form. The array of the other form is nothing to free.</summary>
    private string LinkTarget(string from, string to)
    {
        var kinds = (profile.FriendlyForms.GetValueOrDefault(to) ?? []).Values.Select(FriendlyFormKind.Parse);
        return kinds.Any(kind => kind.Name == FriendlyFormKind.Bytes && kind.Release == from) ? $"{to}Ptr" : to;
    }

    /// <summary>A comment that no member takes is read too, so that no command of SDL goes unnoticed.</summary>
    private void ParseComments()
    {
        foreach (var comment in comments)
        {
            Attempt(comment, () =>
            {
                var sections = CommentParser.Parse(NativeGuid().Replace(_decisions.Correct(comment.Name, comment.Text), nameof(Guid)));

                // The views of the platforms give the same comment again.
                if (!sections.IsAboutGroup && !_described.TryAdd(comment.Name, (comment, sections)) && _described[comment.Name].Comment.Text != comment.Text)
                {
                    var first = _described[comment.Name].Comment;
                    _report.Add($"Second comment: {comment.Name}: {comment.File}:{comment.Line} is left out, {first.File}:{first.Line} stands");
                }
            });
        }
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

    /// <summary>The compiler refuses a parameter without a text beside others that have one.</summary>
    private CommentSections AddParameters(NativeComment comment, CommentSections sections, string[] parameters)
    {
        var name = comment.Name;

        // The macros have no list of their parameters here, and the compiler finds a wrong one.
        var described = comment.Parameters.Count == 0 ? [] : sections.Parameters.Keys.Where(parameter => parameter != "...");

        foreach (var wrong in described.Except(comment.Parameters, StringComparer.Ordinal))
        {
            _errors.Add($"{comment.File}:{comment.Line} {name}: SDL describes '{wrong}', and the function has no such parameter");
        }

        if (sections.Parameters.Count == 0 || profile.PreformattedFunctions.Contains(name, StringComparer.Ordinal))
        {
            return sections;
        }

        // The generator gives a parameter with the name "param" its position.
        var texts = sections.Parameters.Where(text => text.Value.Length > 0).ToDictionary(
            text => text.Key == "param" ? string.Create(CultureInfo.InvariantCulture, $"param{comment.Parameters.Index().First(item => item.Item == text.Key).Index}") : text.Key,
            text => text.Value,
            StringComparer.Ordinal);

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
        var own = trivia.FirstOrDefault(DocumentedMember.IsDocumentation);

        if (own.HasStructure)
        {
            return member.WithLeadingTrivia(trivia.ReplaceRange(own, SyntaxFactory.ParseLeadingTrivia($"{line}\n")));
        }

        var condition = trivia.IndexOf(SyntaxKind.IfDirectiveTrivia);
        var position = condition < 0 ? trivia.Count : condition;
        var indentation = position > 0 && trivia[position - 1].IsKind(SyntaxKind.WhitespaceTrivia) ? trivia[position - 1].ToString() : string.Empty;
        return member.WithLeadingTrivia(trivia.InsertRange(position, SyntaxFactory.ParseLeadingTrivia($"{line}\n{indentation}")));
    }

    /// <summary>The generated code has the type of .NET in the place of both.</summary>
    [GeneratedRegex(@"\bSDL_(Joystick)?GUID\b", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex NativeGuid();
}
