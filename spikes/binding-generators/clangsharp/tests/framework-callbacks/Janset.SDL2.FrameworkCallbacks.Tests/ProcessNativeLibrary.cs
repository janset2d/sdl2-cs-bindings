using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

/// <summary>
/// Loads the operator's SDL2 file once per process, so every <c>DllImport("SDL2")</c> binds to that module. The module
/// is never freed: the runtime keeps the entry points it bound, and unloading would leave them dangling.
/// </summary>
internal sealed class ProcessNativeLibrary
{
    private const int MaxPathLength = 32768;
    private static readonly Lazy<string> LoadedModulePath = new(LoadOnce);

    private ProcessNativeLibrary(string modulePath, string sha256)
    {
        ModulePath = modulePath;
        Sha256 = sha256;
    }

    public string ModulePath { get; }

    public string Sha256 { get; }

    public static async Task<ProcessNativeLibrary> LoadAsync()
    {
        var modulePath = LoadedModulePath.Value;
        var library = new ProcessNativeLibrary(modulePath, ComputeSha256(await File.ReadAllBytesAsync(modulePath)));
        await TestContext.Current!.Output.StandardOutput.WriteLineAsync(
            $"module={library.ModulePath} sha256={library.Sha256} architecture={RuntimeInformation.ProcessArchitecture}");

        if (!string.Equals(library.ModulePath, FrameworkCallbackParameters.NativePath, StringComparison.Ordinal) ||
            !string.Equals(library.Sha256, FrameworkCallbackParameters.NativeSha256, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"The loaded SDL2 is '{library.ModulePath}' ({library.Sha256}), not the requested " +
                $"'{FrameworkCallbackParameters.NativePath}' ({FrameworkCallbackParameters.NativeSha256}).");
        }

        return library;
    }

    private static string LoadOnce()
    {
        var path = FrameworkCallbackParameters.NativePath;
        var module = LoadLibraryW(path);

        if (module == IntPtr.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Could not load '{path}'.");
        }

        return GetModulePath(module);
    }

    private static unsafe string GetModulePath(IntPtr module)
    {
        var buffer = new char[MaxPathLength];

        fixed (char* fileName = buffer)
        {
            var length = GetModuleFileNameW(module, fileName, MaxPathLength);

            if (length is 0 or >= MaxPathLength)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not read the loaded module path.");
            }

            return new string(fileName, 0, (int)length);
        }
    }

    private static string ComputeSha256(byte[] content)
    {
        using var sha256 = SHA256.Create();
        return string.Concat(sha256.ComputeHash(content).Select(value => value.ToString("x2", CultureInfo.InvariantCulture)));
    }

    [DllImport("kernel32", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern IntPtr LoadLibraryW(string fileName);

    [DllImport("kernel32", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern unsafe uint GetModuleFileNameW(IntPtr module, char* fileName, uint size);
}
