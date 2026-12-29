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

    /// <summary>Returns the exit code for the ceiling and tool failures. The report marks new clones even when updating a baseline.</summary>
    public int Detect(JscpdSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var arguments = new ProcessArgumentBuilder()
            .AppendQuoted(settings.Script.FullPath)
            .Append("--config")
            .AppendQuoted(settings.Config.FullPath)
            .Append("--reporters json,sarif --output")
            .AppendQuoted(settings.Output.FullPath);

        if (settings.BaselineCopy is { } copy)
        {
            arguments.AppendSwitchQuoted("--baseline", copy.FullPath);
        }

        if (settings.UpdateBaseline || settings.BaselineCopy is not null)
        {
            arguments.Append("--update-baseline");
        }

        var exitCode = 0;
        settings.HandleExitCode = _ => true;
        Run(settings, arguments, new ProcessSettings(), process => exitCode = process.GetExitCode());

        return exitCode;
    }
}
