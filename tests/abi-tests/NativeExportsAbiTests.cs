#if NET
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;

namespace Janset.SDL2.AbiTests;

/// <summary>.NET Framework loads the same native files, and it has neither NativeLibrary nor the attribute that names the system of a function.</summary>
public sealed class NativeExportsAbiTests
{
    /// <summary>One function of each library that is linked in. Another copy in the process could take its place when it is visible.</summary>
    private static readonly string[] Hidden = ["FT_Init_FreeType", "WebPDecode", "dav1d_open", "op_open_file", "opus_decode"];

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Arguments(typeof(SDL))]
    [Arguments(typeof(SDL_image))]
    [Arguments(typeof(SDL_mixer))]
    [Arguments(typeof(SDL_ttf))]
    [Arguments(typeof(SDL2_gfx))]
    [Arguments(typeof(SDL_net))]
    public async Task Library_Should_Show_Every_Imported_Function_And_None_Of_Its_Dependencies(Type bindings)
    {
        var imports = bindings
            .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
            .Select(method => (Method: method, Import: method.GetCustomAttribute<DllImportAttribute>()))
            .Where(item => item.Import is not null && IsForThisSystem(item.Method))
            .Select(item => (item.Method.Name, Entry: item.Import!.EntryPoint ?? item.Method.Name, Library: item.Import.Value))
            .ToArray();
        await Assert.That(imports).IsNotEmpty();

        var name = imports[0].Library;
        var library = NativeLibrary.Load(name, bindings.Assembly, searchPath: null);
        var missing = imports.Where(import => !NativeLibrary.TryGetExport(library, import.Entry, out _)).Select(import => import.Entry);
        var visible = Hidden.Where(function => NativeLibrary.TryGetExport(library, function, out _));
        var misnamed = imports.Where(import => !import.Name.StartsWith(import.Entry, StringComparison.Ordinal)).Select(import => $"{import.Name} calls {import.Entry}");

        await Assert.That(missing).IsEmpty().Because($"the bindings import them from {name} on {RuntimeInformation.RuntimeIdentifier}");
        await Assert.That(visible).IsEmpty().Because($"{name} on {RuntimeInformation.RuntimeIdentifier} shows only its own functions");
        await Assert.That(misnamed).IsEmpty().Because("a method has the name of its C function, or that name with an ending");
    }

    /// <summary>The Xbox functions carry the name of Windows, because .NET has none for that system.</summary>
    private static bool IsForThisSystem(MethodInfo method)
    {
        var systems = method.GetCustomAttributes<SupportedOSPlatformAttribute>().Select(attribute => attribute.PlatformName).ToArray();
        return !method.Name.StartsWith("SDL_GDK", StringComparison.Ordinal) && (systems.Length == 0 || systems.Any(OperatingSystem.IsOSPlatform));
    }
}
#endif
