using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.ForwardingLibrary;

public sealed class ForwardingLibraryTool(ICakeContext context)
    : Tool<ForwardingLibrarySettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    internal static readonly Version MinimumMacOSVersion = new(11, 0);

    private readonly PlatformFamily _platform = context.Environment.Platform.Family;
    private readonly string _compiler = Compiler(context.Environment);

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
                settings.ToolPath ??= compiler;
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

    private static string Compiler(ICakeEnvironment environment)
    {
        if (environment.Platform.Family == PlatformFamily.OSX)
        {
            return "clang";
        }

        var named = environment.GetEnvironmentVariable("CC");
        return string.IsNullOrWhiteSpace(named) ? "gcc" : named;
    }

    private static ProcessArgumentBuilder LinuxArguments(ForwardingLibrarySettings settings) =>
        new ProcessArgumentBuilder()
            .Append("-shared -nostdlib -s -o")
            .AppendQuoted(settings.Output.FullPath)
            .Append("-Wl,--no-as-needed")
            .AppendQuoted(settings.RealLibrary.FullPath)
            // Without this some linkers write an RPATH, which outranks LD_LIBRARY_PATH.
            .Append("-Wl,--enable-new-dtags")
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
            .Append($"-mmacosx-version-min={MinimumMacOSVersion} -dynamiclib -o")
            .AppendQuoted(settings.Output.FullPath)
            .Append("-install_name")
            .AppendQuoted($"@rpath/{settings.ForwardedName}")
            .Append("-Wl,-rpath,@loader_path")
            // -Wl splits its value at every comma, and a path may hold one.
            .Append("-Xlinker -reexport_library -Xlinker")
            .AppendQuoted(settings.RealLibrary.FullPath);
    }
}
