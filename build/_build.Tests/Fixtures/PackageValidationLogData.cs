using Build.Data.Manifest.Models;
using Build.Targets.ValidateBindingPackages;
using Cake.Core.IO;

namespace Build.Tests.Fixtures;

/// <summary>Errors-only pack logs measured on SDK 11.0.100, the diagnostics they hold, and the reports composed from them.</summary>
internal static class PackageValidationLogData
{
    public const string Packages = "artifacts/binding-package-validation/packages";
    public const string ImageLogPath = "artifacts/binding-package-validation/logs/sdl2-image.log";
    public const string ReportPath = "artifacts/binding-package-validation/report.md";
    public const string FrameworkPolicyInvocation = "msbuild /getProperty:AllTargetFrameworks /nologo \"C:/repo/Directory.Build.props\"";
    public const string BreakingChangesSummary =
        "error : API breaking changes found. If those are intentional, the APICompat suppression file can be updated by rebuilding with '/p:ApiCompatGenerateSuppressionFile=true'";

    private const string Origin = @"C:\Program Files\dotnet\sdk\11.0.100\Sdks\Microsoft.NET.Sdk\targets\Microsoft.NET.ApiCompat.ValidatePackage.targets(39,5)";
    private const string Spike = @"E:\repos\my-projects\janset2d\sdl2-cs-bindings\spikes\binding-generators\clangsharp\src";
    private const string FixtureProject = @" [E:\repos\my-projects\janset2d\sdl2-cs-bindings\build\_build.Tests\Fixtures\Data\PackageValidation\PackageValidationFixture.csproj]";
    private const string MixerLeft = "lib/netstandard2.0/Janset.SDL2.Mixer.dll";
    private const string MixerRight = "lib/net10.0/Janset.SDL2.Mixer.dll";
    private const string FixtureNet10 = "lib/net10.0/PackageValidationFixture.dll";
    private const string FixtureNet11 = "lib/net11.0/PackageValidationFixture.dll";
    private const string FixtureNetStandard = "lib/netstandard2.0/PackageValidationFixture.dll";
    private const string ImageLeft = "lib/netstandard2.0/Janset.SDL2.Image.dll";
    private const string ImageRight = "lib/net10.0/Janset.SDL2.Image.dll";
    public const string ImageEnum = "SDL2.Image.IMG_InitFlags";
    public const string FixtureEnum = "PackageValidationFixture.PackageValidationKind";
    private const string AbsentOnNet10 = "Member 'int PackageValidationFixture.PackageValidationShapes.AbsentOnNet10(int)'";
    private const string ImageMessage =
        "Type 'SDL2.Image.IMG_InitFlags' does not implement interface 'System.ISpanFormattable' on lib/netstandard2.0/Janset.SDL2.Image.dll " +
        "but it does on lib/net10.0/Janset.SDL2.Image.dll";
    public const string WrongAssemblyFailure =
        "sdl2-image: unexpected package validation diagnostic CP0008: Type 'SDL2.Image.IMG_InitFlags' does not implement interface " +
        "'System.ISpanFormattable' on lib/netstandard2.0/Other.dll but it does on lib/net10.0/Other.dll\n" +
        "sdl2-image: missing permitted package validation diagnostic for enum 'SDL2.Image.IMG_InitFlags'.";

    public const string CompilerError = @"E:\repo\src\Janset.SDL2.Image\Generated\IMG.g.cs(3,7): error CS0246: The type or namespace name 'Missing' could not be found " +
        "(are you missing a using directive or an assembly reference?)";
    public const string RestoreError = @"E:\repo\src\Janset.SDL2.Image\Janset.SDL2.Image.csproj : error NU1101: Unable to find package Missing.Package. " +
        "No packages exist with this id in source(s): nuget.org";
    public const string MSBuildError = @"C:\Program Files\dotnet\sdk\11.0.100\Microsoft.Common.CurrentVersion.targets(5256,5): error MSB3021: " +
        "Unable to copy file \"obj\\a.dll\" to \"bin\\a.dll\". Access to the path is denied.";

    private const string PackOptions = "--output \"C:/repo/artifacts/binding-package-validation/packages\" --configuration Release " +
        "/property:EnablePackageValidation=true /property:EnableStrictModeForCompatibleFrameworksInPackage=true " +
        "/noconsolelogger /fileLogger /fileloggerparameters:ErrorsOnly;LogFile=";

    public static readonly string[] PackInvocations =
    [
        "pack \"C:/repo/spikes/binding-generators/clangsharp/src/Janset.SDL2.Core/Janset.SDL2.Core.csproj\" " + PackOptions +
            "\"C:/repo/artifacts/binding-package-validation/logs/sdl2-core.log\"",
        "pack \"C:/repo/spikes/binding-generators/clangsharp/src/Janset.SDL2.Image/Janset.SDL2.Image.csproj\" " + PackOptions +
            "\"C:/repo/artifacts/binding-package-validation/logs/sdl2-image.log\"",
        "pack \"C:/repo/spikes/binding-generators/clangsharp/src/Janset.SDL2.Gfx/Janset.SDL2.Gfx.csproj\" " + PackOptions +
            "\"C:/repo/artifacts/binding-package-validation/logs/sdl2-gfx.log\"",
        "pack \"C:/repo/spikes/binding-generators/clangsharp/src/Janset.SDL2.Ttf/Janset.SDL2.Ttf.csproj\" " + PackOptions +
            "\"C:/repo/artifacts/binding-package-validation/logs/sdl2-ttf.log\"",
        "pack \"C:/repo/spikes/binding-generators/clangsharp/src/Janset.SDL2.Mixer/Janset.SDL2.Mixer.csproj\" " + PackOptions +
            "\"C:/repo/artifacts/binding-package-validation/logs/sdl2-mixer.log\"",
    ];

    public static readonly PackageValidationLog.Diagnostic[] MixerDiagnostics =
    [
        new("CP0008", $"Type 'SDL2.Mixer.MIX_InitFlags' does not implement interface 'System.ISpanFormattable' on {MixerLeft} but it does on {MixerRight}", MixerLeft, MixerRight),
        new("CP0008", $"Type 'SDL2.Mixer.Mix_Fading' does not implement interface 'System.ISpanFormattable' on {MixerLeft} but it does on {MixerRight}", MixerLeft, MixerRight),
        new("CP0008", $"Type 'SDL2.Mixer.Mix_MusicType' does not implement interface 'System.ISpanFormattable' on {MixerLeft} but it does on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_MixCallback' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_MusicFinishedCallback' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_ChannelFinishedCallback' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_EffectFunc_t' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_EffectDone_t' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
        new("CP0001", $"Type 'SDL2.Mixer.Mix_EachSoundFontCallback' exists on {MixerLeft} but not on {MixerRight}", MixerLeft, MixerRight),
    ];

    public static readonly PackageValidationLog.Diagnostic[] AbsentOnNet10Diagnostics =
    [
        new("CP0002", $"{AbsentOnNet10} exists on {FixtureNet11} but not on {FixtureNet10}", FixtureNet10, FixtureNet11),
        new("CP0002", $"{AbsentOnNet10} exists on {FixtureNetStandard} but not on {FixtureNet10}", FixtureNetStandard, FixtureNet10),
    ];

    public static readonly PackageValidationLog.Diagnostic ImageDiagnostic = new("CP0008", ImageMessage, ImageLeft, ImageRight);

    public static readonly PackageValidationLog.Diagnostic FixtureEnumDiagnostic = new("CP0008",
        $"Type '{FixtureEnum}' does not implement interface 'System.ISpanFormattable' on {FixtureNetStandard} but it does on {FixtureNet10}",
        FixtureNetStandard, FixtureNet10);

    public static readonly PackageValidationLog.Diagnostic[] MixerMemberDiagnostics =
    [
        MixerMember("void", "SetPostMix(System.IntPtr, nint)", MixerLeft, MixerRight),
        MixerMember("void", "HookMusic(System.IntPtr, nint)", MixerLeft, MixerRight),
        MixerMember("void", "HookMusicFinished(System.IntPtr)", MixerLeft, MixerRight),
        MixerMember("void", "ChannelFinished(System.IntPtr)", MixerLeft, MixerRight),
        MixerMember("int", "RegisterEffect(int, System.IntPtr, System.IntPtr, nint)", MixerLeft, MixerRight),
        MixerMember("int", "UnregisterEffect(int, System.IntPtr)", MixerLeft, MixerRight),
        MixerMember("int", "EachSoundFont(System.IntPtr, nint)", MixerLeft, MixerRight),
        MixerMember("void", "SetPostMix(delegate* unmanaged[Cdecl]<nint, byte*, int, void>, nint)", MixerRight, MixerLeft),
        MixerMember("void", "HookMusic(delegate* unmanaged[Cdecl]<nint, byte*, int, void>, nint)", MixerRight, MixerLeft),
        MixerMember("void", "HookMusicFinished(delegate* unmanaged[Cdecl]<void>)", MixerRight, MixerLeft),
        MixerMember("void", "ChannelFinished(delegate* unmanaged[Cdecl]<int, void>)", MixerRight, MixerLeft),
        MixerMember("int", "RegisterEffect(int, delegate* unmanaged[Cdecl]<int, nint, int, nint, void>, delegate* unmanaged[Cdecl]<int, nint, void>, nint)",
            MixerRight, MixerLeft),
        MixerMember("int", "UnregisterEffect(int, delegate* unmanaged[Cdecl]<int, nint, int, nint, void>)", MixerRight, MixerLeft),
        MixerMember("int", "EachSoundFont(delegate* unmanaged[Cdecl]<byte*, nint, int>, nint)", MixerRight, MixerLeft),
    ];

    public static string MixerLog => MixerPackLog(MixerDiagnostics);

    public static string MixerLogWithMembers => MixerPackLog([.. MixerDiagnostics, .. MixerMemberDiagnostics]);

    private static string MixerPackLog(IEnumerable<PackageValidationLog.Diagnostic> diagnostics) => Log(
        $@" [{Spike}\Janset.SDL2.Mixer\Janset.SDL2.Mixer.csproj]",
        [$"error : API compatibility errors between '{MixerLeft}' (left) and '{MixerRight}' (right):",
            .. diagnostics.Select(diagnostic => $"error {diagnostic.Id}: {diagnostic.Message}"),
            BreakingChangesSummary]);

    public static string AbsentOnNet10Log => Log(FixtureProject,
    [
        $"error : API compatibility errors between '{FixtureNet10}' (left) and '{FixtureNet11}' (right):",
        $"error CP0002: {AbsentOnNet10Diagnostics[0].Message}",
        $"error : API compatibility errors between '{FixtureNetStandard}' (left) and '{FixtureNet10}' (right):",
        $"error CP0002: {AbsentOnNet10Diagnostics[1].Message}",
        BreakingChangesSummary,
    ]);

    public static string ImageLog => ImagePackLog(ImageDiagnostic);

    public static PackageValidationLog.Diagnostic ImageEnumDiagnostic(string name) =>
        ImageDiagnostic with { Message = ImageMessage.Replace(ImageEnum, name, StringComparison.Ordinal) };

    public static string ImagePackLog(PackageValidationLog.Diagnostic diagnostic) => Log($@" [{Spike}\Janset.SDL2.Image\Janset.SDL2.Image.csproj]",
    [
        $"error : API compatibility errors between '{diagnostic.LeftAsset}' (left) and '{diagnostic.RightAsset}' (right):",
        $"error {diagnostic.Id}: {diagnostic.Message}",
        BreakingChangesSummary,
    ]);

    public static string ImageReport => Lf($"""
        # Binding package validation

        Strict package validation of every enabled generated binding family. Any diagnostic other than the permitted framework-inherited difference fails the target.

        | Family | Exit code | Diagnostics | Permitted | Unexpected |
        |---|---|---|---|---|
        | sdl2-image | 1 | 1 | 1 | 0 |
        | Total | | 1 | 1 | 0 |

        ## sdl2-image

        - Exit code: 1
        - Assets: `lib/net10.0`, `lib/net11.0`, `lib/net472`, `lib/netstandard2.0`
        - Compared pairs: `netstandard2.0` ↔ `net472`, `netstandard2.0` ↔ `net10.0`, `net10.0` ↔ `net11.0`
        - Failing pairs: `lib/netstandard2.0/Janset.SDL2.Image.dll` ↔ `lib/net10.0/Janset.SDL2.Image.dll`
        - Diagnostics by ID: `CP0008` 1
        - Permitted: 1

        ### `lib/netstandard2.0/Janset.SDL2.Image.dll` ↔ `lib/net10.0/Janset.SDL2.Image.dll`

        - `CP0008` {ImageMessage}

        """);

    public static string TwoFamilyReport => Lf($"""
        # Binding package validation

        Strict package validation of every enabled generated binding family. Any diagnostic other than the permitted framework-inherited difference fails the target.

        | Family | Exit code | Diagnostics | Permitted | Unexpected |
        |---|---|---|---|---|
        | sdl2-gfx | 0 | 0 | 0 | 0 |
        | package-validation-fixture | 1 | 2 | 0 | 2 |
        | Total | | 2 | 0 | 2 |

        ## sdl2-gfx

        - Exit code: 0
        - Assets: `lib/net10.0`, `lib/net11.0`, `lib/net472`, `lib/netstandard2.0`
        - Compared pairs: `netstandard2.0` ↔ `net472`, `netstandard2.0` ↔ `net10.0`, `net10.0` ↔ `net11.0`
        - Failing pairs: none
        - Diagnostics by ID: none
        - Permitted: 0

        ## package-validation-fixture

        - Exit code: 1
        - Assets: `lib/net10.0`, `lib/net11.0`, `lib/net472`, `lib/netstandard2.0`
        - Compared pairs: `netstandard2.0` ↔ `net472`, `netstandard2.0` ↔ `net10.0`, `net10.0` ↔ `net11.0`
        - Failing pairs: `{FixtureNet10}` ↔ `{FixtureNet11}`, `{FixtureNetStandard}` ↔ `{FixtureNet10}`
        - Diagnostics by ID: `CP0002` 2
        - Permitted: 0

        ### `{FixtureNet10}` ↔ `{FixtureNet11}`

        - `CP0002` {AbsentOnNet10} exists on {FixtureNet11} but not on {FixtureNet10}

        ### `{FixtureNetStandard}` ↔ `{FixtureNet10}`

        - `CP0002` {AbsentOnNet10} exists on {FixtureNetStandard} but not on {FixtureNet10}

        """);

    /// <summary>The real manifest with binding generation enabled for one family only.</summary>
    public static ManifestConfig ManifestWithOnly(string family)
    {
        var manifest = ManifestFixture.RealManifest;
        var library = manifest.PackageFamilies.Single(candidate => string.Equals(candidate.Name, family, StringComparison.Ordinal)).LibraryRef;
        return manifest with
        {
            LibraryManifests = [.. manifest.LibraryManifests.Select(candidate => candidate with
            {
                BindingGeneration = candidate.BindingGeneration with { Enabled = string.Equals(candidate.Name, library, StringComparison.Ordinal) },
            })],
        };
    }

    /// <summary>Simulates one pack: a package with the four library assets appears in the isolated output.</summary>
    public static FakeCakeWorld SeedPackage(FakeCakeWorld world, byte[] contents)
    {
        ArgumentNullException.ThrowIfNull(world);
        var package = world.RepoRoot.CombineWithFilePath($"{Packages}/Package{world.ProcessInvocations.Count}.1.0.0.nupkg");
        return world.WithBinaryFile(package, contents);
    }

    /// <summary>A world whose every <c>dotnet pack</c> exits with <paramref name="exitCode"/> after <paramref name="pack"/> changes the world.</summary>
    public static FakeCakeWorld PackWorld(ManifestConfig manifest, int exitCode, Func<FakeCakeWorld, FakeCakeWorld> pack) => FakeCakeWorld
        .CreateWindows()
        .WithManifestObject(manifest)
        .WithToolPath(new FilePath("C:/tools/dotnet.exe"))
        .WithProcessResult("dotnet.exe", exitCode, stdOut: string.Empty)
        .WithProcessResult("dotnet.exe", FrameworkPolicyInvocation, exitCode: 0, stdOut: string.Join(';', PackageAssemblyFixture.SupportedFrameworks))
        .WithProcessSideEffect("dotnet.exe", world =>
        {
            if (world.ProcessInvocations[^1].Arguments.StartsWith("pack ", StringComparison.Ordinal))
            {
                pack(world);
            }
        });

    private static string Log(string project, IEnumerable<string> lines) => string.Concat(lines.Select(line => $"  1:23>{Origin}: {line}{project}\r\n"));

    private static PackageValidationLog.Diagnostic MixerMember(string result, string member, string source, string destination) =>
        new("CP0002", $"Member '{result} SDL2.Mixer.SDL_mixer.Mix_{member}' exists on {source} but not on {destination}", MixerLeft, MixerRight);

    private static string Lf(string text) => text.ReplaceLineEndings("\n");
}
