using Build.Data.Manifest.Models;
using Build.Host.Runtime;
using Build.Results;
using Build.Targets.GenerateBindings.Oracle;

namespace Build.Validation.Harvesting;

/// <summary>Compares what a library shows with what the bindings import: nothing is missing, nothing is foreign, and no import calls another function.</summary>
internal static class LibraryExportPolicy
{
    public static ValidationReport Check(
        LibraryManifest library, RuntimeFamily system, string file, IReadOnlyList<string> exports, IReadOnlyList<FunctionEvidence> functions)
    {
        var imports = functions.Where(function => function.IsNativeImportDeclaration && function.NativeLibrary == library.Name).ToArray();

        if (exports.Count == 0 || imports.Length == 0)
        {
            return Report([$"{file}: read {exports.Count} exports and {imports.Length} imports of {library.Name}, so nothing was compared."]);
        }

        var shown = exports.ToHashSet(StringComparer.Ordinal);
        var imported = imports.Select(import => import.NativeEntryPoint).ToHashSet(StringComparer.Ordinal);
        var ours = imports.Where(import => IsFor(system, import.SourcePath)).ToArray();

        var missing = ours
            .Where(import => !shown.Contains(import.NativeEntryPoint))
            .Select(import => $"{file} has no '{import.NativeEntryPoint}', which {import.SourcePath} imports.");
        var foreign = shown
            .Where(name => !imported.Contains(name) && !library.BindingGeneration.OwnedPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)))
            .Select(name => $"{file} shows '{name}', which is no function of {library.Name}.");

        // An import may have an ending, such as Ptr. The longest beginning of its name that is a C function is the one to call.
        var misnamed = ours
            .Select(import => (Import: import, Expected: Enumerable.Range(0, import.ManagedName.Length)
                .Select(cut => import.ManagedName[..^cut])
                .FirstOrDefault(shown.Contains)))
            .Where(pair => shown.Contains(pair.Import.NativeEntryPoint) && pair.Expected != pair.Import.NativeEntryPoint)
            .Select(pair => $"'{pair.Import.ManagedName}' in {pair.Import.SourcePath} calls '{pair.Import.NativeEntryPoint}', not '{pair.Expected}'.");

        return Report(missing.Concat(foreign).Concat(misnamed).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    /// <summary>A function that only some systems have stands in a folder with the name of the system.</summary>
    private static bool IsFor(RuntimeFamily system, string path)
    {
        var folder = system switch
        {
            RuntimeFamily.Windows => "WindowsDesktop",
            RuntimeFamily.Linux => "Linux",
            RuntimeFamily.OSX => "MacOS",
            _ => throw new ArgumentOutOfRangeException(nameof(system), system, message: null),
        };

        return !path.Contains("/Platforms/", StringComparison.Ordinal) || path.Contains($"/Platforms/{folder}/", StringComparison.Ordinal);
    }

    private static ValidationReport Report(IEnumerable<string> messages) =>
        new([.. messages.Select(message => new ValidationCheck("Library exports", ValidationSeverity.Error, message, "G68"))]);
}
