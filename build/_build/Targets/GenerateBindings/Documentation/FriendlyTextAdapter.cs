using Build.Targets.GenerateBindings.PostProcess;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Gives the comment of a function in the words of one of its friendly forms, and keeps what it changed and what nobody has decided about.</summary>
internal sealed class FriendlyTextAdapter(DocumentationDecisions decisions)
{
    private readonly SortedSet<string> _changes = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    public IReadOnlyCollection<string> Changes => _changes;

    public IReadOnlyCollection<string> Errors => _errors;

    /// <param name="function">The C name.</param>
    /// <param name="sections">What SDL says.</param>
    /// <param name="kinds">What stands for each pointer of C.</param>
    /// <param name="parameters">The parameters that the form has.</param>
    /// <param name="form">The signature of the form. A sentence can be decided for it alone.</param>
    public CommentSections Adapt(
        string function, CommentSections sections, IReadOnlyDictionary<string, FriendlyFormKind> kinds, IReadOnlyCollection<string> parameters, string form = "")
    {
        _errors.UnionWith(kinds.Values.Where(kind => !kind.IsKnown).Select(kind => $"{function}: no rule says how the text of a '{kind.Name}' differs from C"));
        var rules = new FriendlySentenceRules(kinds, parameters);

        var texts = new Dictionary<string, string>(StringComparer.Ordinal);

        // The next paragraph would take the place of the summary in silence.
        if (MarkdownBlock.Split(sections.Body) is [var summary, ..] && Change((function, form), summary.Text, rules.InBody, rules.IsSuspicious, rules.IsAboutMemory).Length == 0)
        {
            _errors.Add($"{function}: no rule leaves a summary for its friendly forms");
        }

        foreach (var (parameter, text) in sections.Parameters.Where(text => parameters.Contains(text.Key, StringComparer.Ordinal)))
        {
            texts[parameter] = Change((function, form), text, sentence => rules.InParameter(parameter, sentence), sentence => rules.IsSuspiciousInParameter(parameter, sentence));
        }

        return sections with
        {
            Body = Change((function, form), sections.Body, rules.InBody, rules.IsSuspicious, rules.IsAboutMemory),
            Returns = Change((function, form), sections.Returns, rules.InResult, rules.IsSuspicious, rules.IsAboutMemory),
            Closing = [.. sections.Closing.Select(text => Change((function, form), text, rules.InBody, rules.IsSuspicious))],
            SeeAlso = [.. sections.SeeAlso.Where(name => !rules.IsAboutMemory(name))],
            Parameters = texts,
        };
    }

    /// <summary>The form of a variadic function takes a finished text, so what SDL says about <c>printf</c> is wrong for it.</summary>
    public CommentSections AdaptPreformatted(string function, CommentSections sections)
    {
        const string message = "the finished text. A percent sign has no special meaning in it.";
        return sections with
        {
            Body = Change((function, string.Empty), sections.Body, sentence => sentence, IsAboutFormat),
            Closing = [.. sections.Closing.Select(text => Change((function, string.Empty), text, sentence => sentence, IsAboutFormat))],
            Parameters = new Dictionary<string, string>(sections.Parameters, StringComparer.Ordinal) { ["message"] = message },
        };

        static bool IsAboutFormat(string sentence) => sentence.Contains('%', StringComparison.Ordinal) || sentence.Contains("printf", StringComparison.Ordinal);
    }

    private string Change(
        (string Function, string Form) member, string text, Func<string, string> rule, Func<string, bool> isSuspicious,
        Func<string, bool>? isGone = null) => Sentences.Change(text, sentence =>
    {
        var normalized = Sentences.Normalize(sentence);
        var changed = string.Empty;

        if (isGone?.Invoke(normalized) != true &&
            !decisions.TryDecide(member.Form, sentence, out changed) && !decisions.TryDecide(member.Function, sentence, out changed))
        {
            // Only a sentence that a rule changes loses the line breaks of SDL.
            changed = rule(normalized) is var ruled && ruled == normalized ? sentence : ruled;

            if (changed.Length > 0 && isSuspicious(Sentences.Normalize(changed)))
            {
                _errors.Add($"{member.Function}: decide in friendly_sentences what its friendly forms say for \"{normalized}\"");
            }
        }

        if (changed != sentence)
        {
            _changes.Add($"{member.Function}: \"{normalized}\" -> \"{Sentences.Normalize(changed)}\"");
        }

        return changed;
    });
}
