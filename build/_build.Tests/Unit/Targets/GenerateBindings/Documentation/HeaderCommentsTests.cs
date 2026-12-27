using Build.Targets.GenerateBindings.Documentation;
using Build.Tests.Fixtures;
using Build.Tools.ClangSharp;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.GenerateBindings.Documentation;

public sealed class HeaderCommentsTests
{
    [Test]
    public async Task ReadMacros_Should_Take_The_Comment_Above_A_Macro_Or_Behind_Its_Last_Line()
    {
        var comments = HeaderComments.ReadMacros("SDL_door.h", FixtureLoader.Load("BindingGeneration/Generation/macro-comments.txt"));

        await Assert.That(comments.Select(comment => $"{comment.File}:{comment.Line} {comment.Name} {comment.Text}")).IsEquivalentTo(
            [
                "SDL_door.h:2 SDL_ABOVE /** above */",
                "SDL_door.h:3 SDL_BEHIND /**< behind */",
                "SDL_door.h:4 SDL_LONG /**< of a long one */",
                "SDL_door.h:9 SDL_INDENTED /*! \\brief gfx */",
                "SDL_door.h:15 SDL_GUARDED /** guarded */",
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("/** what it is */\nint field; /**< Read-only */", 2, "/** what it is\n *\n * Read-only */")]
    [Arguments("int other; /**< of another */\nint field; /**< Read-only */", 2, "/**< Read-only */")]
    [Arguments("/** of another */\nint other;\nint field; /**< Read-only */", 3, "/**< Read-only */")]
    public async Task WithCommentAbove_Should_Join_What_Stands_Above_And_Behind_A_Field(string header, int line, string text)
    {
        var comment = HeaderComments.WithCommentAbove(new NativeComment("SDL_Door.field", "/**< Read-only */", "SDL_door.h", (uint)line, []), header);

        await Assert.That(comment.Text).IsEqualTo(text);
    }
}
