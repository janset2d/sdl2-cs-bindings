using System.Text.Json;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.RepositoryGates;

/// <summary>What the generator does not write, somebody has to keep right by hand. It stays small and has a reason.</summary>
[GitWorkTreeOnly]
public sealed class HandWrittenBindingsGateTests
{
    /// <summary>The files of the packages that no generation renews, each with the reason why no rule of the generator writes it.</summary>
    private static readonly Dictionary<string, string> Reasons = new(StringComparer.Ordinal)
    {
        ["DisableRuntimeMarshalling.cs"] = "An attribute of the assembly.",
        ["NativeText.cs"] = "Every text of the generated forms goes through it.",
        ["NativeTypeNameAttribute.cs"] = "The attribute that the generated code carries.",
        ["PixelBuffer.cs"] = "No header says how many bytes a pitch and a format need.",
        ["PointerAligned64.cs"] = "The storage of the generated 64-bit fields.",
        ["PreformattedText.cs"] = "Every variadic form goes through it.",
        ["SDL.cs"] = "Macros with a text, a comma, a variable argument or the byte order.",
        ["SDL_image.cs"] = "Macros that name a class of Core.",
        ["SDL_mixer.cs"] = "Macros that name a class of Core.",
        ["SDL_ttf.cs"] = "Macros that name a class of Core.",
    };

    /// <summary>
    /// The version at which somebody read the source of a library for what no tool compares: the lengths of spans and pixels, what SDL keeps
    /// after a call, who frees, and which thread calls back.
    /// </summary>
    private static readonly Dictionary<string, string> ReadAt = new(StringComparer.Ordinal)
    {
        ["SDL2"] = "2.32.10",
        ["SDL2_image"] = "2.8.12",
        ["SDL2_mixer"] = "2.8.2",
        ["SDL2_ttf"] = "2.24.0",
        ["SDL2_gfx"] = "1.1.0",
    };

    [Test]
    public async Task EveryFile_Should_Say_Why_The_Generator_Does_Not_Write_It()
    {
        var files = RepositoryFiles.Tracked
            .Where(path => path.StartsWith("src/", StringComparison.Ordinal)
                && path.EndsWith(".cs", StringComparison.Ordinal)
                && !path.Contains("/Generated/", StringComparison.Ordinal))
            .Select(path => Path.GetFileName(path))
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
            .Select(library => (Name: library.GetProperty("name").GetString()!, Version: library.GetProperty("vcpkg_version").GetString()!))
            .Where(library => ReadAt.GetValueOrDefault(library.Name) != library.Version)
            .Select(library => $"{library.Name} {library.Version}");

        await Assert.That(unread)
            .IsEmpty()
            .Because("no tool compares what somebody read in the old source: read again what the page about generator maintenance " +
                "lists for an upstream release, then write the version here");
    }
}
