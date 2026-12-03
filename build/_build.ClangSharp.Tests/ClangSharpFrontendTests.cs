using System.Security.Cryptography;
using Build.Data.BindingGeneration;
using Build.Data.Manifest;
using Build.Host;
using Build.Host.Paths;
using Build.Host.Processes;
using Build.Host.Runtime;
using Build.Targets.GenerateBindings;
using Build.Targets.GenerateBindings.Oracle;
using Build.Tools.ClangSharp;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.ClangSharp.Tests;

internal sealed class ClangSharpFrontendTests
{
    private static readonly string[] FixtureNames = ["array", "by_value", "callback", "convention", "opaque", "pointee", "qualifiers"];

    [Before(Class)]
    public static void SetRepositoryWorkingDirectory()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(System.IO.Path.Combine(directory.FullName, "build/manifest.json")))
            {
                Directory.SetCurrentDirectory(directory.FullName);
                return;
            }
        }

        throw new InvalidOperationException("Could not locate the binding generation repository.");
    }

    [Test]
    [Arguments("Compat")]
    [Arguments("Modern")]
    public async Task Read_Should_Match_The_Pinned_ClangSharp_Frontend(string backend, CancellationToken ct)
    {
        var (plan, processes, reader) = Setup(ct);
        var scratch = Directory.CreateTempSubdirectory("janset-clangsharp-");

        try
        {
            var target = new DirectoryPath(scratch.FullName);

            foreach (var family in plan.Families)
            {
                foreach (var header in GenerationPlan.Headers(family))
                {
                    var views = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal) ? plan.Settings.PlatformViews.Prepend(null) : [null];

                    foreach (var view in views)
                    {
                        await MatchAsync(processes, reader, plan.Invocation(family, backend, header, target, view), ct).ConfigureAwait(false);
                    }
                }
            }

            var fixture = FixtureInput(plan, target, backend);
            await MatchAsync(processes, reader, fixture, ct, FixtureNames).ConfigureAwait(false);
        }
        finally
        {
            scratch.Delete(recursive: true);
        }
    }

    [Test]
    [Arguments("array", "", "", "")]
    [Arguments("qualifiers", "", "", "")]
    [Arguments("opaque", "", "", "")]
    [Arguments("pointee", "parameter 1 pointee qualifiers", "False/False/False", "True/False/False")]
    [Arguments("by_value", "parameter 1 field 1 type", "Int", "Float")]
    [Arguments("callback", "parameter 1 callback convention", "C", "X86StdCall")]
    [Arguments("convention", "convention", "C", "X86StdCall")]
    public async Task Read_Should_Normalize_And_Compare_Native_Signatures(string name, string component, string before, string after, CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var root = new DirectoryPath(Directory.GetCurrentDirectory());
        var input = FixtureInput(plan, root, "Compat");
        var receipt = new List<string>();
        var first = await reader.ReadAsync(input, receipt, ct).ConfigureAwait(false);
        var second = await reader.ReadAsync(input with { Defines = [.. input.Defines, "ALTERNATE=1"] }, [], ct).ConfigureAwait(false);
        var beforeSignature = first.Single(row => row.NativeName == name).Signature;
        var afterSignature = second.Single(row => row.NativeName == name).Signature;
        var difference = beforeSignature
            .Zip(afterSignature)
            .FirstOrDefault(pair => pair.First != pair.Second);

        if (component.Length == 0)
        {
            await Assert.That(beforeSignature).IsEquivalentTo(afterSignature, CollectionOrdering.Matching);
        }
        else
        {
            await Assert.That(difference).IsEqualTo(((component, before), (component, after)));
        }

        await Assert.That(first.Select(row => row.NativeName).Order(StringComparer.Ordinal)).IsEquivalentTo(FixtureNames, CollectionOrdering.Matching);
        var frontend = receipt.Single(line => line.StartsWith("Native frontend:", StringComparison.Ordinal));
        await Assert.That(frontend).StartsWith($"Native frontend: {input.File}; cwd: {root}; target: i686-pc-windows-msvc");
        var vector = $"--language=c++ | --std=c++20 | -Wno-pragma-once-outside-header | --include-directory={input.File.GetDirectory().FullPath} | " +
            "--define-macro=FROM_RESPONSE=1 | --define-macro=FROM_INVOCATION=1 | --define-macro=REMOVED=1 | " +
            "--target=i686-pc-windows-msvc | --undefine-macro=REMOVED | -resource-dir | .";
        await Assert.That(frontend).EndsWith($"flags: 12289; resources: .; argv: {vector}");

        if (name == "convention")
        {
            var rootPath = TestContext.Parameters["binding-tool-root"][0];
            var libraries = new List<string>();

            foreach (var library in new[] { "libclang.dll", "libClangSharp.dll" })
            {
                var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(rootPath, library));
                var file = File.OpenRead(path);
                await using var disposal = file.ConfigureAwait(false);
                var hash = await SHA256.HashDataAsync(file, ct).ConfigureAwait(false);
                libraries.Add($"Native library: {path}; win-x64; SHA-256 {Convert.ToHexString(hash)}");
            }

            await Assert.That(receipt.Where(line => line.StartsWith("Native library:", StringComparison.Ordinal)))
                .IsEquivalentTo(libraries, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Read_Should_Refuse_Invalid_Syntax(CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var root = new DirectoryPath(Directory.GetCurrentDirectory());
        var input = plan.Invocation(plan.Families[0], "Compat", "SDL_main.h", root) with
        {
            File = root.CombineWithFilePath("build/_build.ClangSharp.Tests/Fixtures/bad.h"),
        };
        var failure = await Assert.ThrowsAsync<InvalidDataException>(() => reader.ReadAsync(input, [], ct));
        await Assert.That(failure?.Message).Contains("Clang parse failed:").And.Contains("bad.h:1:").And.Contains("expected expression");
    }

    private static ClangSharpSettings FixtureInput(GenerationPlan plan, DirectoryPath output, string backend)
    {
        var fixture = new DirectoryPath(Directory.GetCurrentDirectory()).Combine("build/_build.ClangSharp.Tests/Fixtures");
        return plan.Invocation(plan.Families[0], backend, "SDL_main.h", output) with
        {
            File = fixture.CombineWithFilePath("frontend.h"),
            ResponseFiles = [fixture.CombineWithFilePath("frontend.rsp")],
            IncludeDirectories = [fixture],
            Defines = ["FROM_INVOCATION=1", "REMOVED=1"],
            Undefines = ["REMOVED"],
        };
    }

    private static async Task MatchAsync(HostProcessRunner processes, IClangSharpNativeReader reader, ClangSharpSettings input, CancellationToken ct,
        string[]? fixtureNames = null)
    {
        var declarations = await reader.ReadAsync(input, [], ct).ConfigureAwait(false);
        var request = new HostProcessRequest("dotnet", [], input.WorkingDirectory.FullPath, RawArguments: ClangSharpTool.RenderArguments(input).Render());
        var result = await processes.RunAsync(request, ct).ConfigureAwait(false);
        var exists = File.Exists(input.Output.FullPath);
        var source = exists ? await File.ReadAllTextAsync(input.Output.FullPath, ct).ConfigureAwait(false) : "";
        var output = ClangSharpOutputClassifier.Classify(result.ExitCode, exists, source.Length, input.File.FullPath, result.StandardOutput + "\n" + result.StandardError);
        await Assert.That(output.Failed).IsFalse().Because(result.StandardOutput + result.StandardError);
        var evidence = CSharpEvidenceLoader.Load(input.Output.FullPath, source, input.Config[0] == "codegen=latest").Evidence;
        var actual = evidence.Functions
            .Where(item => item.IsNativeImportDeclaration)
            .Select(item => (item.NativeEntryPoint, item.ManagedName))
            .Order();
        var expected = declarations
            .Select(item => (item.NativeName, item.ManagedName))
            .Order();
        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching).Because(input.File.FullPath);

        if (fixtureNames is not null)
        {
            await Assert.That(actual.Select(item => item.NativeEntryPoint)).IsEquivalentTo(fixtureNames, CollectionOrdering.Matching);
        }
    }

    private static (GenerationPlan Plan, HostProcessRunner Processes, IClangSharpNativeReader Reader) Setup(CancellationToken ct)
    {
        var root = new DirectoryPath(Directory.GetCurrentDirectory());

        if (!TestContext.Parameters.TryGetValue("binding-tool-root", out var roots) || roots.Count != 1 || !System.IO.Path.IsPathFullyQualified(roots[0]))
        {
            throw new InvalidOperationException("Pass exactly one --test-parameter binding-tool-root=<absolute path>.");
        }

        var cake = Substitute.For<ICakeContext>();
        cake.FileSystem.Returns(new FileSystem());
        var arguments = new ParsedArguments(null, "Release", null, null, [], "win-x64", [], null, [], [], null, null, PlatformHeaderShims: true);
        var paths = new PathService(root, arguments, Substitute.For<ICakeLog>());
        var runtime = Substitute.For<IRuntimeProfile>();
        runtime.Triplet.Returns("x64-windows-hybrid");
        var context = new BuildContext(cake, paths, runtime, arguments, ct);
        var config = new BindingGenerationConfigRepository(new ManifestRepository(cake, paths.GetManifestFile()));
        var plan = new GenerationPlan(context, config.LoadGlobalSettings(), [.. config.EnumerateEnabledFamilies().Select(family => config.Load(family).Value)]);
        var processes = new HostProcessRunner();
        return (plan, processes, new ClangSharpNativeReader(cake, processes, roots[0]));
    }
}
