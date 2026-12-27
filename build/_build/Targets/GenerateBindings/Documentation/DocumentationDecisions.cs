using Build.Data.BindingGeneration.Models;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>The decisions of the manifest about single texts of SDL, and which of them a comment has used.</summary>
internal sealed class DocumentationDecisions(DocumentationConfig config)
{
    private readonly HashSet<string> _unused =
    [
        with(StringComparer.Ordinal),
        .. config.Mistakes.SelectMany(name => name.Value.Keys.Select(text => Key(name.Key, text))),
        .. config.AddedParameters.SelectMany(name => name.Value.Keys.Select(parameter => Key(name.Key, parameter))),
        .. config.FriendlySentences.SelectMany(name => name.Value.Keys.Select(sentence => Key(name.Key, sentence))),
    ];

    /// <summary>An entry without a match is a leftover, or SDL has changed the text that somebody has read.</summary>
    public IEnumerable<string> Unused => _unused.Select(entry => $"the entry {entry} of 'documentation' matches nothing");

    public string Correct(string name, string comment)
    {
        foreach (var (wrong, right) in config.Mistakes.GetValueOrDefault(name) ?? [])
        {
            var corrected = comment.Replace(wrong, right, StringComparison.Ordinal);
            Use(corrected != comment, name, wrong);
            comment = corrected;
        }

        return comment;
    }

    public string? AddedParameter(string function, string parameter)
    {
        var text = config.AddedParameters.GetValueOrDefault(function)?.GetValueOrDefault(parameter);
        Use(text is not null, function, parameter);
        return text;
    }

    /// <summary>Says whether somebody has decided about a sentence, and gives what the friendly forms say for it.</summary>
    public bool TryDecide(string function, string sentence, out string text)
    {
        text = sentence;

        if (config.FriendlySentences.GetValueOrDefault(function)?.TryGetValue(Sentences.Normalize(sentence), out var decided) != true)
        {
            return false;
        }

        Use(isUsed: true, function, Sentences.Normalize(sentence));
        text = decided ?? sentence;
        return true;
    }

    private void Use(bool isUsed, string name, string entry)
    {
        if (isUsed)
        {
            _unused.Remove(Key(name, entry));
        }
    }

    private static string Key(string name, string entry) => $"{name}: '{entry}'";
}
