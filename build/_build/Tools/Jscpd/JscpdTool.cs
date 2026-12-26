using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Jscpd;

/// <summary>Runs the pinned jscpd through Node.</summary>
public sealed class JscpdTool(IFileSystem fileSystem, ICakeEnvironment environment, IProcessRunner processRunner, IToolLocator tools)
    : Tool<JscpdSettings>(fileSystem, environment, processRunner, tools)
{
    protected override string GetToolName() => "jscpd";

    protected override IEnumerable<string> GetToolExecutableNames() => ["node", "node.exe"];

    /// <summary>Returns the exit code: jscpd ends with an error when it finds a new clone or passes a ceiling, and its report says which.</summary>
    public int Detect(JscpdSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var arguments = new ProcessArgumentBuilder()
            .AppendQuoted(settings.Script.FullPath)
            .Append("--config")
            .AppendQuoted(settings.Config.FullPath)
            .Append("--reporters json,sarif --output")
            .AppendQuoted(settings.Output.FullPath);

        if (settings.UpdateBaseline)
        {
            arguments.Append("--update-baseline");
        }

        var exitCode = 0;
        settings.HandleExitCode = _ => true;
        Run(settings, arguments, new ProcessSettings(), process => exitCode = process.GetExitCode());

        return exitCode;
    }
}
