using System.IO.Compression;
using System.Reflection.Metadata;
using System.Text;
using Build.Tests.Fixtures;
using Build.Validation.Conventions;
using Cake.Testing;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

namespace Build.Tests.Unit.Validation.Packaging;

public sealed partial class PackageOutputValidatorTests
{
    private const string Image = "lib/netstandard2.0/Janset.SDL2.Image";
    private const string Source = "public class Bindings { public int Value() => 1; }";
    private sealed record ManagedBuild(byte[] Dll, byte[] Pdb);
    private static readonly Lazy<Dictionary<string, ManagedBuild>> Builds = new(() => DefaultMetadata().TargetFrameworks.ToDictionary(tfm => tfm, Compile, StringComparer.Ordinal));

    [Test]
    [Arguments("swapped", Image + ".pdb", "portable PDB ID differs")]
    [Arguments("guid", Image + ".pdb", "portable PDB ID differs")]
    [Arguments("stamp", Image + ".pdb", "portable PDB ID differs")]
    [Arguments("missing", Image + ".pdb", "missing PDB")]
    [Arguments("duplicate", Image + ".pdb", "duplicate PDB")]
    [Arguments("omit-pair", Image + ".dll", "missing DLL")]
    [Arguments("wrong-name", Image + ".dll", "missing DLL")]
    [Arguments("bad-dll", Image + ".dll", "invalid DLL")]
    [Arguments("bad-pdb", Image + ".pdb", "invalid portable PDB")]
    public async Task ValidateAsync_Should_Identify_The_Broken_Symbol_Pair(string change, string path, string reason)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3");

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata(), change);

        await Assert.That(report.Errors).Contains(error => error.Code == "G25" && error.Message.Contains(path, StringComparison.Ordinal)
            && error.Message.Contains(reason, StringComparison.OrdinalIgnoreCase));
    }

    [Test]
    public async Task ValidateAsync_Should_Reject_Lost_Source_State_In_Both_Descriptions_And_Native_Metadata()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3") with { SourceChanged = true };
        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        var notices = report.Errors.Where(error => error.Code == "G26").Select(error => error.Message).ToArray();
        await Assert.That(notices[0]).Contains("Janset.SDL2.Image.1.2.3.nupkg").And.Contains("local changes notice");
        await Assert.That(notices[1]).Contains("Janset.SDL2.Image.Native.1.2.3.nupkg").And.Contains("local changes notice");
        await Assert.That(report.Errors.Single(error => error.Code == "G55").Message).Contains("source_changed expected 'True' actual 'False'");
    }

    [Test]
    [Arguments(new[] { "osx-x64", "linux-x64", "win-x64" }, null)]
    [Arguments(new[] { "win-x64", "linux-x64", "osx-x64", "linux-arm64" }, "G48: SDL2_image missing [linux-arm64], extra [].")]
    [Arguments(new[] { "win-x64", "linux-x64" }, "G48: SDL2_image missing [], extra [osx-x64].")]
    [Arguments(new[] { "win-x64", "linux-x64", "linux-arm64" }, "G48: SDL2_image missing [linux-arm64], extra [osx-x64].")]
    public async Task ValidateAsync_Should_Require_Exactly_The_Promised_Release_Runtimes(string[] promised, string? difference)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3") with { ReleaseCommit = ExpectedCommit };
        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata(), promised: promised);

        await Assert.That(report.Errors.SingleOrDefault(error => error.Code == "G48")?.Message).IsEqualTo(difference);
        await Assert.That(report.IsValid).IsEqualTo(difference is null);
    }

    private static ManagedBuild Compile(string framework)
    {
        using var dll = new MemoryStream();
        using var pdb = new MemoryStream();
        var tree = CSharpSyntaxTree.ParseText(Source, path: $"{framework}/Bindings.cs", encoding: Encoding.UTF8);
        var compilation = CSharpCompilation.Create("Janset.SDL2.Image", [tree], [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, deterministic: true));
        var result = compilation.Emit(dll, pdb, options: new EmitOptions(debugInformationFormat: DebugInformationFormat.PortablePdb));
        return result.Success ? new ManagedBuild(dll.ToArray(), pdb.ToArray()) : throw new InvalidOperationException(string.Join('\n', result.Diagnostics));
    }

    private static async Task AddManagedAssetsAsync(FakeFile package, string family, string extension, string? change)
    {
        await using var stream = package.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Update);

        foreach (var (framework, build) in Builds.Value)
        {
            var fault = framework == "netstandard2.0" ? change : null;
            var name = fault == "wrong-name" ? "Other" : FamilyIdentifierConventions.ManagedPackageId(family);
            byte[][] entries = (fault, extension) switch
            {
                ("omit-pair", _) or ("missing", "pdb") => [],
                ("duplicate", "pdb") => [build.Pdb, build.Pdb],
                ("bad-dll", "dll") or ("bad-pdb", "pdb") => [[0]],
                ("swapped", "pdb") => [Builds.Value["net10.0"].Pdb],
                ("guid", "pdb") => [ChangeId(build.Pdb, 0)],
                ("stamp", "pdb") => [ChangeId(build.Pdb, 16)],
                _ => [extension == "dll" ? build.Dll : build.Pdb],
            };

            foreach (var content in entries)
            {
                await using var entry = await archive.CreateEntry($"lib/{framework}/{name}.{extension}").OpenAsync();
                await entry.WriteAsync(content);
            }
        }
    }

    private static byte[] ChangeId(byte[] pdb, int offset)
    {
        using var provider = MetadataReaderProvider.FromPortablePdbImage([.. pdb]);
        var header = provider.GetMetadataReader().DebugMetadataHeader ?? throw new InvalidDataException("Missing portable PDB header.");
        // The portable ID starts with a 16-byte GUID followed by a four-byte stamp.
        var copy = pdb.ToArray();
        copy[header.IdStartOffset + offset] ^= 1;
        return copy;
    }
}
