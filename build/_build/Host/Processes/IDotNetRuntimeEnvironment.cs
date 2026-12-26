namespace Build.Host.Processes;

/// <summary>
/// Resolves the environment overrides a child <c>dotnet test</c> needs when the process
/// architecture differs from the host's default .NET installation.
/// </summary>
/// <remarks>
/// GitHub's Windows runners ship x64 .NET on <c>PATH</c>, but a 32-bit apphost resolves its own
/// runtime via <c>DOTNET_ROOT_X86</c> / <c>DOTNET_ROOT(x86)</c>. When those are absent, the
/// x86 executable falls back to the x64 hostfxr and dies with
/// <c>0x800700C1 (BAD_EXE_FORMAT)</c>. Callers merge the returned delta into the child process
/// only; the Cake host keeps its own <c>PATH</c> and <c>DOTNET_ROOT</c>.
/// </remarks>
public interface IDotNetRuntimeEnvironment
{
    /// <summary>
    /// Returns the environment-variable delta required for child <c>dotnet</c> invocations
    /// targeting <paramref name="rid"/> and the executable <paramref name="targetFrameworks"/>.
    /// Every RID except <c>win-x86</c> returns an empty dictionary. <c>win-x86</c> on a non-Windows
    /// host throws <see cref="PlatformNotSupportedException"/>.
    /// </summary>
    public Task<IReadOnlyDictionary<string, string>> ResolveAsync(
        string rid,
        IReadOnlyList<string> targetFrameworks,
        CancellationToken ct = default);
}
