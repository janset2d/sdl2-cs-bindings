using System.Globalization;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Docker;

internal sealed class DockerRunTool(ICakeContext context, DirectoryPath program, DirectoryPath packages)
    : Tool<ToolSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    protected override string GetToolName() => "docker";
    protected override IEnumerable<string> GetToolExecutableNames() => ["docker", "docker.exe"];

    internal void RunContainer(string image, string description, ProcessArgumentBuilder command, DirectoryPath? results = null)
    {
        var arguments = new ProcessArgumentBuilder()
            .Append("run --rm --workdir /tmp --env HOME=/tmp")
            .AppendSwitchQuoted("--mount", Mount(program, "/game"))
            .AppendSwitchQuoted("--mount", Mount(packages, "/packages"));

        if (results is not null)
        {
            context.EnsureDirectoryExists(results);
            arguments.AppendSwitchQuoted("--mount", Mount(results, "/results", readOnly: false));
        }

        arguments.AppendQuoted(image).AppendRange(command);
        Run(new ToolSettings
        {
            HandleExitCode = code => code == 0 ? true : throw new CakeException(code, $"{image} on {description} exited with code {code.ToString(CultureInfo.CurrentCulture)}."),
        }, arguments);
    }

    /// <summary>Quotes the source as a CSV field so Docker preserves commas and quotes after command-line parsing.</summary>
    private static string Mount(DirectoryPath source, string destination, bool readOnly = true) =>
        $"type=bind,\"src={source.FullPath.Replace("\"", "\"\"", StringComparison.Ordinal)}\",dst={destination}{(readOnly ? ",readonly" : "")}";
}
