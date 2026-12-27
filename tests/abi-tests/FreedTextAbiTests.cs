using System.Diagnostics;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Text that SDL allocates for the caller. No member of this class is unsafe or frees anything.</summary>
public sealed class FreedTextAbiTests
{
    /// <summary>It runs alone, because SDL counts the allocations of the whole process.</summary>
    [Test]
    [NotInParallel]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Clipboard_Should_Come_Back_As_Text_And_Leave_No_Memory_Behind()
    {
        using SdlDriverScope videoDriver = new("SDL_VIDEODRIVER", "dummy");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);
        SDL_SetClipboardText("Grüße, 世界");
        var (texts, leftByTexts, allocations) = ReadClipboard();
        SDL_SetClipboardText(text: null);
        var (empties, leftByEmpties, _) = ReadClipboard();

        await Assert.That(texts).IsEquivalentTo(["Grüße, 世界"], CollectionOrdering.Matching);
        await Assert.That(empties).IsEquivalentTo([string.Empty], CollectionOrdering.Matching);
        await Assert.That(allocations).IsGreaterThan(0).Because("a build of SDL that counts nothing would prove nothing");
        await Assert.That((leftByTexts, leftByEmpties)).IsEqualTo((0, 0));
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    public async Task Mapping_Should_Be_Null_For_An_Unknown_Controller()
    {
        using SdlSubsystemScope joystick = new(SDL_INIT_JOYSTICK);
        const string text = "03000000fecaef00edfe000000000000,Test pad,a:b0,b:b1,";
        var guid = SDL_JoystickGetGUIDFromString(text[..32]);
        var unknown = SDL_GameControllerMappingForGUID(guid);
        var added = SDL_GameControllerAddMapping(text);
        var known = SDL_GameControllerMappingForGUID(guid);

        await Assert.That(unknown).IsNull();
        await Assert.That(added).IsEqualTo(1);
        await Assert.That(known).IsEqualTo($"{text}platform:{SDL_GetPlatform()}");
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresAudioDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Default_Audio_Device_Should_Have_No_Name_When_The_Driver_Knows_None()
    {
        using SdlDriverScope audioDriver = new("SDL_AUDIODRIVER", "dummy");
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);

        var result = SDL_GetDefaultAudioInfo(out var name, out var spec, iscapture: 0);

        await Assert.That((result, name, spec.freq)).IsEqualTo((-1, null, 0));
    }

    /// <summary>In an app bundle of macOS it would be the folder of the resources, but no test program is one.</summary>
    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Base_Path_Should_Be_The_Folder_Of_The_Program()
    {
        using var program = Process.GetCurrentProcess();
        var folder = Path.GetDirectoryName(program.MainModule!.FileName);

        await Assert.That(SDL_GetBasePath()).IsEqualTo(folder + Path.DirectorySeparatorChar);
    }

    private static (string[] Texts, int Left, int Allocations) ReadClipboard()
    {
        var before = SDL_GetNumAllocations();
        var texts = Enumerable.Range(0, 20).Select(_ => SDL_GetClipboardText()).Distinct(StringComparer.Ordinal).ToArray();
        return (texts, SDL_GetNumAllocations() - before, before);
    }
}
