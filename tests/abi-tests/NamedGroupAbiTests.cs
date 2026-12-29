using System.Runtime.CompilerServices;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;
using static Janset.SDL2.Ttf.SDL_ttf;

namespace Janset.SDL2.AbiTests;

public sealed class NamedGroupAbiTests
{
    [Test]
    [RequiresVideoDummyDriver]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlVideo)]
    public async Task SDL_GetMouseState_Should_Return_The_Same_Mask_In_Both_Forms()
    {
        using SdlDriverScope driver = new("SDL_VIDEODRIVER", "dummy");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO | SDL_INIT_EVENTS);
        var mask = SDL_GetMouseState(out var x, out var y);
        var motion = new SDL_MouseMotionEvent { state = mask | SDL_BUTTON(SDL_BUTTON_X2) };
        var (raw, pointerX, pointerY) = ReadByPointer();

        await Assert.That(SDL_WasInit(SDL_INIT_VIDEO | SDL_INIT_EVENTS)).IsEqualTo(SDL_INIT_VIDEO | SDL_INIT_EVENTS);
        await Assert.That(mask).IsEqualTo(raw);
        await Assert.That((x, y)).IsEqualTo((pointerX, pointerY));
        await Assert.That(motion.state & SDL_BUTTON_X2MASK).IsEqualTo(SDL_BUTTON_X2MASK);

        static unsafe (SDL_MouseButtonFlags Mask, int X, int Y) ReadByPointer()
        {
            int x;
            int y;
            var value = SDL_GetMouseState(&x, &y);
            return (value, x, y);
        }
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task SDL_HapticDirection_Should_Store_The_Direction_In_The_First_Byte()
    {
        var direction = new SDL_HapticDirection { type = SDL_HAPTIC_STEERING_AXIS };
        var first = Unsafe.As<SDL_HapticDirection, byte>(ref direction);

        await Assert.That(first).IsEqualTo((byte)3);
        await Assert.That(direction.type).IsEqualTo(SDL_HapticDirectionType.SDL_HAPTIC_STEERING_AXIS);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task TTF_Font_Should_Keep_Style_Hinting_And_Alignment_Separately()
    {
        var path = TestAssetFile.Path("fonts", "TTC.ttc");
        await Assert.That(TTF_Init()).IsEqualTo(0);

        try
        {
            var font = TTF_OpenFont(path, 24);
            await Assert.That(font.IsNull).IsFalse().Because(SDL_GetError());

            try
            {
                TTF_SetFontStyle(font, TTF_STYLE_BOLD | TTF_STYLE_ITALIC);
                TTF_SetFontHinting(font, TTF_HINTING_LIGHT);
                TTF_SetFontWrappedAlign(font, TTF_WRAPPED_ALIGN_RIGHT);

                await Assert.That(TTF_GetFontStyle(font)).IsEqualTo(TTF_STYLE_BOLD | TTF_STYLE_ITALIC);
                await Assert.That(TTF_GetFontHinting(font)).IsEqualTo(TTF_HINTING_LIGHT);
                await Assert.That(TTF_GetFontWrappedAlign(font)).IsEqualTo(TTF_WRAPPED_ALIGN_RIGHT);
                await Assert.That(typeof(TTF_HintingFlags).IsDefined(typeof(FlagsAttribute), false)).IsFalse();
            }
            finally
            {
                TTF_CloseFont(font);
            }
        }
        finally
        {
            TTF_Quit();
        }
    }
}
