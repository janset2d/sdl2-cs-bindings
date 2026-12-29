using Build.Tools.ForwardingLibrary;
using Build.Tools.Otool;
using Build.Tools.Readelf;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Models;

public sealed record ForwardingLibraryAction(FilePath RealLibrary, FilePath Output, string Rid) : DeploymentAction
{
    private string Name => Output.GetFilename().FullPath;
    private string Target => RealLibrary.GetFilename().FullPath;
    private string? MacOSArchitecture => Rid switch
    {
        Rids.OsxArm64 => "arm64",
        Rids.OsxX64 => "x86_64",
        Rids.LinuxX64 or Rids.LinuxArm64 => null,
        _ => throw new PlatformNotSupportedException($"Unsupported forwarding library target '{Rid}'."),
    };

    internal void Create(ICakeContext context)
    {
        context.CreateForwardingLibrary(new ForwardingLibrarySettings(RealLibrary, Name, Output) { MacOSArchitecture = MacOSArchitecture });
        Verify(context);
    }

    internal void Verify(ICakeContext context)
    {
        if (MacOSArchitecture is not { } architecture)
        {
            var elf = context.ReadElfLibrary(Output);

            if (elf.Soname != Name || elf.Needed is not [var needed] || needed != Target || elf.RunPath != "$ORIGIN" ||
                elf.GnuStackFlags is null || elf.GnuStackFlags.Contains('E', StringComparison.Ordinal))
            {
                throw new InvalidDataException($"{Output} must name only {Target}, use $ORIGIN and have a non-executable GNU_STACK. Read {elf}.");
            }

            context.VerifyElfHasNoCode(Output);
            return;
        }

        var dylib = context.ReadMachOLibrary(Output);
        var target = context.ReadMachOLibrary(RealLibrary);
        var header = context.Otool(new OtoolSettings(Output) { ShowLibraries = false, ShowHeader = true, Verbose = true });

        if (dylib.InstallName != $"@rpath/{Name}" || dylib.ReexportedLibraries is not [var link] || link != target.InstallName ||
            dylib.RPaths is not ["@loader_path"] || dylib.MinimumVersion != ForwardingLibraryTool.MinimumMacOSVersion ||
            !header.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains(architecture, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"{Output} must re-export {target.InstallName} through @loader_path for {architecture} " +
                $"on macOS {ForwardingLibraryTool.MinimumMacOSVersion}. Read {dylib}.");
        }
    }
}
