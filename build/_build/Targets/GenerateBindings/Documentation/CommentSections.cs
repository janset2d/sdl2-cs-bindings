namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>One comment of SDL without its marks and commands. The texts are still the Markdown of SDL.</summary>
/// <param name="Body">The description. Its first paragraph is the summary.</param>
/// <param name="Parameters">The text of each parameter by its C name.</param>
/// <param name="Returns">What the function returns, or nothing.</param>
/// <param name="Closing">What ends the remarks: the version, the thread, a deprecation.</param>
/// <param name="SeeAlso">The names that SDL refers to.</param>
/// <param name="IsAboutGroup">A comment about a file or a group belongs to no declaration, although Clang hands it to the next one.</param>
internal sealed record CommentSections(
    string Body, IReadOnlyDictionary<string, string> Parameters, string Returns, IReadOnlyList<string> Closing, IReadOnlyList<string> SeeAlso, bool IsAboutGroup);
