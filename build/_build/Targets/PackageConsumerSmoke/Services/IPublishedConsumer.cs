using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Cake.Core.IO;

namespace Build.Targets.PackageConsumerSmoke.Services;

public interface IPublishedConsumer
{
    public Task RunAsync(
        DirectoryPath root, EvaluatedProjectMetadata metadata, PackageFamilyVersionSet versions, string core,
        IReadOnlyDictionary<string, string> environment, string configuration);
}
