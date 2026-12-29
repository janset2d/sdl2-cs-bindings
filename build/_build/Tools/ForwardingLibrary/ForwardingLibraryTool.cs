using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.ForwardingLibrary;

public sealed class ForwardingLibraryTool(ICakeContext context)
    : Tool<ForwardingLibrarySettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    private readonly PlatformFamily _platform = context.Environment.Platform.Family;
    private readonly string _compiler = context.Environment.Platform.Family == PlatformFamily.OSX
        ? "clang"
        : context.Environment.GetEnvironmentVariable("CC") ?? "gcc";

    protected override string GetToolName() => _compiler;

    protected override IEnumerable<string> GetToolExecutableNames() => [_compiler];

    public void Create(ForwardingLibrarySettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (_platform == PlatformFamily.Linux)
        {
            var compiler = new FilePath(_compiler);

            if (!compiler.IsRelative)
            {
                settings.ToolPath = compiler;
            }

            Run(settings, LinuxArguments(settings));
        }
        else if (_platform == PlatformFamily.OSX)
        {
            Run(settings, MacOSArguments(settings));
        }
        else
        {
            throw new PlatformNotSupportedException("Forwarding libraries require Linux or macOS.");
        }
    }

    private static ProcessArgumentBuilder LinuxArguments(ForwardingLibrarySettings settings) =>
        new ProcessArgumentBuilder()
            .Append("-shared -nostdlib -s -o")
            .AppendQuoted(settings.Output.FullPath)
            .Append("-Wl,--no-as-needed")
            .AppendQuoted(settings.RealLibrary.FullPath)
            .Append("-Wl,-rpath,$ORIGIN")
            .Append("-Wl,--allow-shlib-undefined")
            .AppendQuoted($"-Wl,-soname,{settings.ForwardedName}")
            // Without object files the linker can omit GNU_STACK, which newer loaders reject.
            .Append("-Wl,-z,noexecstack");

    private static ProcessArgumentBuilder MacOSArguments(ForwardingLibrarySettings settings)
    {
        if (settings.MacOSArchitecture is not ("arm64" or "x86_64"))
        {
            throw new ArgumentException("The macOS architecture must be arm64 or x86_64.", nameof(settings));
        }

        return new ProcessArgumentBuilder()
            .Append("-arch")
            .Append(settings.MacOSArchitecture)
            .Append("-mmacosx-version-min=11.0 -dynamiclib -o")
            .AppendQuoted(settings.Output.FullPath)
            .Append("-install_name")
            .AppendQuoted($"@rpath/{settings.ForwardedName}")
            .Append("-Wl,-rpath,@loader_path")
            .AppendQuoted($"-Wl,-reexport_library,{settings.RealLibrary.FullPath}");
    }
}
