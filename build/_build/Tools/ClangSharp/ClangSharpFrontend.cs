using Build.Host.Cake;
using Cake.Core;
using Cake.Core.IO;
using ClangSharp.Interop;
using static ClangSharp.Interop.CXTranslationUnit_Flags;
using Path = System.IO.Path;

namespace Build.Tools.ClangSharp;

internal sealed record ClangSharpFrontend(
    string[] Arguments, CXTranslationUnit_Flags Flags, string Resources, IReadOnlyDictionary<string, string> Remaps,
    IReadOnlySet<string> Excluded, ILookup<string, string> Options)
{
    public const string Profile = "C++ for x86_64-pc-windows-msvc without host headers; attributed and implicit attributes; detailed macro preprocessing";

    public bool Admits(bool fromMainFile, string file, string native, string managed) =>
        (Options.Contains("--traverse") ? Options["--traverse"].Contains(Path.GetFullPath(file), StringComparer.OrdinalIgnoreCase) : fromMainFile)
        && !Excluded.Contains(native) && !Excluded.Contains(managed)
        && (!Options.Contains("--include") || Options["--include"].Contains(native, StringComparer.Ordinal));

    public static async Task<ClangSharpFrontend> CreateAsync(ICakeContext context, ClangSharpSettings invocation)
    {
        var root = invocation.WorkingDirectory;
        var options = new List<(string Key, string Value)>();

        var unknownMode = invocation.Config.FirstOrDefault(mode => mode is not ("codegen=compatible" or "codegen=default" or "codegen=latest" or "types=windows"));

        if (unknownMode is not null)
        {
            throw new InvalidDataException($"Unsupported ClangSharp configuration mode: {unknownMode}.");
        }

        var unknownFeature = invocation.Generate.FirstOrDefault(feature => feature != "macro-bindings");

        if (unknownFeature is not null)
        {
            throw new InvalidDataException($"Unsupported ClangSharp generation feature: {unknownFeature}.");
        }

        foreach (var response in invocation.ResponseFiles)
        {
            options.AddRange(await ReadOptionsAsync(context, response, root));
        }

        var values = options.ToLookup(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        var language = values["--language"].SingleOrDefault() ?? "c++";
        var standard = values["--std"].SingleOrDefault();
        var explicitResource = values["--resource-directory"].SingleOrDefault();
        var resource = string.IsNullOrWhiteSpace(explicitResource) ? null : explicitResource;
        var additional = values["--additional"].ToArray();
        string[] arguments = [$"--language={language}", .. standard is null ? [] : new[] { $"--std={standard}" }, "-Wno-pragma-once-outside-header",
            .. values["--include-directory"].Concat(invocation.IncludeDirectories.Select(path => path.FullPath)).Select(value => $"--include-directory={value}"),
            .. values["--define-macro"].Concat(invocation.Defines).Select(value => $"--define-macro={value}"), .. additional,
            .. invocation.Undefines.Select(value => $"--undefine-macro={value}"), .. resource is null ? [] : new[] { "-resource-dir", resource }];
        // Clang exposes this mask as a C enum, with independent bits for the parser options.
        var flags = (uint)CXTranslationUnit_IncludeAttributedTypes | (uint)CXTranslationUnit_VisitImplicitAttributes;

        if (invocation.Generate.Contains("macro-bindings", StringComparer.Ordinal))
        {
            flags |= (uint)CXTranslationUnit_DetailedPreprocessingRecord;
        }

        if (values["--exclude"].Concat(values["--include"]).Any(name => name.Contains('*', StringComparison.Ordinal) || name.Contains('?', StringComparison.Ordinal))
            || !string.Equals(Path.GetFullPath("."), Path.GetFullPath(root.FullPath), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"Unsupported declaration selection or working directory for {invocation.File}.");
        }

        var remaps = values["--remap"].Select(value => value.Split('=', 2)).ToDictionary(pair => pair[0].Trim(), pair => pair[1].Trim(), StringComparer.Ordinal);
        var excluded = invocation.Exclusions.Concat(values["--exclude"]).ToHashSet(StringComparer.Ordinal);
        return new ClangSharpFrontend(arguments, (CXTranslationUnit_Flags)flags,
            resource ?? AdditionalResource(additional) ?? "none", remaps, excluded, values);
    }

    /// <summary>The options of one response file that decide what is read. An option that this reader does not know is an error.</summary>
    public static async Task<IReadOnlyList<(string Key, string Value)>> ReadOptionsAsync(ICakeContext context, FilePath response, DirectoryPath root)
    {
        var options = new List<(string Key, string Value)>();
        var current = "";

        foreach (var row in (await context.ReadAllTextAsync(response)).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (row.StartsWith('#', StringComparison.Ordinal))
            {
                continue;
            }

            var token = row.StartsWith('-', StringComparison.Ordinal) ? row.Split('=', 2) : [current, row];
            current = token[0];

            var affectsFrontend = current is "--language" or "--std" or "--include-directory" or "--define-macro" or "--additional"
                or "--resource-directory" or "--include" or "--exclude" or "--remap" or "--traverse";
            // This reader never looks for a resource directory on its own.
            var emissionOnly = current is "--with-type" or "--with-constant-folded-value" or "--no-resource-directory-detection" or "--prefix-strip";

            if ((!affectsFrontend && !emissionOnly) || row.StartsWith('@', StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Unsupported response-file token in {response}: {row}");
            }

            if (affectsFrontend && token.Length == 2)
            {
                var value = current == "--traverse" ? Path.GetFullPath(token[1], root.FullPath) : token[1];
                options.Add((current, value));
            }
        }

        return options;
    }

    private static string? AdditionalResource(string[] additional)
    {
        for (var i = additional.Length - 1; i >= 0; i--)
        {
            var parts = additional[i].Split('=', 2);

            if (parts[0] is "-resource-dir" or "--resource-dir")
            {
                return parts.Length == 2 ? parts[1] : additional.ElementAtOrDefault(i + 1);
            }
        }

        return null;
    }
}
