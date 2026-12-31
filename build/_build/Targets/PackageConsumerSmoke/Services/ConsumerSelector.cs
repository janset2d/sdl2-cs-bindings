using Build.Data.Manifest;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host;
using Cake.Core;

namespace Build.Targets.PackageConsumerSmoke.Services;

/// <summary>Checks the packages and picks the framework before a target cleans its folder and publishes the consumer.</summary>
public sealed class ConsumerSelector(IManifestRepository manifest, IVersionFileRepository versions, IProjectMetadataReader metadata)
{
    internal sealed record Selection(PackageFamilyVersionSet Wave, string Framework);

    internal Selection Select(BuildContext context, string target, bool latest)
    {
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException($"{target} requires --versions-file <path>."));
        PackageConsumerSmokeTask.RequireCompleteWave(target, manifest.Load(), wave);
        var result = metadata.Read(context.Paths.PackageConsumerSmokeProject);
        var info = result.IsSuccess ? result.Value : throw new CakeException(result.Error.Message);
        var (property, value) = latest
            ? (nameof(info.LatestTargetFramework), info.LatestTargetFramework)
            : (nameof(info.DefaultTargetFramework), info.DefaultTargetFramework);
        return new Selection(wave, PublishedConsumer.RequireFramework(PublishedConsumer.PublishFrameworks(info), property, value));
    }
}
