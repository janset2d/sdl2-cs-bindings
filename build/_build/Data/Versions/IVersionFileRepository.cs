using Cake.Core.IO;

namespace Build.Data.Versions;

public interface IVersionFileRepository
{
    public PackageFamilyVersionSet Load(FilePath path);

    /// <summary>What a target got with <c>--versions-file</c>. No file and an empty one are refused.</summary>
    public PackageFamilyVersionSet Require(FilePath? path, string target);

    public Task SaveAsync(FilePath path, PackageFamilyVersionSet versions);
}
