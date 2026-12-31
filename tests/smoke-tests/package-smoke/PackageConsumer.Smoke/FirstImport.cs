using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.Image;

namespace PackageConsumer.Smoke;

public static class FirstImport
{
    [Before(Assembly)]
    public static void LoadFirstLibrary(AssemblyHookContext assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        if (TestContext.Parameters.TryGetValue("first", out var first))
        {
            var order = first.Single();
            var test = assembly.AllTests.Single(test => test.Metadata.TestName == nameof(PackageSmokeTests.Satellites_Use_The_Same_Core_And_Load_The_Packaged_Files));
            Console.WriteLine($"Process: {RuntimeInformation.ProcessArchitecture}, first import: {order}");
            test.StateBag["first"] = order switch
            {
                "core" => CoreVersion(),
                "satellite" => SDL_image.IMG_Linked_Version(),
                _ => throw new InvalidOperationException($"Unknown first import: {order}"),
            };
        }
    }

    internal static SDL_version CoreVersion()
    {
        SDL.SDL_GetVersion(out var version);
        return version;
    }
}
