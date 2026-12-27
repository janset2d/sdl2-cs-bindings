using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Janset.SDL2.AbiTests;

internal static class GraphicsCaseStartup
{
    internal const string CasePrefix = "graphics-case:";

    [ModuleInitializer]
    internal static void Initialize()
    {
        if (Environment.GetCommandLineArgs() is not [_, var argument])
        {
            return;
        }

        if (argument == GuardedBuffers.Argument)
        {
            Console.WriteLine(JsonSerializer.Serialize(GuardedBuffers.Run()));
            Console.Out.Flush();
            Environment.Exit(0);
        }

        if (argument == CallbackCrash.Argument)
        {
            CallbackCrash.Run();
            Environment.Exit(0);
        }

        if (!argument.StartsWith(CasePrefix, StringComparison.Ordinal))
        {
            return;
        }

        var name = argument[CasePrefix.Length..];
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
