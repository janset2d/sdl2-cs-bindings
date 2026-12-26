using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;
using SDL2;
using TUnit.Assertions.Enums;
using static SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// The variadic SDL functions take preformatted text. Doubling every '%' lets SDL's formatter
/// recover the literal text without reading variable arguments.
/// </summary>
public sealed class PreformattedTextAbiTests
{
    private const string Text = "100% done: %d %x %s %% é✓😀";
    private const string ErrorBeforeRefusal = "error set before the refused call";

    private static readonly Dictionary<string, Action<string>> LogFunctions = new(StringComparer.Ordinal)
    {
        ["SDL_Log"] = SDL_Log,
        ["SDL_LogVerbose"] = text => SDL_LogVerbose(1, text),
        ["SDL_LogDebug"] = text => SDL_LogDebug(2, text),
        ["SDL_LogInfo"] = text => SDL_LogInfo(3, text),
        ["SDL_LogWarn"] = text => SDL_LogWarn(4, text),
        ["SDL_LogError"] = text => SDL_LogError(5, text),
        ["SDL_LogCritical"] = text => SDL_LogCritical(6, text),
        ["SDL_LogMessage"] = text => SDL_LogMessage(19, SDL_LogPriority.SDL_LOG_PRIORITY_WARN, text),
    };

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlError)]
    public async Task SDLSetError_Should_Store_The_Message_Text_Verbatim()
    {
        (int result, string error) = SetErrorAndRead(Text);

        await Assert.That(result).IsEqualTo(-1);
        await Assert.That(error).IsEqualTo("100% done: %d %x %s %% é✓😀");
    }

    /// <summary>Doubled percent signs and three-byte characters both need more bytes than the message has characters.</summary>
    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlError)]
    [Arguments("%", 1), Arguments("%", 400), Arguments("✓", 400), Arguments("a%😀", 2000)]
    public async Task SDLSetError_Should_Store_Text_Of_Any_Length(string part, int count)
    {
        string text = string.Concat(Enumerable.Repeat(part, count));

        (_, string error) = SetErrorAndRead(text);

        await Assert.That(error).IsEqualTo(text);
    }

#if NET
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    public async Task SDLLogDebug_Should_Not_Allocate_When_The_Priority_Hides_The_Message()
    {
        SDL_LogDebug(0, Text);
        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < 100; i++)
        {
            SDL_LogDebug(0, Text);
        }

        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        await Assert.That(allocated).IsEqualTo(0L);
    }
#endif

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlError)]
    public async Task SDLSetError_Should_Refuse_An_Embedded_Nul()
    {
        (Exception? refusal, string error) = SetErrorAfterAnother("before\0after");

        ArgumentException? argument = await Assert.That(refusal).IsTypeOf<ArgumentException>();
        await Assert.That(argument!.ParamName).IsEqualTo("message");
        await Assert.That(argument.Message).StartsWith("The message contains an embedded NUL character.");
        await Assert.That(error).IsEqualTo(ErrorBeforeRefusal);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlError)]
    public async Task SDLSetError_Should_Refuse_Null()
    {
        (Exception? refusal, string error) = SetErrorAfterAnother(null!);

        ArgumentNullException? argument = await Assert.That(refusal).IsTypeOf<ArgumentNullException>();
        await Assert.That(argument!.ParamName).IsEqualTo("message");
        await Assert.That(error).IsEqualTo(ErrorBeforeRefusal);
    }

    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Arguments("SDL_Log", 0, SDL_LogPriority.SDL_LOG_PRIORITY_INFO)]
    [Arguments("SDL_LogVerbose", 1, SDL_LogPriority.SDL_LOG_PRIORITY_VERBOSE)]
    [Arguments("SDL_LogDebug", 2, SDL_LogPriority.SDL_LOG_PRIORITY_DEBUG)]
    [Arguments("SDL_LogInfo", 3, SDL_LogPriority.SDL_LOG_PRIORITY_INFO)]
    [Arguments("SDL_LogWarn", 4, SDL_LogPriority.SDL_LOG_PRIORITY_WARN)]
    [Arguments("SDL_LogError", 5, SDL_LogPriority.SDL_LOG_PRIORITY_ERROR)]
    [Arguments("SDL_LogCritical", 6, SDL_LogPriority.SDL_LOG_PRIORITY_CRITICAL)]
    [Arguments("SDL_LogMessage", 19, SDL_LogPriority.SDL_LOG_PRIORITY_WARN)]
    [Arguments("SDL_LogMessage", 19, SDL_LogPriority.SDL_LOG_PRIORITY_WARN, true)]
    public async Task SDLLogFunctions_Should_Deliver_Literal_Text_After_Newline_Handling(string function, int category, SDL_LogPriority priority,
        bool trailingCrLf = false)
    {
        IReadOnlyList<(int Category, SDL_LogPriority Priority, string Text)> entries = CaptureLog(function, trailingCrLf ? Text + "\r\n" : Text);

        await Assert.That(entries).IsEquivalentTo([(category, priority, "100% done: %d %x %s %% é✓😀")], CollectionOrdering.Matching);
    }

    private static (int Result, string Error) SetErrorAndRead(string message)
    {
        SdlError.Clear();
        int result = SDL_SetError(message);

        return (result, SdlError.Current);
    }

    private static (Exception? Refusal, string Error) SetErrorAfterAnother(string message)
    {
        SDL_SetError(ErrorBeforeRefusal);

        try
        {
            SDL_SetError(message);
            return (null, SdlError.Current);
        }
        catch (Exception exception)
        {
            return (exception, SdlError.Current);
        }
    }

    private static IReadOnlyList<(int Category, SDL_LogPriority Priority, string Text)> CaptureLog(string function, string message)
    {
        using SdlLogCapture capture = SdlLogCapture.AtEveryPriority();
        LogFunctions[function](message);

        return [.. capture.Entries];
    }
}
