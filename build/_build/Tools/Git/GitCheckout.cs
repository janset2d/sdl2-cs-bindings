using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Git;
using LibGit2Sharp;

namespace Build.Tools.Git;

internal static class GitCheckout
{
    internal static bool HasChanges(ICakeContext context, DirectoryPath root, Func<bool>? readStatus)
    {
        try
        {
            return context.Environment.GetEnvironmentVariable("JANSET_ORIGINAL_SOURCE_CHANGED") is not (null or "0")
                || (readStatus?.Invoke() ?? context.GitHasUncommitedChanges(root));
        }
        catch (Exception ex) when (ex is LibGit2SharpException or IOException or UnauthorizedAccessException)
        {
            context.Log.Warning("Cannot read Git status. Treating sources as changed: {0}", ex.Message);
            return true;
        }
    }
}
