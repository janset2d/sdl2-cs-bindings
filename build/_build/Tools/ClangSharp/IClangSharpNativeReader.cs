namespace Build.Tools.ClangSharp;

public interface IClangSharpNativeReader
{
    public Task<IReadOnlyList<NativeDeclaration>> ReadAsync(ClangSharpSettings invocation, ICollection<string> receipt, CancellationToken cancellationToken);
}
