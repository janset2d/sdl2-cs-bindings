namespace Build.Tools.Vcpkg;

internal static class VcpkgPackageKey
{
    public static string Create(string packageName, string triplet)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageName);
        ArgumentException.ThrowIfNullOrWhiteSpace(triplet);

        return $"{packageName}:{triplet}";
    }

    public static bool IsValid(string? key) => key?.Split(':') is [var port, var triplet] && IsComponent(port) && IsComponent(triplet);

    private static bool IsComponent(string value) =>
        value.Length > 0 && value.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-');
}
