using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using SDL2;
using static SDL2.SDL;
using static SDL2.SDL_WindowFlags;

namespace Janset.SDL2.AbiTests;

internal static class GraphicsLifecycle
{
    private const ulong Before = 0xABCDEF01_23456789;
    private const ulong After = 0x98765432_10FEDCBA;

    public static object? Run(string name, bool testPlatformLoaded)
    {
        var threadId = Environment.CurrentManagedThreadId;
        var (osThreadId, firstThreadId) = ReadEntryThread();
        var isEntryThread = osThreadId == firstThreadId;

        if (!isEntryThread)
        {
            throw new InvalidOperationException("Graphics cases must run on the process's first thread.");
        }

        var (values, skipReason) = name switch
        {
            nameof(GraphicsHandleAbiTests.GlContext_Should_Make_Current_And_Detach) => WithGraphicsWindow(SDL_WINDOW_OPENGL, CreateGlContext),
            nameof(GraphicsHandleAbiTests.MetalView_Should_Return_A_Separate_Layer) => WithGraphicsWindow(SDL_WINDOW_METAL, CreateMetalView),
            nameof(GraphicsHandleAbiTests.VulkanSurface_Should_Write_Within_The_Guarded_Output) => WithGraphicsWindow(SDL_WINDOW_VULKAN, CreateVulkanSurface),
            _ => default,
        };

        return values is null && skipReason is null
            ? null
            : new
            {
                ThreadId = threadId,
                OsThreadId = osThreadId,
                FirstThreadId = firstThreadId,
                IsEntryThread = isEntryThread,
                TestPlatformLoaded = testPlatformLoaded,
                Values = values,
                SkipReason = skipReason,
            };
    }

    private static (ulong Current, ulong? First) ReadEntryThread()
    {
        if (OperatingSystem.IsWindows())
        {
            return (OperatingSystemThreadId.Current, FirstWindowsThreadId());
        }

        if (OperatingSystem.IsMacOS())
        {
            var current = OperatingSystemThreadId.Current;
            return (current, PthreadMain() != 0 ? current : null);
        }

        // On Linux the thread-group leader has the process ID as its thread ID.
        using var process = Process.GetCurrentProcess();
        return ((ulong)LinuxThreadId(), (ulong)process.Id);
    }

    [SupportedOSPlatform("windows")]
    private static ulong FirstWindowsThreadId()
    {
        using var process = Process.GetCurrentProcess();
        return (ulong)process.Threads.Cast<ProcessThread>().OrderBy(thread => thread.StartTime).First().Id;
    }

    [DllImport("libc", EntryPoint = "pthread_main_np", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int PthreadMain();

    [DllImport("libc", EntryPoint = "gettid", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int LinuxThreadId();

    private static (object? Values, string? SkipReason) CreateGlContext(SDL_Window window)
    {
        SDL_GLContext context = SDL_GL_CreateContext(window);

        try
        {
            int madeCurrent = SDL_GL_MakeCurrent(window, context);
            var current = SDL_GL_GetCurrentContext();
            int detached = SDL_GL_MakeCurrent(window, SDL_GLContext.Null);
            return (new
            {
                Context = (long)context.Value,
                MadeCurrent = madeCurrent,
                Current = (long)current.Value,
                Detached = detached,
                AfterDetach = (long)SDL_GL_GetCurrentContext().Value,
            }, null);
        }
        finally
        {
            SDL_GL_DeleteContext(context);
        }
    }

    private static (object? Values, string? SkipReason) CreateMetalView(SDL_Window window)
    {
        SDL_MetalView view = SDL_Metal_CreateView(window);

        try
        {
            return (new { View = (long)view.Value, Layer = (long)SDL_Metal_GetLayer(view) }, null);
        }
        finally
        {
            SDL_Metal_DestroyView(view);
        }
    }

    private static unsafe (object? Values, string? SkipReason) WithGraphicsWindow(
        SDL_WindowFlags flags, Func<SDL_Window, (object? Values, string? SkipReason)> run)
    {
        if (flags == SDL_WINDOW_METAL && !OperatingSystem.IsMacOS())
        {
            return (null, "Metal requires macOS.");
        }

        if (SDL_InitSubSystem(SDL_INIT_VIDEO) != 0)
        {
            return (null, $"SDL video is unavailable: {SdlError.Current}");
        }

        try
        {
            var window = SDL_CreateWindow(null, 0, 0, 64, 64, flags | SDL_WINDOW_HIDDEN);

            if (window.IsNull)
            {
                return (null, $"SDL video cannot create a {flags} window: {SdlError.Current}");
            }

            try
            {
                return run(window);
            }
            finally
            {
                SDL_DestroyWindow(window);
            }
        }
        finally
        {
            SDL_QuitSubSystem(SDL_INIT_VIDEO);
        }
    }

    private static unsafe (object? Values, string? SkipReason) CreateVulkanSurface(SDL_Window window)
    {
        uint* count = stackalloc uint[] { 0 };

        if (!SDL_Vulkan_GetInstanceExtensions(window, count, null) || *count == 0)
        {
            throw new InvalidOperationException($"SDL did not report Vulkan instance extensions: {SdlError.Current}");
        }

        nint* extensionSlots = stackalloc nint[checked((int)*count)];
        var extensions = (byte**)extensionSlots;

        if (!SDL_Vulkan_GetInstanceExtensions(window, count, extensions))
        {
            throw new InvalidOperationException($"SDL did not fill the Vulkan instance extension list: {SdlError.Current}");
        }

        // Vulkan uses stdcall on Windows x86 and the platform ABI elsewhere.
        var getProc = (delegate* unmanaged[Stdcall]<nint, byte*, nint>)SDL_Vulkan_GetVkGetInstanceProcAddr();
        var create = (delegate* unmanaged[Stdcall]<VulkanInstanceCreateInfo*, void*, nint*, int>)VulkanEntryPoint(getProc, 0, "vkCreateInstance");
        var info = new VulkanInstanceCreateInfo { Type = 1, ExtensionCount = *count, Extensions = extensions };
        nint* instanceSlot = stackalloc nint[] { 0 };
        int status = create(&info, null, instanceSlot);
        nint instance = *instanceSlot;

        if (status == -9)
        {
            return (null, "The Vulkan loader has no compatible driver.");
        }

        if (status != 0 || instance == 0)
        {
            throw new InvalidOperationException($"vkCreateInstance failed with VkResult {status.ToString(CultureInfo.InvariantCulture)}.");
        }

        var destroy = (delegate* unmanaged[Stdcall]<nint, void*, void>)VulkanEntryPoint(getProc, instance, "vkDestroyInstance");

        try
        {
            var destroySurface = VulkanEntryPoint(getProc, instance, "vkDestroySurfaceKHR");
            ulong* words = stackalloc ulong[] { Before, 0, After };
            SDL_bool created = SDL_Vulkan_CreateSurface(window, instance, words + 1);

            if (created && words[1] != 0)
            {
                if (sizeof(nint) == 8)
                {
                    ((delegate* unmanaged[Stdcall]<nint, nint, void*, void>)destroySurface)(instance, unchecked((nint)words[1]), null);
                }
                else
                {
                    ((delegate* unmanaged[Stdcall]<nint, ulong, void*, void>)destroySurface)(instance, words[1], null);
                }
            }

            return (new { Created = (bool)created, BeforeWord = words[0], Surface = words[1], AfterWord = words[2] }, null);
        }
        finally
        {
            destroy(instance, null);
        }
    }

    private static unsafe nint VulkanEntryPoint(delegate* unmanaged[Stdcall]<nint, byte*, nint> getProc, nint instance, string name)
    {
        using var symbol = SdlUtf8.Pin(name);
        var address = getProc == null ? 0 : getProc(instance, symbol.Pointer);
        return address != 0 ? address : throw new InvalidOperationException($"The Vulkan loader did not resolve {name}.");
    }

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct VulkanInstanceCreateInfo
    {
        public uint Type;
        public void* Next;
        public uint Flags;
        public void* ApplicationInfo;
        public uint LayerCount;
        public byte** Layers;
        public uint ExtensionCount;
        public byte** Extensions;
    }
}
