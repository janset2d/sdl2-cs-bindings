using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Gives the comment of a function in the words of one of its friendly forms, and keeps what it changed and what nobody has decided about.</summary>
internal sealed class FriendlyTextAdapter(BindingGenerationConfig profile, DocumentationDecisions decisions)
{
    private readonly SortedSet<string> _changes = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    public IReadOnlyCollection<string> Changes => _changes;

    public IReadOnlyCollection<string> Errors => _errors;

    /// <param name="function">The C name.</param>
    /// <param name="sections">What SDL says.</param>
    /// <param name="types">The parameters that the form has, with their types.</param>
    public CommentSections Adapt(string function, CommentSections sections, IReadOnlyDictionary<string, string> types)
    {
        // A function with pixels also has a form that keeps their address.
        var kinds = profile.FriendlyForms[function].ToDictionary(
            slot => slot.Key,
            slot => FriendlyFormKind.Parse(slot.Value) is var kind && kind.IsPixels && types[slot.Key] == "nint" ? new FriendlyFormKind(FriendlyFormKind.Pointer) : kind,
            StringComparer.Ordinal);
        string[] parameters = [.. types.Keys];
        _errors.UnionWith(kinds.Values.Where(kind => !kind.IsKnown).Select(kind => $"{function}: no rule says how the text of a '{kind.Name}' differs from C"));
        var rules = new FriendlySentenceRules(kinds, parameters);

        var texts = new Dictionary<string, string>(StringComparer.Ordinal);

        // The next paragraph would take the place of the summary in silence.
        if (MarkdownBlock.Split(sections.Body) is [var summary, ..] && Change(function, summary.Text, rules.InBody, rules.IsSuspicious).Length == 0)
        {
            _errors.Add($"{function}: no rule leaves a summary for its friendly forms");
        }

        foreach (var (parameter, text) in sections.Parameters.Where(text => parameters.Contains(text.Key, StringComparer.Ordinal)))
        {
            texts[parameter] = Change(function, text, sentence => rules.InParameter(parameter, sentence), sentence => rules.IsSuspiciousInParameter(parameter, sentence));
        }

        return sections with
        {
            Body = Change(function, sections.Body, rules.InBody, rules.IsSuspicious),
            Returns = Change(function, sections.Returns, rules.InResult, rules.IsSuspicious),
            Closing = [.. sections.Closing.Select(text => Change(function, text, rules.InBody, rules.IsSuspicious))],
            Parameters = texts,
        };
    }

    /// <summary>The form of a variadic function takes a finished text, so what SDL says about <c>printf</c> is wrong for it.</summary>
    public CommentSections AdaptPreformatted(string function, CommentSections sections)
    {
        const string message = "the finished text. A percent sign has no special meaning in it.";
        return sections with
        {
            Body = Change(function, sections.Body, sentence => sentence, IsAboutFormat),
            Closing = [.. sections.Closing.Select(text => Change(function, text, sentence => sentence, IsAboutFormat))],
            Parameters = new Dictionary<string, string>(sections.Parameters, StringComparer.Ordinal) { ["message"] = message },
        };

        static bool IsAboutFormat(string sentence) => sentence.Contains('%', StringComparison.Ordinal) || sentence.Contains("printf", StringComparison.Ordinal);
    }

    private string Change(string function, string text, Func<string, string> rule, Func<string, bool> isSuspicious) => Sentences.Change(text, sentence =>
    {
        var normalized = Sentences.Normalize(sentence);

        if (!decisions.TryDecide(function, sentence, out var changed))
        {
            // Only a sentence that a rule changes loses the line breaks of SDL.
            changed = rule(normalized) is var ruled && ruled == normalized ? sentence : ruled;

            if (changed.Length > 0 && isSuspicious(Sentences.Normalize(changed)))
            {
                _errors.Add($"{function}: decide in friendly_sentences what its friendly forms say for \"{normalized}\"");
            }
        }

        if (changed != sentence)
        {
            _changes.Add($"{function}: \"{normalized}\" -> \"{Sentences.Normalize(changed)}\"");
        }

        return changed;
    });
}
