using Cake.Core;
using Cake.Core.Annotations;

namespace Build.Tools.ForwardingLibrary;

[CakeAliasCategory("ForwardingLibrary")]
public static class ForwardingLibraryAliases
{
    [CakeMethodAlias]
    public static void CreateForwardingLibrary(this ICakeContext context, ForwardingLibrarySettings settings)
    {
        ArgumentNullException.ThrowIfNull(context);
        new ForwardingLibraryTool(context).Create(settings);
    }
}
