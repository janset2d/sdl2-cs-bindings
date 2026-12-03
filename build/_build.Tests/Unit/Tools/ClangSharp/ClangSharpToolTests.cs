using System.Text.Json;
using Build.Tests.Fixtures;
using Build.Tools.ClangSharp;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Tools.ClangSharp;

public sealed class ClangSharpToolTests
{
    [Test]
    public async Task NativeFrontend_Should_Accept_The_Constant_Folding_Remedy()
    {
        var frontend = await ReadFrontendAsync("--with-constant-folded-value\nVALUE");
        await Assert.That(frontend.Arguments)
            .IsEquivalentTo(["--language=c++", "-Wno-pragma-once-outside-header"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("--additional=-resource-dir=fixtures", "-resource-dir=fixtures")]
    [Arguments("--additional=-resource-dir\n--additional=fixtures", "-resource-dir")]
    public async Task NativeFrontend_Should_Record_Resources_From_Additional_Arguments(string response, string token)
    {
        var frontend = await ReadFrontendAsync(response);
        await Assert.That(frontend.Resources).IsEqualTo("fixtures");
        await Assert.That(frontend.Arguments[2]).IsEqualTo(token);
    }

    [Test]
    [Arguments("--future-flag=value", "types=windows", "macro-bindings", "Unsupported response-file token in /repo/rules.rsp: --future-flag=value")]
    [Arguments("", "codegen=unknown", "macro-bindings", "Unsupported ClangSharp configuration mode: codegen=unknown.")]
    [Arguments("", "types=windows", "unknown", "Unsupported ClangSharp generation feature: unknown.")]
    public async Task NativeFrontend_Should_Refuse_Unknown_Directives(string response, string mode, string feature, string expected)
    {
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => ReadFrontendAsync(response, mode, feature));
        await Assert.That(error?.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task NativeFrontend_Should_Admit_The_Normalized_Traversal_Path()
    {
        var frontend = await ReadFrontendAsync("--traverse\n./first/../included.h");
        string[] candidates = ["other/included.h", "included.h"];
        var admitted = candidates.Where(path => frontend.Admits(false, System.IO.Path.GetFullPath(path), path, path));
        await Assert.That(admitted).IsEquivalentTo(["included.h"], CollectionOrdering.Matching);
    }

    private static Task<ClangSharpFrontend> ReadFrontendAsync(string response, string mode = "types=windows", string feature = "macro-bindings")
    {
        var tokens = JsonSerializer.Deserialize<string[]>(FixtureLoader.Load("ClangSharp/core-neutral-compat.json"))!;
        var rsp = new FilePath("/repo/rules.rsp");
        var invocation = ClangSharpData.SettingsFrom(tokens) with
        {
            WorkingDirectory = new DirectoryPath(Directory.GetCurrentDirectory()),
            Config = [mode],
            Generate = [feature],
            ResponseFiles = [rsp],
            IncludeDirectories = [],
            Defines = [],
            Undefines = [],
        };
        var world = FakeCakeWorld.CreateLinux().WithTextFile(rsp, response);
        return ClangSharpFrontend.CreateAsync(world.CakeContext, invocation);
    }

    [Test]
    public async Task RenderArguments_Should_Separate_Modes_And_Features_Before_Response_Files()
    {
        var tokens = JsonSerializer.Deserialize<string[]>(FixtureLoader.Load("ClangSharp/core-neutral-compat.json"))!;
        var settings = ClangSharpData.SettingsFrom(tokens) with { Config = ["codegen=compatible", "types=windows"] };

        var actual = ClangSharpTool.RenderArguments(settings)
            .Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), removeHashComments: false).Single())
            .ToArray();

        await Assert.That(actual).IsEquivalentTo([
            "tool", "run", "ClangSharpPInvokeGenerator", "--config", "codegen=compatible", "types=windows",
            "--generate", "macro-bindings", "@{REPO}/build/binding-generation/rsp/base.rsp", "@{REPO}/build/binding-generation/rsp/sdl2-core.rsp",
            "--method-class-name", "SDL", "--library-path", "SDL2", "--namespace", "SDL2", "--with-access-specifier", "SDL=Public",
            "--include-directory", "{REPO}/vcpkg_installed/x64-windows-hybrid/include/SDL2",
            "--file", "{REPO}/vcpkg_installed/x64-windows-hybrid/include/SDL2/SDL_assert.h",
            "--output", "{REPO}/spikes/binding-generators/clangsharp/src/Janset.SDL2.Core/Generated/Compat/SDL_assert.g.cs",
        ], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("core-neutral-compat")]
    [Arguments("core-neutral-modern")]
    [Arguments("core-per-header")]
    [Arguments("core-platform")]
    [Arguments("gfx-neutral")]
    public async Task RenderArguments_Should_Preserve_Recorded_Tokens(string scenario)
    {
        var expected = JsonSerializer.Deserialize<string[]>(FixtureLoader.Load($"ClangSharp/{scenario}.json"))!;
        var settings = ClangSharpData.SettingsFrom(expected);

        var actual = ClangSharpTool.RenderArguments(settings)
            .Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), removeHashComments: false).Single())
            .ToArray();

        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0)]
    [Arguments(17)]
    public async Task Run_Should_Return_Exit_Code_And_Capture_Both_Streams(int exitCode)
    {
        var expected = JsonSerializer.Deserialize<string[]>(FixtureLoader.Load("ClangSharp/core-platform.json"))!;
        var settings = ClangSharpData.SettingsFrom(expected) with { WorkingDirectory = new DirectoryPath("/repo/working directory") };
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("/usr/bin/dotnet")
            .WithProcessResult("dotnet", exitCode, "first\nsecond", "warning\nerror");
        ProcessSettings? started = null;
        world.CakeContext.ProcessRunner
            .When(runner => runner.Start(Arg.Any<FilePath>(), Arg.Any<ProcessSettings>()))
            .Do(call => started = call.Arg<ProcessSettings>());

        var result = ClangSharpTool.Run(world.CakeContext, settings);

        await Assert.That(result.ExitCode).IsEqualTo(exitCode);
        await Assert.That(result.StandardOutput).IsEquivalentTo(["first", "second"], CollectionOrdering.Matching);
        await Assert.That(result.StandardError).IsEquivalentTo(["warning", "error"], CollectionOrdering.Matching);
        var invocation = world.ProcessInvocations.Single();
        var invoked = started!.Arguments
            .Select(argument => CommandLineParser.SplitCommandLineIntoArguments(argument.Render(), removeHashComments: false).Single())
            .ToArray();
        await Assert.That(invoked).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(started.WorkingDirectory.FullPath).IsEqualTo(settings.WorkingDirectory.FullPath);
        await Assert.That(invocation.RedirectStandardOutput).IsTrue();
        await Assert.That(invocation.RedirectStandardError).IsTrue();
    }
}
