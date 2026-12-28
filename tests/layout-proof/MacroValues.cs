using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;

namespace Janset.SDL2.LayoutProof;

/// <summary>What our macros give for the arguments that the C program used.</summary>
internal static class MacroValues
{
    private const DynamicallyAccessedMemberTypes Members = DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties;

    internal static IEnumerable<KeyValuePair<string, long>> Measure(JsonElement rows) => rows
        .EnumerateArray()
        .Where(row => row.GetProperty("kind").GetString() == "macro")
        .Select(row =>
        {
            var arguments = row.GetProperty("arguments").GetString()!;
            return new KeyValuePair<string, long>(LayoutMeasurements.Key(row) + arguments,
                Evaluate(row.GetProperty("family").GetString()!, row.GetProperty("type").GetString()!, arguments));
        });

    private static long Evaluate(string family, string name, string arguments)
    {
        var owner = Owner(family);

        if (arguments.Length == 0)
        {
            return Convert.ToInt64(owner.GetProperty(name)!.GetValue(obj: null), CultureInfo.InvariantCulture);
        }

        var method = owner.GetMethod(name)!;
        var values = arguments.Trim('(', ')').Split(',').Zip(method.GetParameters(), (text, parameter) => Parse(text.Trim(), parameter.ParameterType));
        var result = method.Invoke(obj: null, [.. values]);
        return Convert.ToInt64(result is SDL_bool condition ? (bool)condition : result, CultureInfo.InvariantCulture);
    }

    private static object Parse(string text, Type type)
    {
        if (type.IsEnum)
        {
            return Enum.Parse(type, text);
        }

        var number = text.StartsWith("0x", StringComparison.Ordinal) ? Convert.ToInt64(text, 16) : long.Parse(text, CultureInfo.InvariantCulture);
        return Convert.ChangeType(number, type, CultureInfo.InvariantCulture);
    }

    [return: DynamicallyAccessedMembers(Members)]
    private static Type Owner(string family) => family switch
    {
        "SDL2" => typeof(SDL),
        "SDL2_image" => typeof(Image.SDL_image),
        "SDL2_mixer" => typeof(Mixer.SDL_mixer),
        "SDL2_net" => typeof(Net.SDL_net),
        "SDL2_ttf" => typeof(Ttf.SDL_ttf),
        _ => throw new InvalidDataException($"No macros of {family} are known."),
    };
}
