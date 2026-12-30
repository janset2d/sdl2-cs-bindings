using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.ConsolidateHarvest.Services;

/// <summary>
/// Replaces one staged artifact at a time. A failed move triggers restoration of the
/// previous artifact. A crash between renames can leave it under its backup name.
/// </summary>
public sealed class StagedArtifactSwapper(ICakeContext cakeContext)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));

    public void Replace(FilePath final, FilePath temp)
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

        var backup = new FilePath(BackupName(final));
        MoveWithRollback(final, temp, backup, static (system, source, destination) => system.GetFile(source).Move(destination));
    }

    public void Replace(DirectoryPath final, DirectoryPath temp)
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

        var backup = new DirectoryPath(BackupName(final));
        MoveWithRollback(final, temp, backup, static (system, source, destination) => system.GetDirectory(source).Move(destination));
    }

    private static string BackupName(Cake.Core.IO.Path final) => $"{final.FullPath}.{Guid.NewGuid():N}.bak";

    private void MoveWithRollback<TPath>(TPath final, TPath temp, TPath backup, Action<IFileSystem, TPath, TPath> move)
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

        DeleteBackup(backup);
    }

    private void DeleteBackup(Cake.Core.IO.Path backup)
    {
        try
        {
            if (backup is FilePath file)
            {
                _cakeContext.FileSystem.GetFile(file).Attributes &= ~FileAttributes.ReadOnly;
                _cakeContext.DeleteFile(file);
            }
            else if (backup is DirectoryPath directory)
            {
                _cakeContext.DeleteDirectory(directory, new DeleteDirectorySettings { Recursive = true, Force = true });
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            _cakeContext.Log.Warning("Could not delete backup '{0}': {1}", backup.FullPath, error.Message);
        }
    }
}
