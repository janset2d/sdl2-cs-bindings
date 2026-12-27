using System.Text.RegularExpressions;
using Build.Targets.GenerateBindings.PostProcess;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>
/// What is wrong about a sentence of SDL when a friendly form stands in the place of C: a pointer that is none, a NULL that C# does not
/// take, a length that is gone, memory that the form frees. Each method gives the sentence as the form says it, or nothing when it
/// falls away. A suspicious sentence is one that the rules leave, and somebody decides about that in the manifest.
/// </summary>
/// <param name="kinds">What stands for each pointer of C, with the result under <c>return</c>.</param>
/// <param name="parameters">The parameters that the form has.</param>
internal sealed partial class FriendlySentenceRules(IReadOnlyDictionary<string, FriendlyFormKind> kinds, IReadOnlyCollection<string> parameters)
{
    private readonly FriendlyFormKind? _result = kinds.GetValueOrDefault(FriendlyFormKind.Result);

    /// <summary>The parameters that hold a length in C. The span knows it.</summary>
    private readonly string[] _gone = [.. kinds.Values
        .SelectMany(kind => kind.HasFixedLength ? [] : new[] { kind.Length, kind.Unit })
        .Where(name => name.Length > 0 && !parameters.Contains(name, StringComparer.Ordinal))];

    /// <summary>A <c>ref</c> is never null, also where C takes NULL. The form without it passes NULL.</summary>
    private readonly string[] _neverNull = [.. kinds
        .Where(slot => slot.Key != FriendlyFormKind.Result
            && slot.Value is { Name: FriendlyFormKind.Ref } or { TakesNull: false, Name: not (FriendlyFormKind.Pointer or FriendlyFormKind.UserData) })
        .Select(slot => slot.Key)];

    private readonly string[] _leftOut = [.. kinds
        .Where(slot => slot.Value is { Name: FriendlyFormKind.UserData } or { Name: FriendlyFormKind.Ref, TakesNull: true }
            && !parameters.Contains(slot.Key, StringComparer.Ordinal))
        .Select(slot => slot.Key)];

    /// <summary>The parameters that are a pointer in C only.</summary>
    private readonly string[] _values = [.. kinds
        .Where(slot => slot is { Key: not FriendlyFormKind.Result, Value.Name: not FriendlyFormKind.Pointer })
        .Select(slot => slot.Key)];

    /// <summary>The caller gets an array, which knows its length and has no zero at its end.</summary>
    private readonly FriendlyFormKind? _bytes = kinds.Values.FirstOrDefault(kind => kind.Name == FriendlyFormKind.Bytes);

    /// <summary>The caller gets a copy, so the memory of SDL is no concern of theirs.</summary>
    private bool IsCopy => _result is { IsText: true } or { Name: FriendlyFormKind.Value } ||
        kinds.Values.Any(kind => kind.Name is FriendlyFormKind.Freed or FriendlyFormKind.Bytes);

    /// <summary>A <c>string</c> comes back, whatever its encoding was in C.</summary>
    private bool IsText => _result is { IsText: true };

    private bool HasCallback => kinds.Values.Any(kind => kind.IsCallback);

    /// <summary>The callback says <c>true</c> and <c>false</c> where C returns 1 and 0.</summary>
    private bool HasPredicate => kinds.Values.Any(kind => kind.Name == FriendlyFormKind.Predicate);

    private bool HasSpan => kinds.Values.Any(kind => kind.Name is FriendlyFormKind.Span or FriendlyFormKind.ReadOnlySpan);

    /// <summary>
    /// What a form with an array never says, whatever somebody has decided about the sentence for the form with the address: where the length
    /// comes back, the zero behind the memory, and who takes it back.
    /// </summary>
    public bool IsAboutMemory(string sentence) =>
        _bytes is not null && (Terminated().IsMatch(sentence) || Mentions(sentence, _bytes.Length) || Mentions(sentence, _bytes.Release));

    /// <summary>The rules for the description. The result keeps to them too.</summary>
    public string InBody(string sentence)
    {
        sentence = PointedTo().Replace(IsCopy ? OwnershipClause().Replace(sentence, string.Empty) : sentence, string.Empty);
        sentence = IsText ? NativeEncoding().Replace(sentence, string.Empty) : sentence;
        sentence = HasCallback ? CallbackPointer().Replace(sentence, "${word}") : sentence;
        sentence = HasPredicate ? Answer().Replace(sentence, answer => answer.Value == "1" ? "true" : "false") : sentence;

        var isUntrue = (IsCopy && Ownership().IsMatch(sentence))
            || _leftOut.Any(name => Mentions(sentence, name))
            || (_values.All(name => _neverNull.Contains(name, StringComparer.Ordinal)) && NullPassed().IsMatch(sentence))
            || _neverNull.Contains(WhenNull().Match(sentence).Groups["name"].Value, StringComparer.Ordinal);

        if (isUntrue)
        {
            return string.Empty;
        }

        return WhenNotNull().Match(sentence) is { Success: true } condition && _neverNull.Contains(condition.Groups["name"].Value, StringComparer.Ordinal)
            ? char.ToUpperInvariant(sentence[condition.Length]) + sentence[(condition.Length + 1)..]
            : sentence;
    }

    public string InResult(string sentence)
    {
        sentence = InBody(sentence);

        return _result switch
        {
            { Name: FriendlyFormKind.ReadOnlySpan } => PointerToArray().Replace(sentence, "the "),
            null or { Name: FriendlyFormKind.Pointer } => sentence,
            _ => PointerToValue().Replace(sentence, string.Empty),
        };
    }

    public string InParameter(string parameter, string sentence)
    {
        if (!kinds.TryGetValue(parameter, out var kind) || kind.Name == FriendlyFormKind.Pointer)
        {
            return sentence;
        }

        if (kind.Name == FriendlyFormKind.Freed && Ownership().IsMatch(sentence))
        {
            return string.Empty;
        }

        sentence = PointerToValue().Replace(PointerToVariable().Replace(sentence, string.Empty), string.Empty);

        return kind switch
        {
            { Name: FriendlyFormKind.ReadOnlySpan or FriendlyFormKind.Span, TakesNull: true } => sentence.Replace("NULL", "an empty span", StringComparison.Ordinal),
            { TakesNull: false } or { Name: FriendlyFormKind.Freed or FriendlyFormKind.Ref } => NullAllowed().Replace(sentence, string.Empty),
            _ => sentence,
        };
    }

    /// <summary>In the description and in the result, a NULL can also be what SDL returns.</summary>
    public bool IsSuspicious(string sentence) => AddressOf().IsMatch(sentence)
        || _gone.Any(name => Mentions(sentence, name))
        || (IsCopy && CopiedMemory().IsMatch(sentence))
        || (IsText && sentence.Contains("UTF-8", StringComparison.Ordinal))
        || (HasCallback && (SuppliedByCaller().IsMatch(sentence) || NativeMemory().IsMatch(sentence)))
        || (HasPredicate && Number().IsMatch(sentence))
        || ((IsCopy || HasSpan || _values.Any(name => Mentions(sentence, name))) && NativeMemory().IsMatch(sentence))
        || (kinds.Values.Any(kind => kind.IsText) && Terminated().IsMatch(sentence))
        || (_neverNull.Length > 0 && sentence.Contains("NULL", StringComparison.Ordinal)
            && !kinds.GetValueOrDefault(WhenNotNull().Match(sentence).Groups["name"].Value, new FriendlyFormKind(FriendlyFormKind.Pointer)).TakesNull
            && (NullArgument().IsMatch(sentence) || _neverNull.Any(name => Mentions(sentence, name))));

    public bool IsSuspiciousInParameter(string parameter, string sentence)
    {
        var kind = kinds.GetValueOrDefault(parameter);
        return _gone.Any(name => Mentions(sentence, name))
            || (kind is not (null or { Name: FriendlyFormKind.Pointer }) && (NativeMemory().IsMatch(sentence) || Terminated().IsMatch(sentence)))
            || (_neverNull.Contains(parameter, StringComparer.Ordinal) && NullFromCaller().IsMatch(sentence));
    }

    /// <summary>A single letter is a word too, so it counts between backticks only.</summary>
    private static bool Mentions(string sentence, string name) =>
        Regex.IsMatch(sentence, name.Length == 1 ? $"`{name}`" : $@"\b{name}\b", RegexOptions.None, TimeSpan.FromSeconds(1));

    [GeneratedRegex(@", which must be freed with SDL_free\(\)| that stays valid at least until the next call to this function", RegexOptions.None, 1000)]
    private static partial Regex OwnershipClause();

    [GeneratedRegex(
        @"\bfreed?\b(?! to\b)|\bfree'd\b|\bSDL_free\b|\bown copy\b|\bmust copy it\b|\binternal static\b|\bowned by the caller\b"
        + @"|\bbecomes invalid\b|\bmanaged internally\b",
        RegexOptions.IgnoreCase, 1000)]
    private static partial Regex Ownership();

    /// <summary>As in <c>a function pointer used for callbacks</c> and <c>a NULL pointer will disable the callback</c>.</summary>
    [GeneratedRegex(@"\b(?<word>function) pointer\b|\b(A )?(?<word>NULL) pointer\b", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CallbackPointer();

    /// <summary>As in <c>the filter returns 0</c> and <c>1 to permit the event</c>.</summary>
    [GeneratedRegex(@"(?<=\breturns )[01]\b|\b[01](?= to )", RegexOptions.None, 1000)]
    private static partial Regex Answer();

    /// <summary>A 1 or a 0 that is no part of a version.</summary>
    [GeneratedRegex(@"(?<!\.)\b[01]\b(?!\.\d)", RegexOptions.None, 1000)]
    private static partial Regex Number();

    /// <summary>The user data without the name of its parameter.</summary>
    [GeneratedRegex(@"\buser[- ](supplied|data)\b", RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex SuppliedByCaller();

    /// <summary>As in <c>a UTF-8 string</c> and <c>the title in UTF-8 format</c>.</summary>
    [GeneratedRegex(@" in UTF-8 (encoding|format)\b| UTF-8(?= (text|string)\b)| \(8-bit, multi-byte\)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex NativeEncoding();

    [GeneratedRegex(@"\bpointer|\bpointed\b|\bfreed?\b(?! to\b)|\bSDL_free\b", RegexOptions.IgnoreCase, 1000)]
    private static partial Regex NativeMemory();

    [GeneratedRegex(@"\bcopy\b|\bvalid\b|\bowned\b", RegexOptions.IgnoreCase, 1000)]
    private static partial Regex CopiedMemory();

    /// <summary>As in an example in C.</summary>
    [GeneratedRegex(@"(?<!\w)&\w", RegexOptions.None, 1000)]
    private static partial Regex AddressOf();

    [GeneratedRegex(@"\bterminated\b", RegexOptions.IgnoreCase, 1000)]
    private static partial Regex Terminated();

    [GeneratedRegex(@"\bpass|\bpointer is\b|\bparameter|\bprovided\b|\bnot NULL\b|\bnon-NULL\b|\bbe NULL\b", RegexOptions.IgnoreCase, 1000)]
    private static partial Regex NullArgument();

    /// <summary>As in <c>You can pass NULL for either `x` or `y`</c>. It names several parameters or none.</summary>
    [GeneratedRegex(@"\bpass NULL for\b|\bNULL (may|can)( safely)? be passed\b|^If either pointer is NULL\b", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex NullPassed();

    /// <summary>SDL itself writes the one in <c>filled with the window, or NULL on error</c>.</summary>
    [GeneratedRegex(@"NULL(?! on error\b)", RegexOptions.None, 1000)]
    private static partial Regex NullFromCaller();

    [GeneratedRegex(@"^(If|The parameter) `?(?<name>\w+)`? is (NULL\b|ignored if it is NULL\b)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex WhenNull();

    [GeneratedRegex(@"^If `?(?<name>\w+)`? is not NULL,? (then )?(?=\w)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex WhenNotNull();

    [GeneratedRegex(@"^(an? |the )?pointer to an array of ", RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex PointerToArray();

    /// <summary>As in <c>stored in the SDL_Event structure pointed to by `event`</c>.</summary>
    [GeneratedRegex(@"\bthe ((\w+ )?structure|area) pointed (to|at) by (?=`)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex PointedTo();

    /// <summary>As in <c>a pointer to variable for storing the width</c> and <c>a pointer filled in with the width</c>.</summary>
    [GeneratedRegex(
        @"^(an? |the )?pointer (to be (?=filled )|(?=filled )"
        + @"|to (an? |the )?(variable|integer|float value)( for storing| that will receive| which will be filled with) )",
        RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex PointerToVariable();

    [GeneratedRegex(@"^(an? |the )?pointer to (?=an? |the )", RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex PointerToValue();

    [GeneratedRegex(
        @"^(This argument )?can be NULL( if you don't need this information)?\.$|^if (not |non-)NULL, "
        + @"|[,;]? ?(\((can|may) be NULL\)|\(ignored if NULL\)"
        + @"|((may|can) be NULL|NULL is permitted|you can pass a NULL here if you don't care)(?=[.,]|$)"
        + @"|or NULL( if you don't need that value| to not receive such value back)?(?=\.|$))",
        RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex NullAllowed();
}
