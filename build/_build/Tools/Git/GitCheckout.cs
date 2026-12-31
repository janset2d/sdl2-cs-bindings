using Build.Host.Paths;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Git;
using LibGit2Sharp;

namespace Build.Tools.Git;

public sealed class GitCheckout(ICakeContext context, IPathService paths, Func<bool>? readStatus = null)
{
    internal bool HasChanges()
    {
        try
        {
            return context.Environment.GetEnvironmentVariable("JANSET_ORIGINAL_SOURCE_CHANGED") is not (null or "0")
                || (readStatus?.Invoke() ?? context.GitHasUncommitedChanges(paths.RepoRoot));
        }
        catch (Exception ex) when (ex is LibGit2SharpException or IOException or UnauthorizedAccessException)
        {
            context.Log.Warning("Cannot read Git status. Treating sources as changed: {0}", ex.Message);
            return true;
        }
    }
}
