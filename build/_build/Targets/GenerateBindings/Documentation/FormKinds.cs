using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Says what stands for each pointer of C in one form, from the roster and from the types of the form.</summary>
internal static class FormKinds
{
    /// <param name="profile">The rosters of the family.</param>
    /// <param name="function">The C name.</param>
    /// <param name="parameters">The parameters of the form.</param>
    /// <param name="nativeNames">The parameters in C.</param>
    public static Dictionary<string, FriendlyFormKind> OfFunction(
        BindingGenerationConfig profile, string function, ParameterListSyntax parameters, IEnumerable<string> nativeNames)
    {
        var types = parameters.Parameters.ToDictionary(parameter => parameter.Identifier.ValueText, parameter => parameter.Type!.ToString(), StringComparer.Ordinal);

        // A function with pixels, or with bytes that SDL allocates, also has a form that keeps their address.
        var kinds = (profile.FriendlyForms.GetValueOrDefault(function) ?? []).ToDictionary(
            slot => slot.Key,
            slot => FriendlyFormKind.Parse(slot.Value) is var kind && KeepsAddress(slot.Key, kind) ? new FriendlyFormKind(FriendlyFormKind.Pointer) : kind,
            StringComparer.Ordinal);

        foreach (var (name, type) in types.Where(parameter => profile.CallbackTypes.ContainsKey(parameter.Value.TrimEnd('?'))))
        {
            kinds[name] = Callback(profile, type);

            foreach (var userData in nativeNames.Except(types.Keys, StringComparer.Ordinal))
            {
                kinds.TryAdd(userData, new FriendlyFormKind(FriendlyFormKind.UserData));
            }
        }

        return kinds;

        bool KeepsAddress(string slot, FriendlyFormKind kind) =>
            (kind.IsPixels && types[slot] == "nint") || (kind.Name == FriendlyFormKind.Bytes && types.ContainsKey(kind.Length));
    }

    /// <summary>A delegate takes the callback of C apart in the same way. Its own kind stands under the result.</summary>
    public static Dictionary<string, FriendlyFormKind> OfDelegate(BindingGenerationConfig profile, string name, ParameterListSyntax parameters, IEnumerable<string> nativeNames)
    {
        var kinds = new Dictionary<string, FriendlyFormKind>(StringComparer.Ordinal) { [FriendlyFormKind.Result] = Callback(profile, name) };

        foreach (var parameter in parameters.Parameters)
        {
            var type = parameter.Type!.ToString();
            var kind = parameter.Modifiers.Any(SyntaxKind.RefKeyword) ? FriendlyFormKind.Ref : type.TrimEnd('?') switch
            {
                "string" => FriendlyFormKind.Utf8,
                "Span<byte>" => FriendlyFormKind.Span,
                _ => FriendlyFormKind.Pointer,
            };
            kinds.Add(parameter.Identifier.ValueText, new FriendlyFormKind(kind, TakesNull: type.EndsWith('?', StringComparison.Ordinal)));
        }

        foreach (var userData in nativeNames.Where(native => !kinds.ContainsKey(native)))
        {
            kinds.Add(userData, new FriendlyFormKind(FriendlyFormKind.UserData));
        }

        return kinds;
    }

    private static FriendlyFormKind Callback(BindingGenerationConfig profile, string type) => new(
        profile.CallbackTypes[type.TrimEnd('?')].StartsWith("bool ", StringComparison.Ordinal) ? FriendlyFormKind.Predicate : FriendlyFormKind.Callback,
        TakesNull: type.EndsWith('?', StringComparison.Ordinal));
}
