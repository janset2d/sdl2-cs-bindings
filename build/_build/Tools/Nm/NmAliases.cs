using Cake.Core;
using Cake.Core.Annotations;
using Cake.Core.IO;

namespace Build.Tools.Nm;

[CakeAliasCategory("Nm")]
public static class NmAliases
{
    [CakeMethodAlias]
    public static IReadOnlyList<string> ReadMachOExports(this ICakeContext context, FilePath filePath)
    {
        ArgumentNullException.ThrowIfNull(context);
        return new NmTool(context).ReadExports(new NmSettings(filePath));
    }
}
