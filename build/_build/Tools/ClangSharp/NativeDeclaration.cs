namespace Build.Tools.ClangSharp;

public sealed record NativeDeclaration(string NativeName, string ManagedName, string File, uint Line,
    IReadOnlyList<(string Component, string Value)> Signature);
