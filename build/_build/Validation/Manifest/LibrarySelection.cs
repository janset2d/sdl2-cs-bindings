using Build.Data.Manifest.Models;
using Cake.Core;

namespace Build.Validation.Manifest;

/// <summary>The libraries that <c>--library</c> names, or all of them when it names none.</summary>
internal static class LibrarySelection
{
    /// <summary>Keeps the order and a repeated name: NativeSmoke writes its full receipt only when every library ran once.</summary>
    public static IReadOnlyList<LibraryManifest> Resolve(ManifestConfig manifest, IReadOnlyList<string> requested)
    {
        if (requested.Count == 0)
        {
            return manifest.LibraryManifests;
        }

        return
        [
            .. requested.Select(name => manifest.LibraryManifests.SingleOrDefault(library => string.Equals(library.Name, name, StringComparison.OrdinalIgnoreCase))
                ?? throw new CakeException($"Library '{name}' was requested via --library but is missing in manifest.json.")),
        ];
    }
}
