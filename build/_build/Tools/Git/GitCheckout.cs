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

    /// <summary>Whether HEAD is this commit or comes after it. Needs the whole history.</summary>
    internal bool Contains(string commit) => context.GitLog(paths.RepoRoot, int.MaxValue).Any(entry => entry.Sha == commit);

    /// <summary>Every path that differs between a commit of this checkout and HEAD. A renamed file counts with both names.</summary>
    internal IEnumerable<string> ChangedSince(string commit) =>
        context.GitDiff(paths.RepoRoot, commit, "HEAD").SelectMany(file => new[] { file.OldPath, file.Path }).Distinct(StringComparer.Ordinal);

    /// <summary>Every path that differs between the first parent and HEAD.</summary>
    internal IEnumerable<string> ChangedInHead()
    {
        try
        {
            // GitDiff takes an unknown commit for an empty one, and everything would count as changed. The lookup refuses it.
            var parent = context.GitLogLookup(paths.RepoRoot, "HEAD^1").Sha;
            return ChangedSince(parent);
        }
        catch (ArgumentNullException ex)
        {
            throw new CakeException("The first parent of HEAD is not in this checkout. Fetch at least two commits.", ex);
        }
    }
}
