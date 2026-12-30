using System.Globalization;
using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Move the original expressions into the enum. A reference to another member then stays inside the enum.</summary>
internal static class NamedGroups
{
    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var owners = profile.NamedGroups
            .SelectMany(pair => pair.Value.Members.Select(member => (Member: member, Name: pair.Key)))
            .ToDictionary(entry => entry.Member, entry => entry.Name, StringComparer.Ordinal);
        var constants = new Dictionary<string, FieldDeclarationSyntax>(StringComparer.Ordinal);

        foreach (var path in files.Enumerate(directory).Select(file => file.Path))
        {
            var root = CSharpSyntaxTree.ParseText(await files.ReadAsync(path), path: path.FullPath).GetCompilationUnitRoot();
            var fields = root
                .DescendantNodes()
                .OfType<FieldDeclarationSyntax>()
                .Where(field => field.Parent is ClassDeclarationSyntax owner && owner.Identifier.ValueText == profile.PrimaryClassName &&
                    field.Modifiers.Any(SyntaxKind.ConstKeyword));

            foreach (var field in fields)
            {
                var name = field.Declaration.Variables[0].Identifier.ValueText;

                if (owners.ContainsKey(name) && !constants.TryAdd(name, field))
                {
                    throw new InvalidOperationException($"Duplicate constant '{name}'.");
                }
            }
        }

        if (owners.Keys.FirstOrDefault(key => !constants.ContainsKey(key)) is { } member)
        {
            throw new InvalidOperationException($"Missing generated constant '{member}'.");
        }

        var enums = profile.NamedGroups
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => Render(pair.Key, pair.Value, constants))
            .ToArray();
        CheckValues(enums);

        foreach (var group in constants.Values.GroupBy(field => field.SyntaxTree))
        {
            var root = group.Key.GetCompilationUnitRoot();
            var updated = root.ReplaceNodes(group, (field, _) => Alias(field, owners));
            var scope = updated.Members.OfType<NamespaceDeclarationSyntax>().Single();
            var definitions = enums.Where(item => item.Source == group.Key).Select(item => SyntaxFactory.ParseMemberDeclaration(item.Text)!);
            var result = updated.ReplaceNode(scope, scope.AddMembers([.. definitions]));
            await files.WriteAllTextLfAsync(new FilePath(group.Key.FilePath), result.ToFullString());
        }
    }

    private static Definition Render(string name, NamedGroupConfig group, Dictionary<string, FieldDeclarationSyntax> constants)
    {
        var flags = group.Flags ? "    [System.Flags]\n" : "";
        var members = group.Members.Select(member => "        " + member + " = " + constants[member].Declaration.Variables.Single().Initializer!.Value.ToString() + ",");
        var text = $"\n{flags}    public enum {name} : {group.BaseType}\n    {{\n{string.Join('\n', members)}\n    }}\n";
        return new Definition(constants[group.Members[0]].SyntaxTree, text);
    }

    /// <summary>Let C# check the shifts, combined values and implicit constant conversions against the chosen base.</summary>
    private static void CheckValues(IEnumerable<Definition> enums)
    {
        var source = Microsoft.CodeAnalysis.Text.SourceText.From(string.Concat(enums.Select(item => item.Text)));
        var tree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("NamedGroups", [tree], [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var errors = compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToArray();

        if (errors.Length > 0)
        {
            var messages = errors.Select(error =>
                source.Lines[error.Location.GetLineSpan().StartLinePosition.Line].ToString() + ": " + error.GetMessage(CultureInfo.InvariantCulture));
            throw new InvalidOperationException(string.Join('\n', messages));
        }
    }

    private static FieldDeclarationSyntax Alias(FieldDeclarationSyntax field, Dictionary<string, string> owners)
    {
        var declaration = field.Declaration;
        var variable = declaration.Variables.Single();
        var name = variable.Identifier.ValueText;
        var type = owners[name];
        var alias = variable.WithInitializer(variable.Initializer!.WithValue(SyntaxFactory.ParseExpression($"{type}.{name}")));
        return field.WithDeclaration(declaration
            .WithType(SyntaxFactory.IdentifierName(type).WithTriviaFrom(declaration.Type))
            .WithVariables(SyntaxFactory.SingletonSeparatedList(alias)));
    }

    private sealed record Definition(SyntaxTree Source, string Text);
}
