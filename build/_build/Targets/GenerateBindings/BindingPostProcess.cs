using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Targets.GenerateBindings.PostProcess.Config;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings;

internal static class BindingPostProcess
{
    public static IEnumerable<PostProcessPass> Invocations(IReadOnlyList<BindingGenerationConfig> families)
    {
        string[] modes =
            [
                "platform-delta", "fixed-buffer", "strip-varargs", "enum-comparison", "libraryimport", "flags-detect", "guid-substitute", "bool-struct", "clong-dispatch",
                "uniform-opaque", "callback-typing", "callback-field", "audio-cvt", "element-indexer", "pointer-aligned", "struct-layout", "constant-filter",
                "enum-typing", "explicit-enum-bases", "record-types", "friendly-forms",
            ];

        foreach (var mode in modes)
        {
            foreach (var codegen in GenerationPlan.Codegens)
            {
                if ((mode is "libraryimport" or "fixed-buffer" && codegen != "Modern") || (mode == "callback-typing" && codegen != "Compat"))
                {
                    continue;
                }

                foreach (var family in families)
                {
                    if (mode == "audio-cvt" && (!family.IsCoreLib || !GenerationPlan.Headers(family).Contains("SDL_audio.h", StringComparer.Ordinal)))
                    {
                        continue;
                    }

                    yield return new PostProcessPass(mode, codegen, family);
                }
            }
        }
    }

    public static async Task ApplyAsync(ICakeContext context, FamilyConfig config, BindingGenerationConfig profile, DirectoryPath directory, string mode)
    {
        var files = new GeneratedSyntaxFiles(context);

        if (!files.DirectoryExists(directory))
        {
            return;
        }

        var family = UniformOpaqueFamilyIdentity.Resolve(directory.FullPath, profile.ManagedNamespace, config);

        switch (mode)
        {
            case "platform-delta":
                await new PlatformDeltaPostProcessor(config.PlatformViews()).ProcessAsync(files, directory, directory);
                break;
            case "fixed-buffer":
                await files.RewriteAsync(directory, directory, new FixedBufferRewriter());
                break;
            case "strip-varargs":
                await StripVarargsRewriter.ApplyAsync(files, directory, config.PreformattedFunctions(family));
                break;
            case "enum-comparison":
                await files.RewriteAsync(directory, directory, new EnumComparisonRewriter());
                break;
            case "libraryimport":
                await files.RewriteAsync(directory, directory, new DllImportToLibraryImportRewriter());
                break;
            case "flags-detect":
                await files.RewriteAsync(directory, directory, new FlagsAttributeRewriter(config.FlagsAllowList(family)));
                break;
            case "guid-substitute":
                await files.RewriteAsync(directory, directory, new GuidSubstitutionRewriter());
                break;
            case "bool-struct":
                await files.RewriteAsync(directory, directory, new SdlBoolStructRewriter());
                break;
            case "clong-dispatch":
                var backend = ClongDualDispatchRewriter.DetectMode(directory.FullPath);
                await files.RewriteAsync(directory, directory, new ClongDualDispatchRewriter(backend, config.ClongMethods(family)));
                break;
            case "uniform-opaque":
                await UniformOpaqueHandles.ApplyAsync(context, directory, directory, config, profile.OwnerMode, profile.ManagedNamespace);
                break;
            case "callback-typing":
                await CompatCallbackTyping.ApplyAsync(files, directory);
                break;
            case "callback-field":
                await CallbackFieldRewriter.ApplyAsync(files, directory);
                break;
            case "audio-cvt":
                await AudioCvtRewriter.ApplyAsync(files, directory);
                break;
            case "element-indexer":
                await files.RewriteAsync(directory, directory, new ElementIndexerRewriter());
                break;
            case "pointer-aligned":
                await files.RewriteAsync(directory, directory, new PointerAlignedFieldRewriter());
                break;
            case "struct-layout":
                await files.RewriteAsync(directory, directory, new StructLayoutSequentialRewriter());
                break;
            case "constant-filter":
                await files.RewriteAsync(directory, directory, new ConstantFilterRewriter());
                break;
            case "enum-typing":
                await EnumTyping.ApplyAsync(files, directory, profile);
                break;
            case "explicit-enum-bases":
                await files.RewriteAsync(directory, directory, new ExplicitEnumBases());
                break;
            case "record-types":
                await RecordTypesRewriter.ApplyAsync(files, directory, profile, config.RecordNames(family));
                break;
            case "friendly-forms":
                await ApplyFormsAsync(files, directory, profile, config.RecordNames(family));
                break;
            default:
                throw new InvalidOperationException($"Unknown postprocess mode '{mode}'.");
        }
    }

    private static async Task ApplyFormsAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile, IReadOnlySet<string> records)
    {
        await FriendlyFormsRewriter.ApplyAsync(files, directory, profile);
        await CallbackFormsRewriter.ApplyAsync(files, directory, profile);

        if (directory.GetDirectoryName() == "Modern")
        {
            await MemorySafetyRewriter.ApplyAsync(files, directory, records.Select(record => record + "Ptr"));
        }
    }
}
