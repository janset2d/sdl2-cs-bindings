using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

/// <summary>Loads the operator's SDL2 file first, so <c>DllImport("SDL2")</c> binds to that module and no other.</summary>
internal sealed class NativeLibraryScope : IDisposable
{
    private const int MaxPathLength = 32768;
    private readonly IntPtr _module;

    private NativeLibraryScope(IntPtr module)
    {
        _module = module;
    }

    public string ModulePath { get; private set; } = string.Empty;

    public string Sha256 { get; private set; } = string.Empty;

    public static async Task<NativeLibraryScope> LoadAsync()
    {
        var path = FrameworkCallbackParameters.NativePath;
        var module = LoadLibraryW(path);

        if (module == IntPtr.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Could not load '{path}'.");
        }

        var scope = new NativeLibraryScope(module);

        try
        {
            scope.ModulePath = GetModulePath(module);
            scope.Sha256 = ComputeSha256(await File.ReadAllBytesAsync(scope.ModulePath));
            await TestContext.Current!.Output.StandardOutput.WriteLineAsync(
                $"module={scope.ModulePath} sha256={scope.Sha256} architecture={RuntimeInformation.ProcessArchitecture}");
            return scope;
        }
        catch
        {
            scope.Dispose();
            throw;
        }
    }

    public void Dispose() => FreeLibrary(_module);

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

    [DllImport("kernel32", ExactSpelling = true, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool FreeLibrary(IntPtr module);
}
