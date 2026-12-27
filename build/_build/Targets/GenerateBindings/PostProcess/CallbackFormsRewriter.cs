using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Gives a function that takes a callback a form that takes a delegate and keeps it alive as long as SDL may call it. SDL gets one static
/// method for each function. What a form needs stands in a private class of its own, so a program that uses the function pointers never touches it.
/// </summary>
internal sealed class CallbackFormsRewriter(BindingGenerationConfig profile, bool isModern) : GeneratedCodeRewriter
{
    private const string RawRemarks =
        "/// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>\n";

    private readonly HashSet<string> _raw = [with(StringComparer.Ordinal), .. profile.RawCallbacks.Values.SelectMany(names => names)];
    private readonly Dictionary<string, string> _registrations = profile.CallbackForms
        .Where(form => CallbackLifetime.Parse(form.Value) is { Remover.Length: > 0 })
        .ToDictionary(form => CallbackLifetime.Parse(form.Value)!.Remover, form => form.Key, StringComparer.Ordinal);
    private readonly HashSet<string> _seen = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, MemberDeclarationSyntax> _delegates = new([], StringComparer.Ordinal);
    private readonly Dictionary<string, FunctionPointerTypeSyntax> _fieldTypes = new([], StringComparer.Ordinal);
    private readonly Dictionary<string, (string Field, CallbackSignature Signature)> _records = new([], StringComparer.Ordinal);
    private readonly Dictionary<string, string> _typeNames = new([], StringComparer.Ordinal);
    private readonly HashSet<string> _emitted = [with(StringComparer.Ordinal)];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var isModern = ClongDualDispatchRewriter.DetectMode(directory.FullPath) == ClongDualDispatchRewriter.Mode.Modern;
        var rewriter = new CallbackFormsRewriter(profile, isModern);
        await files.RewriteAsync(directory, directory, rewriter);
        rewriter.ThrowOnErrors();
    }

    /// <summary>A new callback asks for a decision here, and an entry that nothing matches is a leftover.</summary>
    public void ThrowOnErrors()
    {
        _ = _fieldTypes.Keys.Count(Decide);
        _errors.UnionWith(profile.CallbackForms.Keys
            .Concat(_registrations.Keys)
            .Concat(_raw)
            .Concat(profile.CallbackTypes.Keys)
            .Where(name => !_seen.Contains(name))
            .Select(name => $"nothing with a callback is named '{name}'"));
        _errors.UnionWith(profile.CallbackForms.Keys.Where(_raw.Contains).Select(name => $"'{name}' stands in callback_forms and in raw_callbacks"));

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"callback-forms: {profile.FamilyId}: {string.Join("; ", _errors)}.");
        }
    }

    /// <summary>The delegates stand before the class that takes them, inside its nullable context.</summary>
    public override SyntaxNode? VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        var visited = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node)!;
        var delegates = _delegates.Where(type => _emitted.Add(type.Key)).Select(type => type.Value.WithTrailingTrivia(SyntaxFactory.ParseTrailingTrivia("\n"))).ToList();

        if (delegates.Count == 0)
        {
            return visited;
        }

        var family = visited.Members.First(member => member is ClassDeclarationSyntax);
        var blankLine = SyntaxFactory.ParseLeadingTrivia("\n    ");
        var others = delegates.Skip(1).Append(family).Select(member => member.WithLeadingTrivia(blankLine));
        return visited.WithMembers(visited.Members.ReplaceRange(family, others.Prepend(delegates[0].WithLeadingTrivia(family.GetLeadingTrivia()))));
    }

    /// <summary>
    /// A field of a record holds a callback in a struct of its own, and SDL keeps that as well. When the callback has a delegate, each function
    /// that takes the record needs the decision.
    /// </summary>
    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var name = node.Identifier.ValueText;

        if (node.Members.OfType<PropertyDeclarationSyntax>().FirstOrDefault(property => property.Type is FunctionPointerTypeSyntax) is { } pointer)
        {
            _fieldTypes[name] = (FunctionPointerTypeSyntax)pointer.Type;
        }

        foreach (var field in node.Members.OfType<FieldDeclarationSyntax>())
        {
            var fieldType = field.Declaration.Type.ToString();

            if (_fieldTypes.TryGetValue(fieldType, out var type) && Signature(FriendlyFormsRewriter.NativeType(field.AttributeLists), type) is { } signature)
            {
                _records[name] = (field.Declaration.Variables[0].Identifier.ValueText, signature);
                _fieldTypes.Remove(fieldType);
            }
        }

        return node;
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var members = node.Members.SelectMany(member => member is MethodDeclarationSyntax method ? Expand(method) : [member]).ToList();
        var visited = node.WithMembers(SyntaxFactory.List(members));
        return members.Count == node.Members.Count ? visited : FriendlyFormsRewriter.InNullableContext(visited);
    }

    private IEnumerable<MemberDeclarationSyntax> Expand(MethodDeclarationSyntax method)
    {
        var name = FriendlyFormsRewriter.NativeName(method);

        if (!method.Modifiers.Any(SyntaxKind.PublicKeyword))
        {
            return [method];
        }

        if (_registrations.TryGetValue(name, out var registration))
        {
            _seen.Add(name);
            return Callback(method) is { } callback ? RemoveByDelegate(method, name, registration, callback) : RemoveByOwner(method, name);
        }

        var hasRecord = method.ParameterList.Parameters.Any(parameter => IsRecord(method, parameter));

        if (!hasRecord && !method.DescendantNodes(node => node is not BlockSyntax).OfType<FunctionPointerTypeSyntax>().Any())
        {
            return [method];
        }

        if (Decide(name))
        {
            return Register(method, name);
        }

        // A function that only gives a callback out or fills a record calls nothing.
        var takesCallback = hasRecord ? _raw.Contains(name) : method.ParameterList.Parameters.Any(parameter => parameter.Type is FunctionPointerTypeSyntax);
        return takesCallback ? Replace(method, (method, RawRemarks)) : [method];
    }

    /// <summary>Whether the callback gets a form. Without a decision the generation stops.</summary>
    private bool Decide(string name)
    {
        _seen.Add(name);

        if (profile.CallbackForms.ContainsKey(name))
        {
            return true;
        }

        if (!_raw.Contains(name) && !profile.RawForms.Values.Any(names => names.Contains(name)))
        {
            _errors.Add($"'{name}' has a callback: say in callback_forms how long SDL keeps it, or name it in raw_callbacks with the reason");
        }

        return false;
    }

    private IEnumerable<MemberDeclarationSyntax> Register(MethodDeclarationSyntax method, string name)
    {
        var lifetime = CallbackLifetime.Parse(profile.CallbackForms[name]);

        if (lifetime is null || Callback(method, lifetime.Last) is not { } callback || !Fits(method, callback, lifetime))
        {
            _errors.Add($"'{name}' takes no '{profile.CallbackForms[name]}', or callback_types describes another callback than the header");
            return [method];
        }

        // The import behind a form with text is as raw as the others, and the form with text is what takes the delegate.
        if (method.Identifier.ValueText != name)
        {
            return Replace(method, (method, RawRemarks));
        }

        // Without user data the two forms have the same number of parameters, and a null fits both.
        var pointerName = callback.Signature.HasUserData ? name : $"{name}Ptr";
        var pointerForm = callback.Signature.HasUserData ? method : FriendlyFormsRewriter.PointerForm(method, pointerName);
        var form = CallbackFormParts.Registration(method, callback, lifetime, pointerName);
        var documentation = $"/// <summary>\n/// Takes a method or a lambda and keeps it alive {lifetime.Description}.\n" +
            "/// An exception that leaves it ends the process.\n/// </summary>\n";
        return _emitted.Add(name)
            ? Replace(method, (pointerForm, RawRemarks), (form, documentation), (CallbackFormParts.Entry(name, callback, lifetime, isModern), string.Empty))
            : Replace(method, (pointerForm, RawRemarks), (form, documentation));
    }

    /// <summary>What the header rules out. Only a table can hold a callback for its owner, and it needs the user data.</summary>
    private static bool Fits(MethodDeclarationSyntax method, CallbackParameter callback, CallbackLifetime lifetime)
    {
        var isVoid = method.ReturnType.ToString() == "void";
        var others = method.ParameterList.Parameters.Count(parameter => parameter.Type is FunctionPointerTypeSyntax && parameter != callback.Syntax);
        var hasOwner = method.ParameterList.Parameters.Any(parameter => parameter.Identifier.ValueText == lifetime.Owner);
        return (lifetime is { IsSlot: true, Owner.Length: 0 } ? isVoid : callback.Signature.HasUserData)
            && lifetime.EndsWithZero == callback.Signature.GivesNumber
            && (lifetime.Owner.Length == 0 || (hasOwner && !isVoid))
            && others == (callback.Last is null ? 0 : 1)
            && (lifetime.Last.Length == 0 || (callback.Last is not null && !isVoid));
    }

    private IEnumerable<MemberDeclarationSyntax> RemoveByDelegate(MethodDeclarationSyntax method, string name, string registration, CallbackParameter callback) =>
        method.Identifier.ValueText != name
            ? Replace(method, (method, RawRemarks))
            : Replace(method, (method, RawRemarks), (CallbackFormParts.Removal(method, callback, registration),
                $"/// <summary>Ends what <c>{registration}</c> began with an equal delegate, and lets that go.</summary>\n"));

    /// <summary>
    /// SDL takes nothing but the timer, the device or the window, so the function itself lets the delegate go. The table comes in only with the first delegate: a program
    /// without one pays for two comparisons with null, and trimming still removes the table.
    /// </summary>
    private IEnumerable<MemberDeclarationSyntax> RemoveByOwner(MethodDeclarationSyntax method, string name)
    {
        var import = FriendlyFormsRewriter.PointerForm(method, $"{name}_Import");
        var isPublic = import.Modifiers.First(modifier => modifier.IsKind(SyntaxKind.PublicKeyword));
        return Replace(method,
            (SyntaxFactory.ParseMemberDeclaration($"private static volatile ICallbackOwners? {name}_Owners;")!, string.Empty),
            (CallbackFormParts.RemovalByOwner(method, name), string.Empty),
            (import.WithModifiers(import.Modifiers.Replace(isPublic, SyntaxFactory.Token(SyntaxKind.PrivateKeyword))), string.Empty));
    }

    /// <summary>The parameter with the callback and what the roster and the header say about it.</summary>
    private CallbackParameter? Callback(MethodDeclarationSyntax method, string last = "")
    {
        var parameters = method.ParameterList.Parameters;

        if (parameters.FirstOrDefault(parameter => IsRecord(method, parameter)) is { } record && _records[RecordName(record)] is var (field, held))
        {
            return new CallbackParameter(record, held, field, Last: null);
        }

        var pointers = parameters.Where(parameter => parameter.Type is FunctionPointerTypeSyntax).ToLookup(parameter => parameter.Identifier.ValueText == last);
        return pointers[false].FirstOrDefault() is { } parameter && Signature(method, parameter) is { } signature
            ? new CallbackParameter(parameter, signature, string.Empty, pointers[true].Select(end => Signature(method, end)).FirstOrDefault())
            : null;
    }

    /// <summary>A record that SDL only fills gives no callback to it.</summary>
    private bool IsRecord(MethodDeclarationSyntax method, ParameterSyntax parameter) => _records.ContainsKey(RecordName(parameter)) &&
        profile.FriendlyForms.GetValueOrDefault(FriendlyFormsRewriter.NativeName(method))?.GetValueOrDefault(parameter.Identifier.ValueText) != FriendlyFormKind.Out;

    private static string RecordName(ParameterSyntax parameter) => parameter.Type!.ToString().TrimEnd('*');

    /// <summary>A form with text has no attributes. It stands behind its import, which has them.</summary>
    private CallbackSignature? Signature(MethodDeclarationSyntax method, ParameterSyntax parameter)
    {
        var key = $"{FriendlyFormsRewriter.NativeName(method)}({parameter.Identifier.ValueText})";
        var name = FriendlyFormsRewriter.NativeType(parameter.AttributeLists);

        if (name.Length > 0)
        {
            _typeNames[key] = name;
        }

        return Signature(_typeNames.GetValueOrDefault(key, name), (FunctionPointerTypeSyntax)parameter.Type!);
    }

    private CallbackSignature? Signature(string name, FunctionPointerTypeSyntax pointer)
    {
        if (!profile.CallbackTypes.TryGetValue(name, out var roster) || CallbackSignature.Match(name, roster, pointer, profile.EnumTyping.Keys) is not { } signature)
        {
            return null;
        }

        _seen.Add(name);
        _delegates.TryAdd(name, signature.Delegate);
        return signature;
    }

    private IEnumerable<MemberDeclarationSyntax> Replace(MethodDeclarationSyntax method, params (MemberDeclarationSyntax Member, string Documentation)[] members)
    {
        AnyChanges = true;
        return FriendlyFormsRewriter
            .WithPlatform(method, ClongDualDispatchRewriter.AttachReplacementTrivia(method, members.Select(member => member.Member.NormalizeWhitespace())))
            .Zip(members, (member, original) => Document(member, original.Documentation));
    }

    /// <summary>A platform stands above a function in a conditional block, and the documentation stands above that.</summary>
    private static MemberDeclarationSyntax Document(MemberDeclarationSyntax member, string documentation)
    {
        var trivia = member.GetLeadingTrivia();
        var directive = trivia.IndexOf(SyntaxKind.IfDirectiveTrivia);
        var position = directive < 0 ? trivia.Count : directive;
        var indentation = position > 0 ? trivia[position - 1].ToString() : string.Empty;
        var lines = documentation.Replace("\n/", $"\n{indentation}/", StringComparison.Ordinal);
        return documentation.Length == 0 ? member : member.WithLeadingTrivia(trivia.InsertRange(position, SyntaxFactory.ParseLeadingTrivia(lines + indentation)));
    }
}
