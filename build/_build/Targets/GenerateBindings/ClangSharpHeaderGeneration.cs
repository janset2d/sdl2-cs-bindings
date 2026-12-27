using System.Globalization;
using Build.Host;
using Build.Host.Cake;
using Build.Targets.GenerateBindings.Oracle;
using Build.Tools.ClangSharp;
using Cake.Common.IO;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings;

internal sealed class ClangSharpHeaderGeneration(BuildContext context, ICollection<string> diagnostics, IClangSharpNativeReader reader)
{
    private readonly Dictionary<string, IReadOnlyList<NativeDeclaration>> _reads = [with(StringComparer.Ordinal)];
    private readonly List<ReadDeclaration> _declarations = [];
    public bool HasFailure { get; private set; }
    public bool HasEmptyOutput { get; private set; }
    public bool HasNativeFailure { get; private set; }

    public async Task GenerateNeutralAsync(GenerationPlan plan, DirectoryPath staging)
    {
        foreach (var codegen in GenerationPlan.Codegens)
        {
            foreach (var family in plan.Families)
            {
                foreach (var header in GenerationPlan.Headers(family))
                {
                    var invocation = plan.Invocation(family, codegen, header, GenerationPlan.StagedRoot(staging, family));
                    await GenerateAsync(new Pass(family.FamilyId, codegen, "neutral"), invocation, []);
                }
            }
        }
    }

    public async Task GeneratePlatformViewsAsync(GenerationPlan plan, DirectoryPath staging)
    {
        foreach (var codegen in GenerationPlan.Codegens)
        {
            foreach (var family in plan.Families)
            {
                foreach (var header in family.PlatformSensitiveHeaders.Where(header => GenerationPlan.Headers(family).Contains(header, StringComparer.Ordinal)))
                {
                    var root = GenerationPlan.StagedRoot(staging, family);
                    var neutral = plan.Invocation(family, codegen, header, root).Output;
                    var exclusions = context.FileExists(neutral) ? NeutralSymbolExclusions.Extract(await context.ReadAllTextAsync(neutral)) : [];

                    foreach (var view in plan.Settings.PlatformViews)
                    {
                        var invocation = plan.Invocation(family, codegen, header, root, view);
                        await GenerateAsync(new Pass(family.FamilyId, codegen, view.Name), invocation, exclusions);
                    }
                }
            }
        }
    }

    public async Task CheckSignaturesAsync(GenerationPlan plan, DirectoryPath staging)
    {
        if (!plan.Families.Any(family => GenerationPlan.Headers(family).Length > 0))
        {
            return;
        }

        try
        {
            await reader.VerifyAsync(context.Paths.RepoRoot.FullPath, diagnostics, context.CancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            HasNativeFailure = true;
            diagnostics.Add($"Native declaration tool verification failed: {error.Message}");
            return;
        }

        foreach (var backend in GenerationPlan.Codegens)
        {
            foreach (var family in plan.Families)
            {
                var root = GenerationPlan.StagedRoot(staging, family);
                var headers = GenerationPlan.Headers(family);

                foreach (var header in headers)
                {
                    await ReadAsync(new Pass(family.FamilyId, backend, "neutral"), plan.Invocation(family, backend, header, root));
                }

                foreach (var view in plan.Settings.PlatformViews)
                {
                    foreach (var header in headers.Where(header => family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal)))
                    {
                        await ReadAsync(new Pass(family.FamilyId, backend, view.Name), plan.Invocation(family, backend, header, root, view));
                    }
                }
            }
        }

        CompareSignatures();
    }

    private void CompareSignatures()
    {
        var nativeNames = _declarations.GroupBy(item => (item.Pass.Family, Name: item.Declaration.NativeName, item.Pass.Backend));
        var managedNames = _declarations
            .GroupBy(item => (item.Pass.Family, Name: item.Declaration.ManagedName, item.Pass.Backend))
            .Where(group => group.Select(item => item.Declaration.NativeName).Distinct(StringComparer.Ordinal).Skip(1).Any());
        var groups = nativeNames
            .Concat(managedNames)
            .OrderBy(group => group.Key.Family, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Name, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Backend, StringComparer.Ordinal);

        foreach (var group in groups)
        {
            var first = group.First();

            foreach (var next in group.Skip(1))
            {
                var difference = first.Declaration.Signature.Zip(next.Declaration.Signature).FirstOrDefault(pair => pair.First != pair.Second);

                if (difference == default && first.Declaration.Signature.Count == next.Declaration.Signature.Count)
                {
                    continue;
                }

                HasNativeFailure = true;
                var before = $"{first.Declaration.File}:{first.Declaration.Line} ({first.Pass.View})";
                var after = $"{next.Declaration.File}:{next.Declaration.Line} ({next.Pass.View})";
                var right = difference.First.Component == difference.Second.Component
                    ? difference.Second.Value : $"{difference.Second.Component}: {difference.Second.Value}";
                var detail = difference == default ? "signature component count differs" :
                    $"{difference.First.Component}: {difference.First.Value} vs {right}";
                diagnostics.Add($"Incompatible native signature: {group.Key.Family} {group.Key.Name} {group.Key.Backend}: {before} vs {after}; {detail}");
                break;
            }
        }
    }

    private async Task ReadAsync(Pass pass, ClangSharpSettings invocation)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        var key = InputKey(invocation);

        try
        {
            if (!_reads.TryGetValue(key, out var evidence))
            {
                evidence = await reader.ReadAsync(invocation, diagnostics, context.CancellationToken);
                _reads.Add(key, evidence);
            }

            _declarations.AddRange(evidence.Select(declaration => new ReadDeclaration(pass, declaration)));
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            HasNativeFailure = true;
            diagnostics.Add($"Native declaration read failed: {pass} {invocation.File.GetFilename()}: {error.Message}");
        }

    }

    private static string InputKey(ClangSharpSettings invocation) => string.Join('\0', invocation.WorkingDirectory.FullPath, invocation.File.FullPath,
        string.Join('\0', invocation.ResponseFiles.Select(path => path.FullPath)), string.Join('\0', invocation.IncludeDirectories.Select(path => path.FullPath)),
        string.Join('\0', invocation.Config),
        string.Join('\0', invocation.Generate), string.Join('\0', invocation.Defines), string.Join('\0', invocation.Undefines), string.Join('\0', invocation.Exclusions));

    private async Task GenerateAsync(Pass pass, ClangSharpSettings invocation, IReadOnlyList<string> neutralExclusions)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        var declared = _reads[InputKey(invocation)];
        invocation = invocation with { Exclusions = [.. invocation.Exclusions.Concat(neutralExclusions).Distinct(StringComparer.Ordinal)] };
        context.EnsureDirectoryExists(invocation.Output.GetDirectory());
        ClangSharpResult result;

        try
        {
            result = ClangSharpTool.Run(new ClangSharpInvocationCapture(context, diagnostics), invocation);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            HasFailure = true;
            diagnostics.Add($"ClangSharp process failure: {invocation.File.GetFilename()}: {error.Message}");
            return;
        }

        diagnostics.Add(string.Create(CultureInfo.InvariantCulture, $"Exit code: {result.ExitCode}; output: {invocation.Output.FullPath}"));
        var diagnosticOutput = string.Join('\n', result.StandardOutput.Concat(result.StandardError));
        diagnostics.Add(diagnosticOutput);
        var file = context.FileSystem.GetFile(invocation.Output);
        var output = ClangSharpOutputClassifier.Classify(result.ExitCode, file.Exists, file.Exists ? file.Length : 0, invocation.File.FullPath, diagnosticOutput);
        HasFailure |= output.Failed;
        HasEmptyOutput |= output.Empty && (pass.View == "neutral" || declared.Any(declaration =>
            !neutralExclusions.Contains(declaration.NativeName, StringComparer.Ordinal) && !neutralExclusions.Contains(declaration.ManagedName, StringComparer.Ordinal)));
        diagnostics.Add($"Accepted: {output.Accepted}; no-op: {output.NoOp}; empty: {output.Empty}; failure: {output.Failed}");
        diagnostics.Add("Skipped function-like macros: " + string.Join(", ", output.Macros));
        AddDiagnostics(output.Diagnostics);

        if (!output.Failed)
        {
            var expected = declared
                .Where(declaration => !neutralExclusions.Contains(declaration.NativeName, StringComparer.Ordinal)
                && !neutralExclusions.Contains(declaration.ManagedName, StringComparer.Ordinal));
            var functions = file.Exists
                ? CSharpEvidenceLoader.Load(file.Path.FullPath, await context.ReadAllTextAsync(file.Path), pass.Backend == "Modern").Evidence.Functions
                : [];
            var actual = functions
                .Where(function => function.IsNativeImportDeclaration)
                .Select(function => (NativeName: function.NativeEntryPoint, ManagedName: function.ManagedName))
                .ToArray();
            var names = expected.Select(declaration => (declaration.NativeName, declaration.ManagedName)).ToHashSet();
            var mismatches = actual.Except(names).Concat(names.Except(actual)).ToArray();
            var location = $"{pass} {invocation.File.GetFilename()}";
            diagnostics.Add(string.Create(CultureInfo.InvariantCulture, $"Native declarations: {location}; read {declared.Count}; emitted {actual.Length}"));
            HasNativeFailure |= mismatches.Length > 0;
            AddDiagnostics(mismatches.Select(name => $"Unreconciled native declaration: {location}: {name.NativeName} / {name.ManagedName}"));
        }
    }

    private void AddDiagnostics(IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            diagnostics.Add(line);
        }
    }

    /// <summary>One run over the headers: a family, a backend, and the neutral view or one platform's.</summary>
    private sealed record Pass(string Family, string Backend, string View)
    {
        public override string ToString() => $"{Family} {Backend} {View}";
    }

    private sealed record ReadDeclaration(Pass Pass, NativeDeclaration Declaration);
}
