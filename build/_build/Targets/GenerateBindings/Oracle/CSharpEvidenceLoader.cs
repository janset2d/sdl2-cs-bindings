using Build.Host.Cake;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings.Oracle;

internal static class CSharpEvidenceLoader
{
    public static Task<SourceEvidence> LoadPathAsync(ICakeContext context, DirectoryPath repoRoot, string relativePath, bool modern = true)
        => LoadPathAsync(context, repoRoot, relativePath, [modern ? ["NET5_0_OR_GREATER"] : []]);

    public static async Task<SourceEvidence> LoadPathAsync(ICakeContext context, DirectoryPath repoRoot, string relativePath,
        IEnumerable<string[]> configurations, Action<string, string, string>? unreadableEntryPoint = null)
    {
        var path = repoRoot.CombineWithFilePath(relativePath);

        if (context.FileSystem.GetFile(path).Exists)
        {
            return new SourceEvidence(SourceStatus.Present, Extract(path, await context.ReadAllTextAsync(path)));
        }

        var directory = context.FileSystem.GetDirectory(repoRoot.Combine(relativePath));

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
            .Select(symbols => CSharpEvidenceExtractor.Extract(file.FullPath, source, symbols, unreadableEntryPoint))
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
