using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.ConsolidateHarvest.Services;

/// <summary>
/// Replaces one staged artifact at a time. A failed move triggers restoration of the
/// previous artifact. A crash between renames can leave it under its backup name.
/// </summary>
public sealed class StagedArtifactSwapper(ICakeContext cakeContext)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));

    public void SwapAtomic(FilePath final, FilePath temp)
    {
        ArgumentNullException.ThrowIfNull(final);
        ArgumentNullException.ThrowIfNull(temp);

        if (!_cakeContext.FileExists(temp))
        {
            return;
        }

        if (!_cakeContext.FileExists(final))
        {
            _cakeContext.FileSystem.GetFile(temp).Move(final);
            return;
        }

        var backup = new FilePath($"{final.FullPath}.{Guid.NewGuid():N}.bak");
        Replace(final, temp, backup, static (system, source, destination) => system.GetFile(source).Move(destination));
        _cakeContext.DeleteFile(backup);
    }

    public void SwapAtomic(DirectoryPath final, DirectoryPath temp)
    {
        ArgumentNullException.ThrowIfNull(final);
        ArgumentNullException.ThrowIfNull(temp);

        if (!_cakeContext.DirectoryExists(temp))
        {
            return;
        }

        if (!_cakeContext.DirectoryExists(final))
        {
            _cakeContext.FileSystem.GetDirectory(temp).Move(final);
            return;
        }

        var backup = new DirectoryPath($"{final.FullPath}.{Guid.NewGuid():N}.bak");
        Replace(final, temp, backup, static (system, source, destination) => system.GetDirectory(source).Move(destination));
        _cakeContext.DeleteDirectory(backup, new DeleteDirectorySettings { Recursive = true, Force = true });
    }

    private void Replace<TPath>(TPath final, TPath temp, TPath backup, Action<IFileSystem, TPath, TPath> move)
        where TPath : Cake.Core.IO.Path
    {
        var system = _cakeContext.FileSystem;
        move(system, final, backup);

        try
        {
            move(system, temp, final);
        }
        catch (Exception moveError)
        {
            try
            {
                move(system, backup, final);
            }
            catch (Exception restoreError)
            {
                throw new CakeException(
                    $"Could not replace '{final.FullPath}': {moveError.Message}. Could not restore it from '{backup.FullPath}': {restoreError.Message}. The backup remains there.",
                    new AggregateException(moveError, restoreError));
            }

            throw;
        }
    }
}
