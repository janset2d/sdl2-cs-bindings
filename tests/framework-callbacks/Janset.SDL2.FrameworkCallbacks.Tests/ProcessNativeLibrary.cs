using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

/// <summary>
/// Loads the operator's SDL2 file once per process, so every <c>DllImport("SDL2")</c> binds to that module. The module
/// is never freed: the runtime keeps the entry points it bound, and unloading would leave them dangling.
/// </summary>
internal static class ProcessNativeLibrary
{
    private const int MaxPathLength = 32768;
    private static readonly Lazy<string> LoadedModulePath = new(LoadOnce);

    public static async Task LoadAsync()
    {
        var architecture = RuntimeInformation.ProcessArchitecture.ToString();

        if (!string.Equals(architecture, FrameworkCallbackParameters.ExpectedArchitecture, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"This process is {architecture}, not the requested {FrameworkCallbackParameters.ExpectedArchitecture}.");
        }

        var modulePath = LoadedModulePath.Value;
        var sha256 = ComputeSha256(await File.ReadAllBytesAsync(modulePath));
        await TestContext.Current!.Output.StandardOutput.WriteLineAsync($"module={modulePath} sha256={sha256} architecture={architecture}");

        if (!string.Equals(modulePath, FrameworkCallbackParameters.NativePath, StringComparison.Ordinal) ||
            !string.Equals(sha256, FrameworkCallbackParameters.NativeSha256, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"The loaded SDL2 is '{modulePath}' ({sha256}), not the requested " +
                $"'{FrameworkCallbackParameters.NativePath}' ({FrameworkCallbackParameters.NativeSha256}).");
        }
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
