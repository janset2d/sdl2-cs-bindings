using System.Text.Json;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

/// <summary>What the generator does not write, somebody has to keep right by hand. It stays small and has a reason.</summary>
[GitWorkTreeOnly]
public sealed class HandWrittenBindingsGateTests
{
    /// <summary>
    /// The files of the packages that no generation renews, each with the reason why no rule of the generator writes it. A file in
    /// <c>Support</c> stands in every family with the same content.
    /// </summary>
    private static readonly Dictionary<string, string> Reasons = new(StringComparer.Ordinal)
    {
        ["*/Support/DisableRuntimeMarshalling.cs"] = "It belongs to the assembly and to no declaration of a header.",
        ["*/Support/NativeTypeNameAttribute.cs"] = "The generated code only uses it.",
        ["SDL2.Core/CallbackFailure.cs"] = "Every callback form shares it, and a generated copy in each would be the same.",
        ["SDL2.Core/CallbackTable.cs"] = "Every callback form shares it, and a generated copy in each would be the same.",
        ["SDL2.Core/ICallbackOwners.cs"] = "Every function that ends a callback by its owner shares it.",
        ["SDL2.Core/NativeText.cs"] = "The forms with UTF-8 and Latin-1 share it, and a generated copy in each would be the same.",
        ["SDL2.Core/PixelBuffer.cs"] = "No header says how many bytes a pitch and a format need.",
        ["SDL2.Core/PointerAligned64.cs"] = "The generated 64-bit fields share it.",
        ["SDL2.Core/PreformattedText.cs"] = "The variadic forms share it, and a generated copy in each would be the same.",
        ["SDL2.Core/SDL.cs"] = "The parser cannot translate a macro with a text, a comma, a variable argument or the byte order. Older frameworks lack PtrToStringUTF8.",
        ["SDL2.Image/SDL_image.cs"] = "The parser cannot name a class of another assembly.",
        ["SDL2.Mixer/SDL_mixer.cs"] = "The parser cannot name a class of another assembly, and one format follows the byte order.",
        ["SDL2.Net/SDL_net.cs"] = "An inline function or a macro of C casts a socket to the generic one, and C# has no cast between two handles.",
        ["SDL2.Ttf/SDL_ttf.cs"] = "The parser cannot name a class of another assembly.",
    };

    /// <summary>
    /// The version and the port revision at which somebody read the source of a library for what no tool compares: the lengths of spans and
    /// pixels, what SDL keeps after a call, who frees, and which thread calls back. A port revision can bring a patch of the source.
    /// </summary>
    private static readonly Dictionary<string, string> ReadAt = new(StringComparer.Ordinal)
    {
        ["SDL2"] = "2.32.10#1",
        ["SDL2_image"] = "2.8.12#0",
        ["SDL2_mixer"] = "2.8.2#1",
        ["SDL2_ttf"] = "2.24.0#0",
        ["SDL2_gfx"] = "1.1.0#0",
        ["SDL2_net"] = "2.2.0#3",
    };

    [Test]
    public async Task EveryFile_Should_Say_Why_The_Generator_Does_Not_Write_It()
    {
        var files = RepositoryFiles.Tracked
            .Where(path => path.StartsWith("src/", StringComparison.Ordinal)
                && path.EndsWith(".cs", StringComparison.Ordinal)
                && !path.Contains("/Generated/", StringComparison.Ordinal))
            .Select(path => path.Contains("/Support/", StringComparison.Ordinal) ? $"*/Support/{Path.GetFileName(path)}" : path["src/".Length..])
            .ToHashSet(StringComparer.Ordinal);

        await Assert.That(files.Except(Reasons.Keys, StringComparer.Ordinal))
            .IsEmpty()
            .Because("a rule of the generator that serves every such function comes first; when none can, name the file here with the reason");
        await Assert.That(Reasons.Keys.Except(files, StringComparer.Ordinal)).IsEmpty().Because("the file is gone, so its reason goes too");
    }

    [Test]
    public async Task PinnedLibraries_Should_Be_The_Ones_Whose_Source_Was_Read()
    {
        using var manifest = JsonDocument.Parse(RepositoryFiles.ReadText("build/manifest.json")!);
        var unread = manifest.RootElement
            .GetProperty("library_manifests")
            .EnumerateArray()
            .Select(library => (Name: library.GetProperty("name").GetString()!, Version: $"{library.GetProperty("vcpkg_version")}#{library.GetProperty("vcpkg_port_version")}"))
            .Where(library => ReadAt.GetValueOrDefault(library.Name) != library.Version)
            .Select(library => $"{library.Name} {library.Version}");

        await Assert.That(unread)
            .IsEmpty()
            .Because("no tool compares what somebody read in the old source: read again what the page about generator maintenance " +
                "lists for an upstream release, then write the version here");
    }
}
