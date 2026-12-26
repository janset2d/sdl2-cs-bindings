using Cake.Core;
using Cake.Core.Annotations;

namespace Build.Tools.Jscpd;

[CakeAliasCategory("Jscpd")]
public static class JscpdAliases
{
    [CakeMethodAlias]
    public static int Jscpd(this ICakeContext context, JscpdSettings settings)
    {
        ArgumentNullException.ThrowIfNull(context);

        return new JscpdTool(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools).Detect(settings);
    }
}
