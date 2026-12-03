using Cake.Core.IO;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal static class CompatCallbackTyping
{
    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath compat)
    {
        var modern = compat.GetParent().Combine("Modern");
        var types = new Dictionary<string, TypeSyntax>(StringComparer.Ordinal);

        foreach (var file in files.Enumerate(modern).Select(file => file.Path))
        {
            var relative = modern.GetRelativePath(file).FullPath;
            var root = CSharpSyntaxTree.ParseText(await files.ReadAsync(file)).GetCompilationUnitRoot();

            foreach (var (key, type) in CallbackSlots.Collect(root))
            {
                var slot = $"{relative}|{key}";

                if (types.TryGetValue(slot, out var previous) && !previous.IsEquivalentTo(type, topLevel: false))
                {
                    var first = previous.ToString();
                    var second = type.ToString();
                    throw new InvalidOperationException($"callback-typing: Modern callback slot '{slot}' has conflicting types '{first}' and '{second}'.");
                }

                types[slot] = type;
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
