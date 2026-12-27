namespace Build.Tools.ClangSharp;

/// <summary>The comment that a header gives to one declaration.</summary>
/// <param name="Name">The C name. A field and an enum member have the name of their type before it, as in <c>SDL_Event.window</c>.</param>
/// <param name="Text">The comment with its marks.</param>
/// <param name="File">The header without its folder.</param>
/// <param name="Line">The line of the declaration.</param>
/// <param name="Parameters">The C names of the parameters of a function.</param>
public sealed record NativeComment(string Name, string Text, string File, uint Line, IReadOnlyList<string> Parameters);
