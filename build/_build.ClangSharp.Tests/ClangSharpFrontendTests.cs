using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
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
using ClangSharp.Interop;
using Microsoft.CodeAnalysis;
using NSubstitute;
using NuGet.Configuration;
using TUnit.Assertions.Enums;
using static ClangSharp.Interop.CXCursorKind;
using static ClangSharp.Interop.CXTypeKind;

namespace Build.ClangSharp.Tests;

internal sealed class ClangSharpFrontendTests
{
    private const string FixturePath = "build/_build.ClangSharp.Tests/Fixtures";
    private const string FixtureResources = FixturePath + "/resources";
    private static readonly string RepositoryRoot = typeof(ClangSharpFrontendTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "RepositoryRoot").Value ?? throw new InvalidOperationException("Missing repository root metadata.");
    private static readonly string[] FixtureNames =
        ["array", "by_value", "callback", "convention", "first_include", "opaque", "pointee", "qualifiers", "resource_only", "swapped"];

    private static readonly string ExecutableName = "ClangSharpPInvokeGenerator" + (OperatingSystem.IsWindows() ? ".exe" : "");
    /// <summary>The restored package of the version this suite compiles against. The reader refuses any other place.</summary>
    private static readonly string ToolRoot = System.IO.Path.Combine(SettingsUtility.GetGlobalPackagesFolder(Settings.LoadDefaultSettings(RepositoryRoot)),
        $"clangsharppinvokegenerator.{RuntimeInformation.RuntimeIdentifier}", typeof(CXCursor).Assembly.GetName().Version!.ToString(3),
        "tools", "any", RuntimeInformation.RuntimeIdentifier);
    private static readonly DirectoryPath StagedHeaders = new(Directory.CreateTempSubdirectory("janset-headers-").FullName);

    [Before(Class)]
    public static void SetRepositoryWorkingDirectory() => Directory.SetCurrentDirectory(RepositoryRoot);

    [After(Class)]
    public static void DeleteStagedHeaders() => Directory.Delete(StagedHeaders.FullPath, recursive: true);

    [Test]
    public async Task Read_Should_Match_The_Pinned_ClangSharp_Frontend(CancellationToken ct)
    {
        var (plan, processes, reader) = Setup(ct);
        var scratch = Directory.CreateTempSubdirectory("janset-clangsharp-");

        try
        {
            var target = new DirectoryPath(scratch.FullName);
            await reader.VerifyAsync(RepositoryRoot, [], ct).ConfigureAwait(false);
            var comparisons = GenerationPlan.Codegens.Select(backend => MatchCorpusAsync(plan, processes, reader, target, backend, ct));
            var visited = await Task.WhenAll(comparisons).ConfigureAwait(false);
            string[] backends = ["Compat", "Modern"];
            string[] headers = ["SDL_main.h", "SDL_system.h"];
            string[] viewNames = ["neutral", "WindowsDesktop", "WinRT", "GDK", "Linux", "MacOS", "IOS", "Android"];
            var expected = from backend in backends
                           from header in headers
                           from view in viewNames
                           select (backend, header, view);
            await Assert.That(visited.SelectMany(cases => cases)).IsEquivalentTo(expected, CollectionOrdering.Matching);
        }
        finally
        {
            scratch.Delete(recursive: true);
        }
    }

    private static async Task<List<(string Backend, string Header, string View)>> MatchCorpusAsync(GenerationPlan plan, HostProcessRunner processes,
        ClangSharpNativeReader reader, DirectoryPath target, string backend, CancellationToken ct)
    {
        var visited = new List<(string Backend, string Header, string View)>();

        foreach (var family in plan.Families)
        {
            foreach (var header in GenerationPlan.Headers(family))
            {
                var sensitive = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal);
                var views = sensitive ? plan.Settings.PlatformViews.Prepend(null) : [null];

                foreach (var view in views)
                {
                    await MatchAsync(processes, reader, plan.Invocation(family, backend, header, target, view), ct).ConfigureAwait(false);

                    if (header is "SDL_main.h" or "SDL_system.h")
                    {
                        visited.Add((backend, header, view?.Name ?? "neutral"));
                    }
                }
            }
        }

        return visited;
    }

    [Test]
    [Arguments("Compat")]
    [Arguments("Modern")]
    public async Task Read_Should_Match_The_Fixture_Frontend(string backend, CancellationToken ct)
    {
        var (plan, processes, reader) = Setup(ct);
        var scratch = Directory.CreateTempSubdirectory("janset-clangsharp-");

        try
        {
            var fixture = FixtureInput(plan, new DirectoryPath(scratch.FullName), backend);
            await MatchAsync(processes, reader, fixture, ct, fixture: true).ConfigureAwait(false);
        }
        finally
        {
            scratch.Delete(recursive: true);
        }
    }

    [Test]
    public async Task ReadComments_Should_Name_Every_Declaration_That_Has_One(CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var input = FixtureInput(plan, new DirectoryPath(RepositoryRoot), "Modern") with
        {
            File = new DirectoryPath(RepositoryRoot).CombineWithFilePath(FixturePath + "/comments.h"),
            Defines = ["VIEW=1"],
        };

        var comments = await reader.ReadCommentsAsync(input, [], ct).ConfigureAwait(false);

        // Clang gives a comment to the type and to its typedef. Both have the same name here.
        var rows = comments.Select(comment => $"{comment.File}:{comment.Line} {comment.Name}({string.Join(',', comment.Parameters)}) {comment.Text}");
        await Assert.That(rows).IsEquivalentTo(
            [
                "comments.h:5 Tagged() /** A tagged union. */",
                "comments.h:6 Tagged.first() /**< behind a field */",
                "comments.h:9 Tagged.inner.nested() /** above a field of a type without a name */",
                "comments.h:12 Tagged() /** A tagged union. */",
                "comments.h:14 Untagged() /** Only a typedef names it. */",
                "comments.h:15 Untagged.MEMBER() /**< behind a value */",
                "comments.h:16 Untagged() /** Only a typedef names it. */",
                "comments.h:18 Handle() /** An opaque type. */",
                "comments.h:20 Opaque_() /** Above the tag. */",
                "comments.h:21 Opaque() /** Above the tag. */",
                "comments.h:23 Callback() /** A callback. */",
                "comments.h:25 comment_function(count,param) /** A function. */",
                "comments.h:29 comment_view() /** Of one platform. */",
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("array", "", "", "")]
    [Arguments("qualifiers", "", "", "")]
    [Arguments("opaque", "", "", "")]
    [Arguments("pointee", "parameter 1 pointee qualifiers", "False/False/False", "True/False/False")]
    [Arguments("by_value", "parameter 1 field 1 type", "Int", "Float")]
    [Arguments("swapped", "parameter 1 field 1 name", "first", "second")]
    [Arguments("callback", "parameter 1 callback convention", "C", "X86StdCall")]
    [Arguments("convention", "convention", "C", "X86StdCall")]
    public async Task Read_Should_Normalize_And_Compare_Native_Signatures(string name, string component, string before, string after, CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var root = new DirectoryPath(RepositoryRoot);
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
            await Assert.That(difference).IsEqualTo((new NativeSignaturePart(component, before), new NativeSignaturePart(component, after)));
        }

        await Assert.That(first.Select(row => row.NativeName).Order(StringComparer.Ordinal)).IsEquivalentTo(FixtureNames, CollectionOrdering.Matching);
        await CheckFixtureReceiptAsync(input, receipt).ConfigureAwait(false);

        if (name == "convention")
        {
            var libraries = new List<string>();

            var unixExtension = OperatingSystem.IsMacOS() ? ".dylib" : ".so";
            var extension = OperatingSystem.IsWindows() ? ".dll" : unixExtension;

            foreach (var library in new[] { "libclang" + extension, "libClangSharp" + extension })
            {
                var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(ToolRoot, library));
                var file = File.OpenRead(path);
                await using var disposal = file.ConfigureAwait(false);
                var hash = await SHA256.HashDataAsync(file, ct).ConfigureAwait(false);
                libraries.Add($"Native library: {path}; {RuntimeInformation.RuntimeIdentifier}; SHA-256 {Convert.ToHexString(hash)}");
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

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Verify_Should_Refuse_A_Stale_Launcher_Or_Wrong_Generator(bool wrongVersion, CancellationToken ct)
    {
        var executable = System.IO.Path.GetFullPath(System.IO.Path.Combine(ToolRoot, ExecutableName));
        var cwd = Directory.GetCurrentDirectory();
        var otherExecutable = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "stale tools", ExecutableName);
        var processes = Substitute.For<IHostProcessRunner>();
        var started = new List<string>();
        var reportedVersion = wrongVersion ? "22.1.8" : "23.1.5";
        processes.RunAsync(Arg.Any<HostProcessRequest>(), ct).Returns(call =>
        {
            var request = call.Arg<HostProcessRequest>();
            started.Add($"{request.FileName} | {string.Join(' ', request.Arguments)}");
            return request.FileName == executable
                ? new HostProcessResult(0, $"ClangSharp P/Invoke Binding Generator version {reportedVersion}", "")
                : new HostProcessResult(0, "", $"Running   \"{otherExecutable}\"   --version");
        });
        var cake = Substitute.For<ICakeContext>();
        cake.FileSystem.Returns(new FileSystem());
        var tool = new ClangSharpNativeTool(cake, processes, ToolRoot);
        var refusal = await Assert.ThrowsAsync<InvalidDataException>(() => tool.VerifyAsync(cwd, [], ct));
        string[] expected = wrongVersion
            ? [$"{executable} | --version"]
            : [$"{executable} | --version", "dotnet | tool run ClangSharpPInvokeGenerator --version"];
        await Assert.That(started).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(refusal?.Message).IsEqualTo(wrongVersion
            ? "Generator version mismatch: expected 23.1.5, got 22.1.8."
            : $"ClangSharp launcher resolution mismatch: expected {executable}, got {otherExecutable}.");
    }

    [Test]
    [Arguments("DIRECT")]
    [Arguments("ALIASED_ARRAY")]
    public async Task Read_Should_Reject_Embedded_Guids_But_Allow_Pointers_And_Identical_Byte_Layouts(string variant, CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var root = new DirectoryPath(RepositoryRoot);
        var input = FixtureInput(plan, root, "Modern") with
        {
            File = root.CombineWithFilePath(FixturePath + "/layout-guid.h"),
        };
        var excluded = new HashSet<string>(StringComparer.Ordinal);
        var allowed = await reader.ReadLayoutAsync(input, cursors => Layout(cursors, excluded).ToArray(), ct).ConfigureAwait(false);
        var members = allowed.Where(row => row.Type == "Outer").Select(row => row.Member).OfType<string>();
        string[] expected = ["reference", "same_layout", "same_layout.data"];
        await Assert.That(members).IsEquivalentTo(expected, CollectionOrdering.Matching);

        var rejected = input with { Defines = [.. input.Defines, variant + "=1"] };
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => reader.ReadLayoutAsync(rejected, cursors => Layout(cursors, excluded).ToArray(), ct));

        await Assert.That(error?.Message).IsEqualTo("Native field 'Outer.embedded' embeds SDL_GUID by value.");
    }

    [Test]
    public async Task Read_Should_Match_The_Native_Layout_Inventory(CancellationToken ct)
    {
        var (plan, _, reader) = Setup(ct);
        var root = new DirectoryPath(Directory.GetCurrentDirectory());
        var inventory = await File.ReadAllLinesAsync("tests/smoke-tests/native-smoke/binding_layout.inc", ct).ConfigureAwait(false);
        var rows = inventory
            .Where(line => line.Length > 0 && char.IsAsciiLetterUpper(line[0]))
            .Select(line => line.TrimEnd(')').Split(['(', ','], StringSplitOptions.TrimEntries))
            .ToArray();
        var declared = new HashSet<string>(StringComparer.Ordinal);
        var registered = new List<string>();
        var viewErrors = new List<string>();
        var exclusions = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SDL2:SDL_rwops.h:SDL_RWops"] = "Quarantined subclass-dependent native state.",
            ["SDL2:SDL_stdinc.h:SDL_DUMMY_ENUM"] = "Internal enum-width sentinel for the SDL headers.",
            ["SDL2:SDL_syswm.h:SDL_SysWMmsg"] = "Quarantined platform-dependent native state.",
        };
        declared.UnionWith(
        [
            "POINTER SDL2:SDL_audio.h:SDL_AudioStream", "POINTER SDL2:SDL_gamecontroller.h:SDL_GameController",
            "POINTER SDL2:SDL_haptic.h:SDL_Haptic", "POINTER SDL2:SDL_hidapi.h:SDL_hid_device",
            "POINTER SDL2:SDL_joystick.h:SDL_Joystick", "POINTER SDL2:SDL_mouse.h:SDL_Cursor",
            "POINTER SDL2:SDL_mutex.h:SDL_cond", "POINTER SDL2:SDL_mutex.h:SDL_mutex", "POINTER SDL2:SDL_mutex.h:SDL_sem",
            "POINTER SDL2:SDL_render.h:SDL_Renderer", "POINTER SDL2:SDL_render.h:SDL_Texture",
            "POINTER SDL2:SDL_sensor.h:SDL_Sensor", "POINTER SDL2:SDL_stdinc.h:SDL_iconv_t", "POINTER SDL2:SDL_surface.h:SDL_BlitMap",
            "POINTER SDL2:SDL_thread.h:SDL_Thread", "POINTER SDL2:SDL_video.h:SDL_Window", "POINTER SDL2:SDL_video.h:SDL_GLContext",
            "POINTER SDL2:SDL_metal.h:SDL_MetalView", "POINTER SDL2_mixer:SDL_mixer.h:Mix_Music", "POINTER SDL2_ttf:SDL_ttf.h:TTF_Font",
            "POINTER SDL2_net:SDL_net.h:TCPsocket", "POINTER SDL2_net:SDL_net.h:UDPsocket", "POINTER SDL2_net:SDL_net.h:SDLNet_SocketSet",
            "HANDLE SDL2:SDL_vulkan.h:VkInstance", "HANDLE SDL2:SDL_vulkan.h:VkSurfaceKHR",
        ]);
        var conditional = rows
            .Where(row => row[0] == "CONDITIONAL_ENUM")
            .ToLookup(row => $"{row[1]}:{row[2]}:{row[3]}", StringComparer.Ordinal);

        foreach (var row in rows)
        {
            var key = row[0] switch
            {
                "RECORD" or "ENUM" or "CONDITIONAL_ENUM" or "POINTER" or "HANDLE" => $"{row[1]}:{row[2]}:{row[3]}",
                "EXCLUDED" => $"{row[1]}:{row[2]}:{row[3]}: {row[4].Trim('"')}",
                "MEMBER" or "VALUE" or "CONDITIONAL_VALUE" => $"{row[1]}:{row[2]}.{row[3]}",
                "ARRAY" => $"{row[1]}:{row[2]}.{row[3]}[{row[4]}]",
                _ => null,
            };

            if (key is not null)
            {
                registered.Add($"{row[0]} {key}");
            }
        }

        await RegisterDeclaredLayoutsAsync(plan, reader, root, exclusions, conditional, declared, viewErrors, ct).ConfigureAwait(false);

        var errors = registered
            .GroupBy(key => key, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => $"Duplicate: {group.Key}")
            .Concat(declared.Except(registered, StringComparer.Ordinal).Select(key => $"Missing: {key}"))
            .Concat(registered.Except(declared, StringComparer.Ordinal).Select(key => $"Extra: {key}"))
            .Concat(viewErrors)
            .Order(StringComparer.Ordinal);
        await Assert.That(errors).IsEmpty();
        await AssertDesktopValuesAsync(declared, ct).ConfigureAwait(false);
    }

    private static async Task AssertDesktopValuesAsync(HashSet<string> declared, CancellationToken ct)
    {
        const string path = "artifacts/binding-layout/win-x64/native.json";

        if (!File.Exists(path))
        {
            return;
        }

        var content = await File.ReadAllBytesAsync(path, ct).ConfigureAwait(false);
        using var document = JsonDocument.Parse(content);
        var measured = document.RootElement
            .GetProperty("rows")
            .EnumerateArray()
            .Where(row => row.GetProperty("kind").GetString() == "enumerator")
            .Select(row => $"VALUE {row.GetProperty("family").GetString()}:{row.GetProperty("type").GetString()}.{row.GetProperty("name").GetString()}")
            .Order(StringComparer.Ordinal);
        var expected = declared.Where(key => key.StartsWith("VALUE ", StringComparison.Ordinal)).Order(StringComparer.Ordinal);
        await Assert.That(measured).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    private static async Task RegisterDeclaredLayoutsAsync(GenerationPlan plan, ClangSharpNativeReader reader, DirectoryPath root,
        Dictionary<string, string> exclusions, ILookup<string, string[]> conditional,
        HashSet<string> declared, List<string> viewErrors, CancellationToken ct)
    {
        foreach (var family in plan.Families)
        {
            foreach (var header in GenerationPlan.Headers(family))
            {
                var desktop = plan.Invocation(family, "Modern", header, root) with { Undefines = [] };
                var views = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal)
                    ? plan.Settings.PlatformViews.Select(view => (view.Name, plan.Invocation(family, "Modern", header, root, view))).Prepend(("desktop", desktop))
                    : [("desktop", desktop)];
                var prefix = $"{family.LibraryName}:{header}:";
                var excluded = exclusions.Keys
                    .Where(key => key.StartsWith(prefix, StringComparison.Ordinal))
                    .Select(key => key[prefix.Length..])
                    .ToHashSet(StringComparer.Ordinal);
                var desktopEnums = new HashSet<string>(StringComparer.Ordinal);

                foreach (var (view, invocation) in views)
                {
                    var layout = await reader.ReadLayoutAsync(invocation, cursors => Layout(cursors, excluded).ToArray(), ct).ConfigureAwait(false);

                    foreach (var (type, member, count, isEnum) in layout)
                    {
                        var owner = prefix + type;

                        if (exclusions.TryGetValue(owner, out var reason))
                        {
                            declared.Add($"EXCLUDED {owner}: {reason}");
                            continue;
                        }

                        if (isEnum && view == "desktop")
                        {
                            desktopEnums.Add(type);
                        }

                        var viewOnly = isEnum && !desktopEnums.Contains(type);

                        if (member is not null)
                        {
                            var key = $"{family.LibraryName}:{type}.{member}";
                            var valueKind = viewOnly ? "CONDITIONAL_VALUE" : "VALUE";
                            var memberKey = count is null ? $"MEMBER {key}" : string.Create(CultureInfo.InvariantCulture, $"ARRAY {key}[{count}]");
                            declared.Add(isEnum ? $"{valueKind} {key}" : memberKey);
                            continue;
                        }

                        var enumKind = viewOnly ? "CONDITIONAL_ENUM" : "ENUM";
                        var kind = isEnum ? enumKind : "RECORD";
                        declared.Add($"{kind} {owner}");

                        if (viewOnly && conditional[owner].Any(row => row[5] != view || !invocation.Defines.Any(define => define.Split('=', 2)[0] == row[4])))
                        {
                            viewErrors.Add($"Unexpected view: {owner} in {view}");
                        }
                    }
                }
            }
        }
    }

    private static IEnumerable<(string Type, string? Member, long? Count, bool IsEnum)> Layout(CXCursor[] declared, HashSet<string> excluded)
    {
        var aliases = declared.Where(cursor => cursor.Kind == CXCursor_TypedefDecl).ToLookup(cursor => cursor.Type.CanonicalType.Declaration);

        foreach (var cursor in declared.Where(cursor => cursor.IsDefinition && cursor.Kind is CXCursor_StructDecl or CXCursor_UnionDecl or CXCursor_EnumDecl))
        {
            using var spelling = cursor.Spelling;
            var name = spelling.ToString();

            if (name.Length == 0)
            {
                using var alias = aliases[cursor].FirstOrDefault().Spelling;
                name = alias.ToString();
            }

            var isEnum = cursor.Kind == CXCursor_EnumDecl;
            yield return (name, null, null, isEnum);

            foreach (var member in excluded.Contains(name) ? [] : Members(cursor, name, ""))
            {
                yield return (name, member.Path, member.Count, isEnum);
            }
        }
    }

    private static IEnumerable<(string Path, long? Count)> Members(CXCursor record, string owner, string prefix)
    {
        foreach (var field in ClangSharpNativeReader.Children(record).Where(cursor => cursor.Kind is CXCursor_FieldDecl or CXCursor_EnumConstantDecl))
        {
            using var spelling = field.Spelling;
            var path = prefix + spelling;
            var type = field.Type.CanonicalType;

            if (field.Kind == CXCursor_FieldDecl && (field.FieldDeclBitWidth >= 0 || type.kind == CXType_IncompleteArray))
            {
                throw new InvalidDataException($"Unsupported native layout field '{path}'.");
            }

            var anonymous = path == prefix && type.kind == CXType_Record;
            long? count = type.kind == CXType_ConstantArray ? type.ArraySize : null;

            if (!anonymous)
            {
                yield return (path, count);
            }

            var element = type;
            var nested = path;

            while (element.kind == CXType_ConstantArray)
            {
                element = element.ArrayElementType.CanonicalType;
                nested += "[0]";
            }

            if (element.kind == CXType_Record)
            {
                // The standalone alignment exception cannot cover a field in a containing record.
                using var tag = element.Declaration.Spelling;

                if (tag.ToString() is "SDL_GUID" or "SDL_JoystickGUID")
                {
                    throw new InvalidDataException($"Native field '{owner}.{path}' embeds SDL_GUID by value.");
                }

                foreach (var child in Members(clang.getCursorDefinition(element.Declaration), owner, anonymous ? prefix : nested + "."))
                {
                    yield return child;
                }
            }
        }
    }

    private static ClangSharpSettings FixtureInput(GenerationPlan plan, DirectoryPath output, string backend)
    {
        var fixture = new DirectoryPath(RepositoryRoot).Combine(FixturePath);
        return plan.Invocation(plan.Families[0], backend, "SDL_main.h", output) with
        {
            File = fixture.CombineWithFilePath("frontend.h"),
            ResponseFiles = [fixture.CombineWithFilePath("frontend.rsp")],
            IncludeDirectories = [fixture.Combine("include-first"), fixture.Combine("include-second"), fixture],
            Defines = ["FROM_INVOCATION=1", "REMOVED=1"],
            Undefines = ["REMOVED"],
            Exclusions = [],
        };
    }

    private static async Task MatchAsync(HostProcessRunner processes, ClangSharpNativeReader reader, ClangSharpSettings input, CancellationToken ct,
        bool fixture = false)
    {
        var receipt = new List<string>();
        var declarations = await reader.ReadAsync(input, receipt, ct).ConfigureAwait(false);
        var arguments = ClangSharpTool.RenderArguments(input);
        var request = new HostProcessRequest("dotnet", [], input.WorkingDirectory.FullPath, RawArguments: arguments.Render());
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

        if (fixture)
        {
            await Assert.That(actual.Select(item => item.NativeEntryPoint)).IsEquivalentTo(FixtureNames, CollectionOrdering.Matching);
            await Assert.That(evidence.Constants.Select(constant => (constant.Name, constant.Initializer)))
                .IsEquivalentTo([("FRONTEND_VALUE", (string?)"17")], CollectionOrdering.Matching);
            await CheckFixtureArgumentsAsync(input, arguments).ConfigureAwait(false);
            await CheckFixtureReceiptAsync(input, receipt).ConfigureAwait(false);
        }

        var expected = declarations
            .Select(item => (item.NativeName, item.ManagedName))
            .Order();
        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching).Because(input.File.FullPath);
    }

    private static async Task CheckFixtureReceiptAsync(ClangSharpSettings input, List<string> receipt)
    {
        var frontend = receipt.Single(line => line.StartsWith("Native frontend:", StringComparison.Ordinal));
        var root = new DirectoryPath(RepositoryRoot);
        await Assert.That(frontend).StartsWith($"Native frontend: {input.File}; cwd: {root}; target: i686-pc-windows-msvc");
        var fixture = root.Combine(FixturePath);
        var vector = $"--language=c++ | --std=c++20 | -Wno-pragma-once-outside-header | --include-directory={fixture}/include-first | " +
            $"--include-directory={fixture}/include-second | --include-directory={fixture} | " +
            "--define-macro=FROM_RESPONSE=1 | --define-macro=FROM_INVOCATION=1 | --define-macro=REMOVED=1 | " +
            $"--target=i686-pc-windows-msvc | --undefine-macro=REMOVED | -resource-dir | {FixtureResources}";
        await Assert.That(frontend).EndsWith($"flags: 12289; resources: {FixtureResources}; argv: {vector}");
    }

    private static async Task CheckFixtureArgumentsAsync(ClangSharpSettings input, ProcessArgumentBuilder arguments)
    {
        var fixture = new DirectoryPath(RepositoryRoot).Combine(FixturePath).FullPath;
        var mode = input.Output.GetDirectory().GetDirectoryName() == "Compat" ? "codegen=compatible" : "codegen=latest";
        var tokens = arguments.Select(arg => CommandLineParser.SplitCommandLineIntoArguments(arg.Render(), removeHashComments: false).Single());
        await Assert.That(tokens).IsEquivalentTo([
            "tool", "run", "ClangSharpPInvokeGenerator", "--config", mode, "types=windows",
            "--generate", "macro-bindings", $"@{fixture}/frontend.rsp", "--method-class-name", "SDL",
            "--library-path", "SDL2", "--namespace", "Janset.SDL2", "--with-access-specifier", "SDL=Public",
            "--include-directory", $"{fixture}/include-first", "--include-directory", $"{fixture}/include-second",
            "--include-directory", fixture, "--file", $"{fixture}/frontend.h", "--output", input.Output.FullPath,
            "--define-macro", "FROM_INVOCATION=1", "REMOVED=1", "--additional=--undefine-macro=REMOVED",
        ], CollectionOrdering.Matching);
    }

    private static (GenerationPlan Plan, HostProcessRunner Processes, ClangSharpNativeReader Reader) Setup(CancellationToken ct)
    {
        var root = new DirectoryPath(RepositoryRoot);
        var cake = Substitute.For<ICakeContext>();
        cake.FileSystem.Returns(new FileSystem());
        var environment = Substitute.For<ICakeEnvironment>();
        environment.WorkingDirectory = root;
        cake.Environment.Returns(environment);
        var rid = RuntimeInformation.RuntimeIdentifier;
        var arguments = new ParsedArguments(null, "Release", null, null, [], rid, [], null, [], [], null, null);
        var paths = new PathService(root, arguments, Substitute.For<ICakeLog>());
        var runtime = Substitute.For<IRuntimeProfile>();
        var manifest = new ManifestRepository(cake, paths.GetManifestFile());
        var triplet = manifest.Load().Runtimes.Single(item => item.Rid == rid).Triplet;
        runtime.Triplet.Returns(triplet);
        var context = new BuildContext(cake, paths, runtime, arguments, ct);
        var config = new BindingGenerationConfigRepository(manifest);
        var plan = new GenerationPlan(context, config.LoadGlobalSettings(), [.. config.EnumerateEnabledFamilies().Select(family => config.Load(family).Value)]);
        plan.StageHeaders(StagedHeaders.Combine(Guid.NewGuid().ToString("N")));
        var processes = new HostProcessRunner();
        return (plan, processes, new ClangSharpNativeReader(cake, processes, ToolRoot));
    }
}
