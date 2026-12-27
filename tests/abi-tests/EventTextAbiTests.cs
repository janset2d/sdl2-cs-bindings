using System.Runtime.InteropServices;
using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Texts and arrays of a record as a program reads them. Only the two methods that make an event in the place of SDL are unsafe.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class EventTextAbiTests
{
    private const string LongText = "にほんごのながいぶんしょう, too long for 32 bytes";

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Texts_Of_Events_Should_Be_Read_Without_Unsafe()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        var full = new string('x', 32);

        // What follows the full text in the record is no zero, so a reader that goes too far shows it.
        var editing = Typed(SDL_EventType.SDL_TEXTEDITING, full);
        editing.edit.start = 'A';
        Push(Typed(SDL_EventType.SDL_TEXTINPUT, "ağ€🌍"), editing);
        Push(Allocated(SDL_EventType.SDL_TEXTEDITING_EXT, LongText), new SDL_Event { type = SDL_EventType.SDL_DROPBEGIN });
        Push(Allocated(SDL_EventType.SDL_DROPFILE, "C:/songs/ğüş.wav"));

        await Assert.That(Pump()).IsEquivalentTo(
            ["ağ€🌍", $"composing {full}", $"composing {LongText}, then nothing", "begin nothing", "C:/songs/ğüş.wav twice, then nothing"], CollectionOrdering.Matching);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Bytes_Of_A_Text_Should_End_Before_Its_Zero()
    {
        var typed = Typed(SDL_EventType.SDL_TEXTINPUT, "ağ").text;
        var target = new byte[32];
        var small = new byte[2];
        var length = typed.GetTextBytes(target);
        var drop = Allocated(SDL_EventType.SDL_DROPFILE, "ğ.wav").drop;
        var file = drop.GetFileBytes().ToArray();
        drop.FreeFile();

        await Assert.That(target.Take(length)).IsEquivalentTo("ağ"u8.ToArray(), CollectionOrdering.Matching);
        await Assert.That(() => typed.GetTextBytes(small)).Throws<ArgumentException>();
        await Assert.That(small).IsEquivalentTo(new byte[2], CollectionOrdering.Matching).Because("a text is not cut in silence");
        await Assert.That(file).IsEquivalentTo("ğ.wav"u8.ToArray(), CollectionOrdering.Matching);
        await Assert.That(drop.GetFileBytes().Length).IsEqualTo(0);
    }

    /// <summary>It runs alone, because SDL counts the allocations of the whole process.</summary>
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Freed_Texts_Should_Leave_No_Memory_Behind()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        var before = 0;
        var drop = Allocated(SDL_EventType.SDL_DROPFILE, "a.wav").drop;
        var held = SDL_GetNumAllocations();
        _ = drop.GetFile();
        await Assert.That(SDL_GetNumAllocations()).IsEqualTo(held).Because("reading frees nothing");
        drop.FreeFile();

        // The first round leaves the entries of the queue behind.
        for (var i = 0; i < 20; i++)
        {
            Push(Allocated(SDL_EventType.SDL_DROPFILE, "a.wav"), Allocated(SDL_EventType.SDL_TEXTEDITING_EXT, LongText));
            _ = Pump();
            before = i == 0 ? SDL_GetNumAllocations() : before;
        }

        await Assert.That(before).IsGreaterThan(0).Because("a build of SDL that counts nothing would prove nothing");
        await Assert.That(SDL_GetNumAllocations() - before).IsEqualTo(0);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Arrays_Of_Numbers_Should_Have_A_Checked_Indexer()
    {
        var effect = new SDL_HapticEffect { type = SDL_HAPTIC_SPRING };
        effect.condition.direction.dir[2] = -9000;
        effect.condition.right_sat[0] = 0xFFFF;
        effect.condition.left_coeff[1] = -5;
        var sensor = new SDL_Event { type = SDL_EventType.SDL_SENSORUPDATE };
        sensor.sensor.data[5] = 9.81f;
        var copy = sensor;

        await Assert.That((effect.condition.direction.dir[2], effect.condition.right_sat[0], effect.condition.left_coeff[1])).IsEqualTo((-9000, (ushort)0xFFFF, (short)-5));
        await Assert.That((copy.sensor.data[5], copy.sensor.data[4])).IsEqualTo((9.81f, 0f));
        await Assert.That(() => copy.sensor.data[6]).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => copy.csensor.data[-1]).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlRender)]
    public async Task Text_That_SDL_Keeps_Should_Be_Read_From_The_Record()
    {
        var surface = SDL_CreateRGBSurfaceWithFormat(0, 4, 4, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var renderer = SDL_CreateSoftwareRenderer(surface);
        _ = SDL_GetRendererInfo(renderer, out var info);
        SDL_DestroyRenderer(renderer);
        SDL_FreeSurface(surface);

        await Assert.That((info.GetName(), default(SDL_RendererInfo).GetName())).IsEqualTo(("software", null));
    }

    /// <summary>The two records of a short text have it at the same place.</summary>
    internal static unsafe SDL_Event Typed(SDL_EventType type, string text)
    {
        var @event = new SDL_Event { type = type };
        var bytes = Encoding.UTF8.GetBytes(text);
        Marshal.Copy(bytes, 0, (nint)@event.text.text, bytes.Length);
        return @event;
    }

    private static unsafe SDL_Event Allocated(SDL_EventType type, string text)
    {
        var @event = new SDL_Event { type = type };
        using var bytes = SdlUtf8.Pin(text);
        var copy = SDL_strdup(bytes.Pointer);

        if (type == SDL_EventType.SDL_DROPFILE)
        {
            @event.drop.file = copy;
        }
        else
        {
            @event.editExt.text = copy;
        }

        return @event;
    }

    private static void Push(params SDL_Event[] events)
    {
        foreach (var item in events)
        {
            var @event = item;

            if (SDL_PushEvent(ref @event) != 1)
            {
                throw new InvalidOperationException($"SDL refused the event: {SDL_GetError()}");
            }
        }
    }

    private static List<string> Pump()
    {
        List<string> seen = [];

        while (SDL_PollEvent(out var e) != 0)
        {
            switch (e.type)
            {
                case SDL_EventType.SDL_TEXTINPUT:
                    seen.Add(e.text.GetText());
                    break;
                case SDL_EventType.SDL_TEXTEDITING:
                    seen.Add($"composing {e.edit.GetText()}");
                    break;
                case SDL_EventType.SDL_TEXTEDITING_EXT:
                    var composed = e.editExt.GetText();
                    e.editExt.FreeText();
                    seen.Add($"composing {composed}, then {e.editExt.GetText() ?? "nothing"}");
                    break;
                case SDL_EventType.SDL_DROPBEGIN:
                    seen.Add($"begin {e.drop.GetFile() ?? "nothing"}");
                    break;
                case SDL_EventType.SDL_DROPFILE:
                    var copy = e;
                    var times = copy.drop.GetFile() == e.drop.GetFile() ? "twice" : "once";
                    var file = e.drop.GetFile();
                    e.drop.FreeFile();
                    seen.Add($"{file} {times}, then {e.drop.GetFile() ?? "nothing"}");
                    break;
            }
        }

        return seen;
    }
}
