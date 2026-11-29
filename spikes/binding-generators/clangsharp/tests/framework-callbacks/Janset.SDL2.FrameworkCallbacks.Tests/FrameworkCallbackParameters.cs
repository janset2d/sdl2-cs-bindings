namespace Janset.SDL2.FrameworkCallbacks.Tests;

/// <summary>The operator's <c>--test-parameter</c> values; a missing one fails the test that reads it.</summary>
internal static class FrameworkCallbackParameters
{
    public static string NativePath => Required("sdl2-native");

    public static string NativeSha256 => Required("sdl2-native-sha256");

    public static string ExpectedArchitecture => Required("expected-architecture");

    private static string Required(string name)
    {
        if (!TestContext.Parameters.TryGetValue(name, out var values) || values.Count != 1)
        {
            throw new InvalidOperationException($"Pass exactly one --test-parameter {name}=<value>.");
        }

        return values[0];
    }
}
