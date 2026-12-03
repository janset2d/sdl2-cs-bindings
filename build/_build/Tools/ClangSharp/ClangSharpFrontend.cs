using Build.Host.Cake;
using Cake.Core;
using ClangSharp.Interop;
using static ClangSharp.Interop.CXTranslationUnit_Flags;

namespace Build.Tools.ClangSharp;

internal sealed record ClangSharpFrontend(
    string[] Arguments, CXTranslationUnit_Flags Flags, string Resources, IReadOnlyDictionary<string, string> Remaps,
    HashSet<string> Excluded, ILookup<string, string> Options)
{
    public const string Profile = "win-x64 C++ with Windows SDK fallback; attributed and implicit attributes; detailed macro preprocessing";

    public bool Admits(bool fromMainFile, string file, string native, string managed) =>
        (Options.Contains("--traverse") ? Options["--traverse"].Contains(Path.GetFullPath(file), StringComparer.OrdinalIgnoreCase) : fromMainFile)
        && !Excluded.Contains(native) && !Excluded.Contains(managed)
        && (!Options.Contains("--include") || Options["--include"].Contains(native, StringComparer.Ordinal));

    public static async Task<ClangSharpFrontend> CreateAsync(ICakeContext context, ClangSharpSettings invocation)
    {
        var root = invocation.WorkingDirectory;
        var options = new List<(string Key, string Value)>();

        foreach (var response in invocation.ResponseFiles)
        {
            var current = "";

            foreach (var row in (await context.ReadAllTextAsync(response)).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (row.StartsWith('#', StringComparison.Ordinal))
                {
                    continue;
                }

                var token = row.StartsWith('-', StringComparison.Ordinal) ? row.Split('=', 2) : [current, row];
                current = token[0];

                if (current is not ("--language" or "--std" or "--include-directory" or "--define-macro" or "--additional" or "--resource-directory"
                    or "--include" or "--exclude" or "--remap" or "--with-type" or "--traverse") || row.StartsWith('@', StringComparison.Ordinal))
                {
                    throw new InvalidDataException($"Unsupported response-file token in {response}: {row}");
                }

                if (token.Length == 2)
                {
                    options.Add((current, token[1]));
                }
            }
        }

        var values = options.ToLookup(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        var language = values["--language"].SingleOrDefault() ?? "c++";
        var standard = values["--std"].SingleOrDefault();
        var resource = values["--resource-directory"].SingleOrDefault();
        string[] arguments = [$"--language={language}", .. standard is null ? [] : new[] { $"--std={standard}" }, "-Wno-pragma-once-outside-header",
            .. values["--include-directory"].Concat(invocation.IncludeDirectories.Select(path => path.FullPath)).Select(value => $"--include-directory={value}"),
            .. values["--define-macro"].Concat(invocation.Defines).Select(value => $"--define-macro={value}"), .. values["--additional"],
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
        return new ClangSharpFrontend(arguments, (CXTranslationUnit_Flags)flags, resource ?? "Windows SDK fallback", remaps, excluded, values);
    }
}
