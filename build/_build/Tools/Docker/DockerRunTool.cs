using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Docker;

public sealed class DockerRunTool(ICakeContext context)
    : Tool<DockerRunSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
{
    private readonly ICakeEnvironment _environment = context.Environment;

    protected override string GetToolName() => "docker";

    protected override IEnumerable<string> GetToolExecutableNames() => ["docker", "docker.exe"];

    public void RunContainer(DockerRunSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var arguments = new ProcessArgumentBuilder().Append("run --rm");

        foreach (var (destination, source) in settings.ReadOnlyMounts)
        {
            arguments.Append("--mount").AppendQuoted($"type=bind,src={source.MakeAbsolute(_environment)},dst={destination},readonly");
        }

        foreach (var variable in settings.ContainerEnvironment)
        {
            arguments.Append("--env").AppendQuoted(variable);
        }

        arguments.AppendQuoted(settings.Image);

        foreach (var argument in settings.Command)
        {
            arguments.AppendQuoted(argument);
        }

        Run(settings, arguments);
    }
}
