using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class RecordTextsRewriterTests
{
    [Test]
    [Arguments("char[32]", "fixed byte file_name[32]", "string GetFileName(), int GetFileNameBytes(Span<byte> target)")]
    [Arguments("const char *", "byte* file_name", "string? GetFileName(), ReadOnlySpan<byte> GetFileNameBytes()")]
    [Arguments("char *", "byte* file_name", "string? GetFileName(), ReadOnlySpan<byte> GetFileNameBytes(), void FreeFileName()")]
    [Arguments("float[3]", "fixed float data[3]", "float this[int index]")]
    [Arguments("Uint8[56]", "fixed byte padding[56]", "")]
    [Arguments("void *", "nint userdata", "")]
    public async Task VisitStructDeclaration_Should_Choose_The_Form_By_The_Type_In_C(string nativeType, string field, string forms)
    {
        await Assert.That(await FormsAsync("SDL_AnyEvent", nativeType, field)).IsEqualTo(forms);
    }

    [Test]
    public async Task VisitStructDeclaration_Should_Leave_A_Record_That_SDL_Owns_To_Its_Pointer_Type()
    {
        await Assert.That(await FormsAsync("SDL_Owned", "const char *", "byte* filename")).IsEqualTo("");
    }

    private static async Task<string> FormsAsync(string record, string nativeType, string field)
    {
        var profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration;
        var rewriter = new RecordTextsRewriter(profile with { Records = profile.Records.Add("SDL_Owned", []) });
        var source = $"public unsafe partial struct {record}\n{{\n    [NativeTypeName(\"{nativeType}\")]\n    public {field};\n}}\n";
        var root = await CSharpSyntaxTree.ParseText(PostProcessFixture.Rewrite(source, rewriter)).GetRootAsync();
        var forms = root.DescendantNodes().Select(member => member switch
        {
            MethodDeclarationSyntax method => string.Concat(method.ReturnType.ToString(), " ", method.Identifier.Text, method.ParameterList.ToString()),
            IndexerDeclarationSyntax indexer => string.Concat(indexer.Type.ToString(), " this", indexer.ParameterList.ToString()),
            _ => null,
        });
        return string.Join(", ", forms.OfType<string>());
    }
}
