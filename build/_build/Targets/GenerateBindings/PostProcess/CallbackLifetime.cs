using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// How long SDL may call what a function gives it, as the roster spells it: <c>slot</c> until another callback takes its place, <c>call</c>
/// until the function returns, <c>until SDL_Remove</c> until that function ends it. <c>slot of window until SDL_Destroy</c> is one for each window, and
/// <c>until the call of done</c> ends with another callback of the same function.
/// </summary>
/// <param name="IsSlot">There is one callback at a time, and NULL switches it off.</param>
/// <param name="IsCall">The callback only runs inside the function.</param>
/// <param name="IsOnce">The same callback given twice counts once.</param>
/// <param name="EndsWithZero">The callback also ends when it returns zero.</param>
/// <param name="Owner">The parameter that has a slot of its own.</param>
/// <param name="Last">The parameter with the callback that SDL calls once at the end.</param>
/// <param name="Remover">The function that ends the others. It takes the callback again, or the number that the first function gave.</param>
internal sealed partial record CallbackLifetime(bool IsSlot, bool IsCall, bool IsOnce, bool EndsWithZero, string Owner, string Last, string Remover)
{
    public string Description => this switch
    {
        { Owner.Length: > 0 } => $"until another one or <see langword=\"null\"/> takes its place for the same <c>{Owner}</c>, or <c>{Remover}</c> ends it",
        { Last.Length: > 0 } => $"until SDL calls <c>{Last}</c>",
        { IsSlot: true } => "until another one or <see langword=\"null\"/> takes its place",
        { IsCall: true } => "during the call",
        { EndsWithZero: true } => $"until it returns zero or <c>{Remover}</c> ends it",
        _ => $"until <c>{Remover}</c> ends it",
    };

    public static CallbackLifetime? Parse(string text) => Shape().Match(text) is { Success: true } match
        ? new CallbackLifetime(text.StartsWith("slot", StringComparison.Ordinal), text == "call", match.Groups["once"].Success, match.Groups["zero"].Success,
            match.Groups["owner"].Value, match.Groups["last"].Value, match.Groups["remover"].Value)
        : null;

    [GeneratedRegex(
        @"^(slot( of (?<owner>\w+) until (?<remover>\w+))?|call|until the call of (?<last>\w+)|(?<once>once )?until (?<zero>zero or )?(?<remover>\w+))$",
        RegexOptions.ExplicitCapture)]
    private static partial Regex Shape();
}
