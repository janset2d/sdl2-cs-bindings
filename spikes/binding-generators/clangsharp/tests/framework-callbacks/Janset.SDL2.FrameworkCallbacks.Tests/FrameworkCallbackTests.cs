using System.Runtime.InteropServices;
using System.Text;
using static Janset.SDL2.FrameworkCallbacks.FrameworkCallbackNative;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

public sealed class FrameworkCallbackTests
{
    private const string LogOutputKey = "SDL.LogOutput";
    private const string StructPointerRejection =
        "Cannot marshal 'parameter #1': Pointers cannot reference marshaled structures.  Use ByRef instead.";

    private const string Memory = "Hello World!";
    private const int SeekSet = 0;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int CompareCallback(IntPtr left, IntPtr right);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void LogOutputCallback(IntPtr userdata, int category, int priority, IntPtr message);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate long SizeCallback(IntPtr context);

    [Test]
    public async Task ProcessArchitecture_Should_Match_The_Requested_Architecture()
    {
        var expected = FrameworkCallbackParameters.ExpectedArchitecture.ToUpperInvariant();

        await Assert.That(RuntimeInformation.ProcessArchitecture.ToString()).IsEqualTo(expected);
    }

    [Test]
    public async Task NativeLibrary_Should_Load_The_Requested_File_With_Its_Hash()
    {
        using var native = await NativeLibraryScope.LoadAsync();

        await Assert.That(native.ModulePath).IsEqualTo(FrameworkCallbackParameters.NativePath);
        await Assert.That(native.Sha256).IsEqualTo(FrameworkCallbackParameters.NativeSha256);
    }

    [Test]
    public async Task SdlQsort_Should_Sort_Through_A_Typed_Cdecl_Comparer()
    {
        using var native = await NativeLibraryScope.LoadAsync();
        int[] values = [5, 3, 9, 1, 7];

        Sort(values);

        await Assert.That(string.Join(",", values)).IsEqualTo("1,3,5,7,9");
    }

    [Test]
    [NotInParallel(LogOutputKey)]
    public async Task SdlLogGetOutputFunction_Should_Return_The_Registered_Callback_Through_Its_Slot()
    {
        using var native = await NativeLibraryScope.LoadAsync();
        string? observed = null;
        LogOutputCallback log = (userdata, category, priority, message) =>
            observed = FormattableString.Invariant($"{(long)userdata}:{category}:{priority}:{Marshal.PtrToStringAnsi(message)}");
        var registered = Marshal.GetFunctionPointerForDelegate(log);
        var (originalCallback, originalUserdata) = GetLogOutput();
        var (slotCallback, slotUserdata) = (IntPtr.Zero, IntPtr.Zero);

        try
        {
            SetLogOutput(registered, new IntPtr(42));
            (slotCallback, slotUserdata) = GetLogOutput();
            CallLogOutput(slotCallback, slotUserdata);
        }
        finally
        {
            SetLogOutput(originalCallback, originalUserdata);
            GC.KeepAlive(log);
        }

        await Assert.That(slotCallback).IsEqualTo(registered);
        await Assert.That(slotUserdata).IsEqualTo(new IntPtr(42));
        await Assert.That(observed).IsEqualTo("42:1:3:hi");
    }

    [Test]
    [NotInParallel(LogOutputKey)]
    public async Task SdlLogSetOutputFunction_Should_Release_The_Callback_When_The_Original_Is_Restored()
    {
        using var native = await NativeLibraryScope.LoadAsync();
        LogOutputCallback log = static (_, _, _, _) => { };
        var (originalCallback, originalUserdata) = GetLogOutput();

        SetLogOutput(Marshal.GetFunctionPointerForDelegate(log), new IntPtr(42));
        SetLogOutput(originalCallback, originalUserdata);
        var (restoredCallback, restoredUserdata) = GetLogOutput();
        GC.KeepAlive(log);

        await Assert.That(restoredCallback).IsEqualTo(originalCallback);
        await Assert.That(restoredUserdata).IsEqualTo(originalUserdata);
    }

    [Test]
    public async Task SdlRWFromMem_Should_Read_Through_Forwarded_Typed_Imports()
    {
        using var native = await NativeLibraryScope.LoadAsync();

        var (size, seek, read, text, close) = ReadThroughForwardedImports();

        await Assert.That(size).IsEqualTo(12L);
        await Assert.That(seek).IsEqualTo(6L);
        await Assert.That(read).IsEqualTo((nuint)5);
        await Assert.That(text).IsEqualTo("World");
        await Assert.That(close).IsEqualTo(0);
    }

    [Test]
    public async Task SdlRWsize_Should_Call_A_Managed_Callback_Stored_In_A_Typed_Field()
    {
        using var native = await NativeLibraryScope.LoadAsync();

        await Assert.That(CallManagedSizeField()).IsEqualTo(4242L);
    }

    [Test]
    public async Task DirectStructPointerImport_Should_Be_Rejected_By_The_Framework_Marshaller()
    {
        using var native = await NativeLibraryScope.LoadAsync();

        await Assert.That(CallDirectStructPointerImport)
            .ThrowsExactly<MarshalDirectiveException>()
            .WithMessage(StructPointerRejection, StringComparison.Ordinal);
    }

    private static unsafe void Sort(int[] values)
    {
        CompareCallback compare = static (left, right) => Marshal.ReadInt32(left).CompareTo(Marshal.ReadInt32(right));
        var pointer = (delegate* unmanaged[Cdecl]<void*, void*, int>)Marshal.GetFunctionPointerForDelegate(compare);

        fixed (int* first = values)
        {
            SDL_qsort(first, (nuint)values.Length, sizeof(int), pointer);
        }

        GC.KeepAlive(compare);
    }

    private static unsafe (IntPtr Callback, IntPtr Userdata) GetLogOutput()
    {
        delegate* unmanaged[Cdecl]<void*, int, int, byte*, void> callback;
        void* userdata;
        SDL_LogGetOutputFunction(&callback, &userdata);
        return ((IntPtr)callback, (IntPtr)userdata);
    }

    private static unsafe void SetLogOutput(IntPtr callback, IntPtr userdata) =>
        SDL_LogSetOutputFunction((delegate* unmanaged[Cdecl]<void*, int, int, byte*, void>)callback, (void*)userdata);

    private static unsafe void CallLogOutput(IntPtr callback, IntPtr userdata)
    {
        fixed (byte* message = "hi"u8)
        {
            ((delegate* unmanaged[Cdecl]<void*, int, int, byte*, void>)callback)((void*)userdata, 1, 3, message);
        }
    }

    private static unsafe (long Size, long Seek, nuint Read, string Text, int Close) ReadThroughForwardedImports()
    {
        var memory = Encoding.ASCII.GetBytes(Memory);
        var buffer = new byte[5];

        fixed (byte* source = memory)
        fixed (byte* target = buffer)
        {
            var rw = OpenMemory(source, memory.Length);
            var size = SDL_RWsize(rw);
            var seek = SDL_RWseek(rw, 6, SeekSet);
            var read = SDL_RWread(rw, target, 1, (nuint)buffer.Length);
            var close = SDL_RWclose(rw);
            return (size, seek, read, Encoding.ASCII.GetString(buffer), close);
        }
    }

    private static unsafe long CallManagedSizeField()
    {
        SizeCallback size = static _ => 4242;
        var rw = SDL_AllocRW();

        if (rw is null)
        {
            throw new InvalidOperationException("SDL_AllocRW returned null.");
        }

        try
        {
            rw->size = (delegate* unmanaged[Cdecl]<FrameworkRWops*, long>)Marshal.GetFunctionPointerForDelegate(size);
            return SDL_RWsize(rw);
        }
        finally
        {
            SDL_FreeRW(rw);
            GC.KeepAlive(size);
        }
    }

    private static unsafe long CallDirectStructPointerImport() => CallOnMemory(&SizeThroughDirectImport);

    private static unsafe long SizeThroughDirectImport(FrameworkRWops* rw) => SDL_RWsizeDirect(rw);

    private static unsafe long CallOnMemory(delegate*<FrameworkRWops*, long> call)
    {
        var memory = Encoding.ASCII.GetBytes(Memory);

        fixed (byte* source = memory)
        {
            var rw = OpenMemory(source, memory.Length);

            try
            {
                return call(rw);
            }
            finally
            {
                _ = SDL_RWclose(rw);
            }
        }
    }

    private static unsafe FrameworkRWops* OpenMemory(byte* source, int length)
    {
        var rw = SDL_RWFromMem(source, length);
        return rw is not null ? rw : throw new InvalidOperationException("SDL_RWFromMem returned null.");
    }
}
