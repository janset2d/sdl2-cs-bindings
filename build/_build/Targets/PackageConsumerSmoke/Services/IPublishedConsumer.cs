using Build.Data.Versions;
using Cake.Core.IO;

namespace Build.Targets.PackageConsumerSmoke.Services;

public interface IPublishedConsumer
{
    public Task RunAsync(
        DirectoryPath root, IReadOnlyList<string> frameworks, PackageFamilyVersionSet versions, IReadOnlyDictionary<string, string> environment, string configuration);
}
