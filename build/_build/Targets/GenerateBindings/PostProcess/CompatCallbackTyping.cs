using Cake.Core.IO;
using Microsoft.CodeAnalysis.CSharp;

namespace Build.Targets.GenerateBindings.PostProcess;

internal static class CompatCallbackTyping
{
    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath compat)
    {
        var modern = compat.GetParent().Combine("Modern");
        var types = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var file in files.Enumerate(modern).Select(file => file.Path))
        {
            var relative = modern.GetRelativePath(file).FullPath;
            var root = CSharpSyntaxTree.ParseText(await files.ReadAsync(file)).GetCompilationUnitRoot();

            foreach (var (key, type) in CallbackSlots.Collect(root))
            {
                types[$"{relative}|{key}"] = type;
            }
        }

        foreach (var file in files.Enumerate(compat).Select(file => file.Path))
        {
            var relative = compat.GetRelativePath(file).FullPath;
            var root = CSharpSyntaxTree.ParseText(await files.ReadAsync(file)).GetCompilationUnitRoot();
            var rewritten = new CompatCallbackTypingRewriter(relative, types).Visit(root)!;

            if (CallbackSlots.FindIntPtr(rewritten) is { } left)
            {
                throw new InvalidOperationException($"callback-typing: '{relative}' keeps an IntPtr slot: {left.Parent}.");
            }

            if (!ReferenceEquals(root, rewritten))
            {
                await files.WriteAllTextLfAsync(file, rewritten.ToFullString());
            }
        }
    }
}
