namespace Build.Tools.ClangSharp;

public interface IClangSharpNativeReader
{
    public Task VerifyAsync(string workingDirectory, ICollection<string> receipt, CancellationToken cancellationToken);

    public Task<IReadOnlyList<NativeDeclaration>> ReadAsync(ClangSharpSettings invocation, ICollection<string> receipt, CancellationToken cancellationToken);
}
