using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Targets.GenerateBindings.PostProcess.Config;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings;

internal static class BindingPostProcess
{
    public static IEnumerable<(string Mode, string Codegen, BindingGenerationConfig Family)> Invocations(IReadOnlyList<BindingGenerationConfig> families)
    {
        string[] modes =
            [
                "platform-delta", "fixed-buffer", "strip-varargs", "libraryimport", "flags-detect", "guid-substitute", "bool-struct", "clong-dispatch",
                "uniform-opaque", "callback-typing", "callback-field", "audio-cvt", "element-indexer", "pointer-aligned", "struct-layout", "constant-filter",
                "enum-typing", "explicit-enum-bases",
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

                    yield return (mode, codegen, family);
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
                var buffers = new FixedBufferRewriter();
                await files.RewriteAsync(directory, directory, buffers, () => buffers.AnyChanges, buffers.Reset);
                break;
            case "strip-varargs":
                await StripVarargsRewriter.ApplyAsync(files, directory, config.PreformattedFunctions(family));
                break;
            case "libraryimport":
                var imports = new DllImportToLibraryImportRewriter();
                await files.RewriteAsync(directory, directory, imports, () => imports.AnyChanges, imports.Reset);
                break;
            case "flags-detect":
                var flags = new FlagsAttributeRewriter(config.FlagsAllowList(family));
                await files.RewriteAsync(directory, directory, flags, () => flags.AnyChanges, flags.Reset);
                break;
            case "guid-substitute":
                var guid = new GuidSubstitutionRewriter();
                await files.RewriteAsync(directory, directory, guid, () => guid.AnyChanges, guid.Reset);
                break;
            case "bool-struct":
                var boolStruct = new SdlBoolStructRewriter();
                await files.RewriteAsync(directory, directory, boolStruct, () => boolStruct.AnyChanges, boolStruct.Reset);
                break;
            case "clong-dispatch":
                var clong = new ClongDualDispatchRewriter(ClongDualDispatchRewriter.DetectMode(directory.FullPath), config.ClongMethods(family));
                await files.RewriteAsync(directory, directory, clong, () => clong.AnyChanges, clong.Reset);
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
                var indexers = new ElementIndexerRewriter();
                await files.RewriteAsync(directory, directory, indexers, () => indexers.AnyChanges, indexers.Reset);
                break;
            case "pointer-aligned":
                var aligned = new PointerAlignedFieldRewriter();
                await files.RewriteAsync(directory, directory, aligned, () => aligned.AnyChanges, aligned.Reset);
                break;
            case "struct-layout":
                var layout = new StructLayoutSequentialRewriter();
                await files.RewriteAsync(directory, directory, layout, () => layout.AnyChanges, layout.Reset);
                break;
            case "constant-filter":
                var constants = new ConstantFilterRewriter();
                await files.RewriteAsync(directory, directory, constants, () => constants.AnyChanges, constants.Reset);
                break;
            case "enum-typing":
                await EnumTyping.ApplyAsync(files, directory, profile);
                break;
            case "explicit-enum-bases":
                var enumBases = new ExplicitEnumBases();
                await files.RewriteAsync(directory, directory, enumBases, () => enumBases.AnyChanges, enumBases.Reset);
                break;
            default:
                throw new InvalidOperationException($"Unknown postprocess mode '{mode}'.");
        }
    }
}
