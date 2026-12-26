using Build.Targets.GenerateBindings.PostProcess.Config;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings.PostProcess;

internal static class UniformOpaqueHandles
{
    public static async Task ApplyAsync(
        ICakeContext context,
        DirectoryPath inputDirectory,
        DirectoryPath outputDirectory,
        FamilyConfig config,
        bool? ownerMode,
        string handlesNamespace)
    {
        var files = new GeneratedSyntaxFiles(context);
        var family = UniformOpaqueFamilyIdentity.Resolve(outputDirectory.FullPath, handlesNamespace, config);
        var (autoDetect, forceOpaque) = config.OpaqueHandles(family, includeCoreHandles: true);
        var (ownedAutoDetect, ownedForceOpaque) = config.OpaqueHandles(family, includeCoreHandles: false);
        var handleNames = new HashSet<string>(autoDetect, StringComparer.Ordinal);
        handleNames.UnionWith(forceOpaque);
        var discovered = await OpaqueHandleEmitRewriter.DiscoverAutoDetectedHandlesAsync(files, inputDirectory);
        OpaqueHandleEmitRewriter.ReportDrift(discovered, ownedAutoDetect, handleNames, config.PackageFamilyId(family), context.Log);
        var isOwner = ownerMode ?? config.OwnerMode(family);
        var (typedefHandles, knownTypedefNames) = config.TypedefHandles(family, isOwner);
        var rewriter = new OpaqueHandleEmitRewriter(handleNames, knownTypedefNames, config.PublicClass(family), config.Namespace(family));
        await files.RewriteAsync(inputDirectory, outputDirectory, rewriter, () => rewriter.AnyChanges, rewriter.Reset);
        ownedAutoDetect.UnionWith(ownedForceOpaque);
        rewriter.ValidateTypedefPositions(typedefHandles);
        await UniformOpaqueOwnerMode.EmitConsolidatedHandlesFileIfOwnerAsync(
            files, outputDirectory, ownedAutoDetect, isOwner, handlesNamespace);
    }
}
