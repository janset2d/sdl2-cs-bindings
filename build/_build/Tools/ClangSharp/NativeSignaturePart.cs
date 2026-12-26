namespace Build.Tools.ClangSharp;

/// <summary>One comparable fact about a native type, such as a width or a calling convention, and where it applies.</summary>
public readonly record struct NativeSignaturePart(string Component, string Value);
