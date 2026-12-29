using System.Globalization;
using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Tar;

public sealed class TarCreateSettings : ToolSettings
{
    public TarCreateSettings(FilePath archivePath, DirectoryPath baseDirectory, FilePath fileList)
    {
        ArchivePath = archivePath ?? throw new ArgumentNullException(nameof(archivePath));
        WorkingDirectory = baseDirectory ?? throw new ArgumentNullException(nameof(baseDirectory));
        FileList = fileList ?? throw new ArgumentNullException(nameof(fileList));
        HandleExitCode = code => code == 0 ? true : throw new CakeException(
            string.Create(CultureInfo.CurrentCulture, $"tar command failed with exit code {code} while creating archive {ArchivePath.FullPath}."));
    }

    public FilePath ArchivePath { get; }
    public FilePath FileList { get; }
}
