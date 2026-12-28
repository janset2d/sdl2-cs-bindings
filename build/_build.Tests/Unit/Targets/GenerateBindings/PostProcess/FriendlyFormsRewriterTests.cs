using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class FriendlyFormsRewriterTests
{
    private const string Source = "BindingGeneration/Generation/friendly-forms.cs.txt";

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration with
    {
        FamilyId = "sdl2-core",
        FriendlyForms = Forms(
            ("SDL_Find", "name utf8, default utf8?, return utf8?"),
            ("SDL_Draw", "text latin1"),
            ("SDL_Open", "file utf8"),
            ("SDL_GetSize", "w out, h out"),
            ("SDL_Push", "event ref"),
            ("SDL_Overlap", "a in, b in"),
            ("SDL_Copy2", "source in?, target in?"),
            ("SDL_DrawLines", "points ReadOnlySpan(count)"),
            ("SDL_Mix", "dst Span(len), src ReadOnlySpan(len)"),
            ("SDL_Peep", "events Span?(numevents)"),
            ("SDL_Ramp", "ramp Span(256), red ReadOnlySpan?(256)"),
            ("SDL_GetKeys", "numkeys out, return ReadOnlySpan(numkeys)"),
            ("SDL_Measure", "text utf16, width out"),
            ("SDL_Load", "file utf8, target pointer, return pointer"),
            ("SDL_Take", "text utf8, return freed?"),
            ("SDL_GetDefault", "name freed?, place out"),
            ("SDL_Queue", "data ReadOnlySpan(len)"),
            ("SDL_Read", "ptr Span(maxnum*size)"),
            ("SDL_LoadBytes", "file utf8, size out, return bytes(size)"),
            ("SDL_LoadSound", "spec out, samples bytes(length,SDL_FreeSound), length out, return value?"),
            ("SDL_Fetch", "data bytes(length), length out"),
            ("SDL_ReadPixels", "rect in?, pixels Pixels(renderer,rect,pitch)"),
            ("SDL_GetInfo", "info out(version,SDL_VERSION)")),
        RawForms = ImmutableDictionary<string, ImmutableList<string>>.Empty
            .Add("The caller frees the result.", ["SDL_Copy", "SDL_Count", "SDL_FreeSound"])
            .Add("A function pointer needs unsafe in every form.", ["SDL_GetFilter"]),
    };

    [Test]
    public async Task Rewrite_Should_Give_Each_Function_Its_Forms_And_Keep_The_Raw_Ones()
    {
        var rewriter = new FriendlyFormsRewriter(Profile);
        var output = PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), rewriter);

        await Assert.That(output).IsEqualTo(FixtureLoader.Load("BindingGeneration/Generation/friendly-forms-expected.cs.txt"));
        await Assert.That(rewriter.ThrowOnErrors).ThrowsNothing();
    }

    [Test]
    public async Task Rewrite_Should_Ask_For_A_Decision_About_Every_Pointer()
    {
        await Assert.That(Errors(With("SDL_Find", "name utf8, default utf8?")))
            .IsEqualTo("friendly-forms: sdl2-core: 'SDL_Find' has text or a pointer in name and default and return: describe it in friendly_forms or name it in raw_forms.");
        await Assert.That(Errors(Profile with { FriendlyForms = Profile.FriendlyForms.Remove("SDL_ReadPixels") }))
            .IsEqualTo("friendly-forms: sdl2-core: 'SDL_ReadPixels' has text or a pointer in rect and pixels: describe it in friendly_forms or name it in raw_forms.");
        await Assert.That(Errors(With("SDL_LoadBytes", "file utf8, size out")))
            .IsEqualTo("friendly-forms: sdl2-core: 'SDL_LoadBytes' has text or a pointer in file and size and return: describe it in friendly_forms or name it in raw_forms.");
        await Assert.That(Errors(Profile, "SDL_SetData(SDL_Window window", "SDL_SetData(ushort amount"))
            .IsEqualTo("friendly-forms: sdl2-core: 'SDL_SetData' has text or a pointer in userdata: describe it in friendly_forms or name it in raw_forms.");
        await Assert.That(Errors(Profile, "SDL_SetData(SDL_Window window", "SDL_SetData(nuint* amount"))
            .IsEqualTo("friendly-forms: sdl2-core: 'SDL_SetData' has text or a pointer in amount and userdata: describe it in friendly_forms or name it in raw_forms.");
    }

    [Test]
    [Arguments("SDL_Find", "name utf8, default utf-8, return utf8?", "utf-8", "default")]
    [Arguments("SDL_Find", "name utf8, default utf8?, return latin1", "latin1", "return")]
    [Arguments("SDL_Find", "name in, default utf8?, return utf8?", "in", "name")]
    [Arguments("SDL_GetSize", "w in, h out", "in", "w")]
    [Arguments("SDL_GetSize", "w freed?, h out", "freed?", "w")]
    [Arguments("SDL_Take", "text freed?, return freed?", "freed?", "text")]
    [Arguments("SDL_Find", "name utf8, default utf8?, return freed?", "freed?", "return")]
    [Arguments("SDL_GetDefault", "name freed, place out", "freed", "name")]
    [Arguments("SDL_Queue", "data Span(len)", "Span(len)", "data")]
    [Arguments("SDL_Queue", "data in", "in", "data")]
    [Arguments("SDL_Read", "ptr ReadOnlySpan(maxnum*size)", "ReadOnlySpan(maxnum*size)", "ptr")]
    [Arguments("SDL_Read", "ptr Span(maxnum*bytes)", "Span(maxnum*bytes)", "ptr")]
    [Arguments("SDL_ReadPixels", "rect in?, pixels Pixels(renderer,rect,Ypitch)", "Pixels(renderer,rect,Ypitch)", "pixels")]
    [Arguments("SDL_ReadPixels", "rect in?, pixels Pixel(renderer,rect,pitch)", "Pixel(renderer,rect,pitch)", "pixels")]
    [Arguments("SDL_ReadPixels", "rect Pixels(renderer,pitch), pixels pointer", "Pixels(renderer,pitch)", "rect")]
    [Arguments("SDL_LoadBytes", "file utf8, size ref, return bytes(size)", "bytes(size)", "return")]
    [Arguments("SDL_LoadBytes", "file utf8, size out, return bytes(count)", "bytes(count)", "return")]
    [Arguments("SDL_LoadSound", "spec out, samples bytes(length), length out, return value", "bytes(length)", "samples")]
    [Arguments("SDL_LoadBytes", "file utf8, size out, return bytes(size,SDL_Mix)", "bytes(size,SDL_Mix)", "return")]
    [Arguments("SDL_LoadBytes", "file utf8, size out, return bytes(size,SDL_FreeSound)", "bytes(size,SDL_FreeSound)", "return")]
    [Arguments("SDL_LoadSound", "spec out, samples bytes(length,SDL_NotReal), length out, return value?", "bytes(length,SDL_NotReal)", "samples")]
    [Arguments("SDL_LoadSound", "spec out, samples bytes(length,SDL_Count), length out, return value?", "bytes(length,SDL_Count)", "samples")]
    [Arguments("SDL_LoadSound", "spec out, samples bytes(length*2), length out, return value?", "bytes(length*2)", "samples")]
    [Arguments("SDL_LoadSound", "spec out, samples bytes?(length), length out, return value?", "bytes?(length)", "samples")]
    [Arguments("SDL_LoadSound", "spec bytes(length), samples pointer, length out, return value?", "bytes(length)", "spec")]
    [Arguments("SDL_GetKeys", "numkeys out, return bytes(numkeys)", "bytes(numkeys)", "return")]
    [Arguments("SDL_Overlap", "a out, b in", "out", "a")]
    [Arguments("SDL_DrawLines", "points Span(count)", "Span(count)", "points")]
    [Arguments("SDL_DrawLines", "points ReadOnlySpan(length)", "ReadOnlySpan(length)", "points")]
    [Arguments("SDL_GetKeys", "numkeys out, return ReadOnlySpan(16)", "ReadOnlySpan(16)", "return")]
    [Arguments("SDL_GetKeys", "numkeys out, return ReadOnlySpan(event)", "ReadOnlySpan(event)", "return")]
    [Arguments("SDL_GetKeys", "numkeys in, return ReadOnlySpan(numkeys)", "in", "numkeys")]
    [Arguments("SDL_GetKeys", "numkeys ref, return ReadOnlySpan(numkeys)", "ReadOnlySpan(numkeys)", "return")]
    [Arguments("SDL_GetKeys", "numkeys pointer, return ReadOnlySpan(numkeys)", "ReadOnlySpan(numkeys)", "return")]
    [Arguments("SDL_GetFilter", "filter out", "out", "filter")]
    [Arguments("SDL_GetInfo", "info out(version)", "out(version)", "info")]
    [Arguments("SDL_GetInfo", "info out(version,SDL_VERSION,minor)", "out(version,SDL_VERSION,minor)", "info")]
    [Arguments("SDL_GetInfo", "info ref(version,SDL_VERSION)", "ref(version,SDL_VERSION)", "info")]
    [Arguments("SDL_Ramp", "ramp out(256), red ReadOnlySpan?(256)", "out(256)", "ramp")]
    [Arguments("SDL_Ramp", "ramp Span(0), red ReadOnlySpan?(256)", "Span(0)", "ramp")]
    [Arguments("SDL_Ramp", "ramp Span(256abc), red ReadOnlySpan?(256)", "Span(256abc)", "ramp")]
    [Arguments("SDL_Ramp", "ramp Span(9999999999), red ReadOnlySpan?(256)", "Span(9999999999)", "ramp")]
    public async Task Rewrite_Should_Refuse_A_Kind_That_The_Header_Rules_Out(string function, string form, string kind, string slot)
    {
        var profile = With(function, form) with { RawForms = Profile.RawForms.Remove("A function pointer needs unsafe in every form.") };
        await Assert.That(Errors(profile)).Contains($"'{function}' takes no '{kind}' for {slot}");
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Leftover_Entry_And_A_Pointer_Form_With_A_Taken_Name()
    {
        var profile = With("SDL_Gone", "text utf8");

        await Assert.That(Errors(profile, "SDL_GetKeyboard", "SDL_DrawPtr")).IsEqualTo(
            "friendly-forms: sdl2-core: no function with text or a pointer is named 'SDL_Gone'; the pointer form 'SDL_DrawPtr' has the name of a function.");
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Function_In_Both_Lists_And_A_Text_That_C_Can_Change()
    {
        var both = Profile with { RawForms = Profile.RawForms.Add("Another reason.", ["SDL_Draw"]) };

        await Assert.That(Errors(both)).IsEqualTo("friendly-forms: sdl2-core: 'SDL_Draw' stands in friendly_forms and in raw_forms.");
        await Assert.That(Errors(Profile, "SDL_Draw([NativeTypeName(\"const char *\")]", "SDL_Draw([NativeTypeName(\"char *\")]")).IsEqualTo(
            "friendly-forms: sdl2-core: 'SDL_Draw' takes no 'latin1' for text.");
    }

    private static BindingGenerationConfig With(string function, string form) =>
        Profile with { FriendlyForms = Profile.FriendlyForms.SetItems(Forms((function, form))) };

    private static string Errors(BindingGenerationConfig profile, string name = "", string renamed = "")
    {
        var rewriter = new FriendlyFormsRewriter(profile);
        var source = FixtureLoader.Load(Source);
        PostProcessFixture.Rewrite(name.Length == 0 ? source : source.Replace(name, renamed, StringComparison.Ordinal), rewriter);
        return Assert.Throws<InvalidOperationException>(rewriter.ThrowOnErrors).Message;
    }

    /// <summary>One entry is a function and its slots, as in <c>name utf8, return utf8?</c>.</summary>
    private static ImmutableDictionary<string, ImmutableDictionary<string, string>> Forms(params (string Function, string Slots)[] entries) =>
        entries.ToImmutableDictionary(entry => entry.Function, entry => entry.Slots
            .Split(", ")
            .Select(slot => slot.Split(' '))
            .ToImmutableDictionary(slot => slot[0], slot => slot[1], StringComparer.Ordinal), StringComparer.Ordinal);
}
