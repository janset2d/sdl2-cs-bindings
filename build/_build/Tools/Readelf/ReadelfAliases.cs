using Cake.Core;
using Cake.Core.Annotations;
using Cake.Core.IO;

namespace Build.Tools.Readelf;

[CakeAliasCategory("Readelf")]
public static class ReadelfAliases
{
    [CakeMethodAlias]
    public static ElfLibrary ReadElfLibrary(this ICakeContext context, FilePath filePath)
    {
        ArgumentNullException.ThrowIfNull(context);
        return new ReadelfTool(context).Read(new ReadelfSettings(filePath));
    }
}
