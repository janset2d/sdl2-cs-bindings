namespace Build.Tools.ClangSharp;

public interface IClangSharpNativeReader
{
    public Task VerifyAsync(string workingDirectory, ICollection<string> receipt, CancellationToken cancellationToken);

    public Task<IReadOnlyList<NativeDeclaration>> ReadAsync(ClangSharpSettings invocation, ICollection<string> receipt, CancellationToken cancellationToken);

    /// <summary>Reads the comments of functions, types, fields and enum members. Clang keeps none for a macro.</summary>
    public Task<IReadOnlyList<NativeComment>> ReadCommentsAsync(ClangSharpSettings invocation, ICollection<string> receipt, CancellationToken cancellationToken);
}
