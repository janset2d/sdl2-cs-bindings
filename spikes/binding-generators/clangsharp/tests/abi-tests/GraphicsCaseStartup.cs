using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Janset.SDL2.AbiTests;

internal static class GraphicsCaseStartup
{
    internal const string CaseVariable = "JANSET_SDL2_ABI_GRAPHICS_CASE";

    [ModuleInitializer]
    internal static void Initialize()
    {
        var name = Environment.GetEnvironmentVariable(CaseVariable);

        if (name is null)
        {
            return;
        }

        var testPlatformLoaded = AppDomain.CurrentDomain
            .GetAssemblies()
            .Any(assembly => string.Equals(assembly.GetName().Name, "Microsoft.Testing.Platform", StringComparison.Ordinal));
        var report = GraphicsLifecycle.Run(name, testPlatformLoaded);

        if (report is null)
        {
            Console.Error.WriteLine($"Unknown graphics case '{name}'.");
            Environment.Exit(2);
        }

        Console.WriteLine(JsonSerializer.Serialize(report));
        Console.Out.Flush();
        Environment.Exit(0);
    }
}
