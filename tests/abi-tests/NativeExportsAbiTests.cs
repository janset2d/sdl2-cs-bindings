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
    private static readonly string[] Hidden = ["FT_Init_FreeType", "WebPDecode", "dav1d_open", "op_open_file", "opus_decode", "unpack_decorr_mono_pass_cont_x64"];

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
        ArgumentNullException.ThrowIfNull(bindings);
        var imports = bindings
            .GetTypeInfo()
            .DeclaredMethods
            .Select(method => (Method: method, Import: method.GetCustomAttribute<DllImportAttribute>()))
            .Where(item => item.Import is not null && IsForThisSystem(item.Method))
            .Select(item => (item.Method.Name, Entry: item.Import!.EntryPoint ?? item.Method.Name, Library: item.Import.Value))
            .ToArray();
        await Assert.That(imports).IsNotEmpty();

        var name = imports[0].Library;
        var library = NativeLibrary.Load(name, bindings.Assembly, searchPath: null);
        var missing = imports.Where(import => !NativeLibrary.TryGetExport(library, import.Entry, out _)).Select(import => import.Entry);
        var visible = Hidden.Where(function => NativeLibrary.TryGetExport(library, function, out _));
        // An import may have an ending, such as Ptr. The longest beginning of its name that is a C function is the one to call.
        var misnamed = imports
            .Select(import => (import.Name, import.Entry, Expected: Enumerable.Range(0, import.Name.Length)
                .Select(cut => import.Name[..^cut])
                .FirstOrDefault(beginning => NativeLibrary.TryGetExport(library, beginning, out _))))
            .Where(import => import.Entry != import.Expected)
            .Select(import => $"{import.Name} calls {import.Entry}, not {import.Expected}");

        await Assert.That(missing).IsEmpty().Because($"the bindings import them from {name} on {RuntimeInformation.RuntimeIdentifier}");
        await Assert.That(visible).IsEmpty().Because($"{name} on {RuntimeInformation.RuntimeIdentifier} shows only its own functions");
        await Assert.That(misnamed).IsEmpty().Because("each import calls the C function that it is named after");
    }

    /// <summary>
    /// The Xbox functions carry the name of Windows, because .NET has none for that system. Those of WinRT carry a name with a
    /// version, windows10.0.10240.0, which IsOSPlatform never matches, so they stay out too.
    /// </summary>
    private static bool IsForThisSystem(MethodInfo method)
    {
        var systems = method.GetCustomAttributes<SupportedOSPlatformAttribute>().Select(attribute => attribute.PlatformName).ToArray();
        return !method.Name.StartsWith("SDL_GDK", StringComparison.Ordinal) && (systems.Length == 0 || systems.Any(OperatingSystem.IsOSPlatform));
    }
}
#endif
