using System.Globalization;
using Build.Tools.Vcpkg.Settings;
using Cake.Common;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Tools.Vcpkg;

public sealed class VcpkgBootstrapTool(ICakeContext cakeContext)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));

    public void Bootstrap(VcpkgBootstrapSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (_cakeContext.Environment.Platform.Family == PlatformFamily.Windows)
        {
            RunBootstrapCommand(
                fileName: "cmd",
                arguments: new ProcessArgumentBuilder().Append("/c").AppendQuoted(settings.WindowsScript.FullPath),
                workingDirectory: settings.VcpkgRoot,
                description: "vcpkg bootstrap (Windows)");
            return;
        }

        RunBootstrapCommand(
            fileName: "bash",
            arguments: new ProcessArgumentBuilder().AppendQuoted(settings.UnixScript.FullPath),
            workingDirectory: settings.VcpkgRoot,
            description: "vcpkg bootstrap (Unix)");
    }

    private void RunBootstrapCommand(
        string fileName,
        ProcessArgumentBuilder arguments,
        DirectoryPath workingDirectory,
        string description)
    {
        var exitCode = _cakeContext.StartProcess(fileName, new ProcessSettings { Arguments = arguments, WorkingDirectory = workingDirectory });

        if (exitCode != 0)
        {
            throw new CakeException(string.Create(
                CultureInfo.CurrentCulture, $"{description} failed with exit code {exitCode}. Command: {fileName} {arguments.RenderSafe()}."));
        }
    }
}
