using Build.Targets.GenerateBindings.Documentation;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.GenerateBindings.Documentation;

public sealed class DocumentedMemberTests
{
    /// <summary>With one name for both, the second field would show the text of the first.</summary>
    [Test]
    public async Task NativeNames_Should_Tell_Two_Fields_Of_One_Name_Apart_By_Their_Path()
    {
        const string source = """
            public struct SDL_Info { public struct _info_e__Union {
                public struct _x11_e__Struct { public nint display; }
                public struct _wl_e__Struct { public nint display; } } }
            """;
        var root = await CSharpSyntaxTree.ParseText(source).GetRootAsync();
        var names = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Select(field => DocumentedMember.NativeNames(field, "SDL").First());

        await Assert.That(names).IsEquivalentTo(["SDL_Info.info.x11.display", "SDL_Info.info.wl.display"], CollectionOrdering.Matching);
    }
}
