using Build.Host.Cake;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings.Oracle;

internal static class CSharpEvidenceLoader
{
    public static Task<SourceEvidence> LoadPathAsync(ICakeContext context, DirectoryPath repoRoot, string relativePath, bool modern = true)
        => LoadPathAsync(context, repoRoot.Combine(relativePath), [modern ? ["NET5_0_OR_GREATER"] : []]);

    /// <summary>Reads one file or every C# file below a folder.</summary>
    public static async Task<SourceEvidence> LoadPathAsync(ICakeContext context, DirectoryPath fileOrFolder,
        IEnumerable<string[]> configurations, Action<string, string, string?>? invalidImport = null)
    {
        var path = new FilePath(fileOrFolder.FullPath);

        if (context.FileSystem.GetFile(path).Exists)
        {
            return new SourceEvidence(SourceStatus.Present, Extract(path, await context.ReadAllTextAsync(path)));
        }

        var directory = context.FileSystem.GetDirectory(fileOrFolder);

        if (directory.Exists)
        {
            var evidence = new CSharpEvidence([], [], []);

            foreach (var file in directory.GetFiles("*.cs", SearchScope.Recursive).Select(file => file.Path).OrderBy(path => path.FullPath, StringComparer.Ordinal))
            {
                evidence = Combine(evidence, Extract(file, await context.ReadAllTextAsync(file)));
            }

            return new SourceEvidence(SourceStatus.Present, evidence);
        }

        return new SourceEvidence(SourceStatus.Missing, new CSharpEvidence([], [], []));

        CSharpEvidence Extract(FilePath file, string source) => configurations
            .Select(symbols => CSharpEvidenceExtractor.Extract(file.FullPath, source, symbols, invalidImport))
            .Aggregate(Combine);
    }

    public static SourceEvidence Load(string path, string source, bool modern = true)
        => new(SourceStatus.Present, CSharpEvidenceExtractor.Extract(path, source, modern ? ["NET5_0_OR_GREATER"] : []));

    public static CSharpEvidence Combine(CSharpEvidence left, CSharpEvidence right)
        => new(
            [.. left.Functions, .. right.Functions],
            [.. left.Constants, .. right.Constants],
            [.. left.Types, .. right.Types]);
}
