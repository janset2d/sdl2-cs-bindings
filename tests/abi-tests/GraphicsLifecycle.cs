using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using static Janset.SDL2.SDL;
using static Janset.SDL2.SDL_WindowFlags;

namespace Janset.SDL2.AbiTests;

internal static class GraphicsLifecycle
{
    private const ulong Before = 0xABCDEF01_23456789;
    private const ulong After = 0x98765432_10FEDCBA;
    internal const string WindowTitle = "Janset window";

    public static object? Run(string name, bool testPlatformLoaded)
    {
        var driver = Environment.GetEnvironmentVariable("SDL_VIDEODRIVER");
        var (flags, run) = name switch
        {
            nameof(GraphicsHandleAbiTests.GlContext_Should_Make_Current_And_Detach) => (SDL_WINDOW_OPENGL, (Func<SDL_Window, (object? Values, string? SkipReason)>)CreateGlContext),
            nameof(GraphicsHandleAbiTests.MetalView_Should_Return_A_Separate_Layer) => (SDL_WINDOW_METAL, CreateMetalView),
            nameof(GraphicsHandleAbiTests.WindowInfo_Should_Give_The_Handle_Of_The_Window) => (default, AdoptByHandle),
            nameof(GraphicsHandleAbiTests.VulkanSurface_Should_Write_Within_The_Guarded_Output) => (SDL_WINDOW_VULKAN, window => CreateVulkanSurface(window, driver)),
            _ => default,
        };

        if (run is null)
        {
            return null;
        }

        var threadId = Environment.CurrentManagedThreadId;
        var (osThreadId, firstThreadId) = ReadEntryThread();
        var isEntryThread = osThreadId == firstThreadId;

        if (!isEntryThread)
        {
            throw new InvalidOperationException("Graphics cases must run on the process's first thread.");
        }

        var (values, skipReason) = WithGraphicsWindow(flags, driver, run);
        return new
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

        // On Linux the thread-group leader has the process ID as its thread ID. The number is the kernel's gettid; glibc
        // has a function of that name only since 2.30.
        using var process = Process.GetCurrentProcess();
        return ((ulong)LinuxSystemCall(RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? 178 : 186), (ulong)process.Id);
    }

    [SupportedOSPlatform("windows")]
    private static ulong FirstWindowsThreadId()
    {
        using var process = Process.GetCurrentProcess();
        return FirstWindowsThreadId(process.Threads.Cast<ProcessThread>().Select(thread => (thread.Id, thread.StartTime)));
    }

    internal static ulong FirstWindowsThreadId(IEnumerable<(int Id, DateTime StartTime)> threads)
    {
        var earliest = threads.OrderBy(thread => thread.StartTime).Take(2).ToArray();

        if (earliest is [var first, var second] && first.StartTime == second.StartTime)
        {
            var time = first.StartTime.ToString("O", CultureInfo.InvariantCulture);
            throw new InvalidOperationException($"Windows threads {first.Id.ToString(CultureInfo.InvariantCulture)} and " +
                $"{second.Id.ToString(CultureInfo.InvariantCulture)} share the earliest start time {time}.");
        }

        return (ulong)earliest[0].Id;
    }

    [DllImport("libc", EntryPoint = "pthread_main_np", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int PthreadMain();

    [DllImport("libc", EntryPoint = "syscall", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern nint LinuxSystemCall(nint number);

    private static (object? Values, string? SkipReason) CreateGlContext(SDL_Window window)
    {
        SDL_GLContext context = SDL_GL_CreateContext(window);

        try
        {
            int initialDetach = SDL_GL_MakeCurrent(window, SDL_GLContext.Null);
            var beforeBind = SDL_GL_GetCurrentContext();
            int madeCurrent = SDL_GL_MakeCurrent(window, context);
            var current = SDL_GL_GetCurrentContext();
            int detached = SDL_GL_MakeCurrent(window, SDL_GLContext.Null);
            return (new
            {
                Context = (long)context.Value,
                InitialDetach = initialDetach,
                BeforeBind = (long)beforeBind.Value,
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

    /// <summary>SDL knows nothing of a window that it gets by its handle, so it asks the system for the title.</summary>
    private static (object? Values, string? SkipReason) AdoptByHandle(SDL_Window window)
    {
        var driver = SDL_GetCurrentVideoDriver();
        SDL_SetWindowTitle(window, WindowTitle);
        var isKnown = SDL_GetWindowWMInfo(window, out var info);
        (SDL_SYSWM_TYPE System, nint Handle)? expected = driver switch
        {
            "windows" => (SDL_SYSWM_TYPE.SDL_SYSWM_WINDOWS, info.info.win.window),
            "x11" => (SDL_SYSWM_TYPE.SDL_SYSWM_X11, (nint)info.info.x11.window),
            "cocoa" => (SDL_SYSWM_TYPE.SDL_SYSWM_COCOA, info.info.cocoa.window),
            _ => null,
        };

        if (expected is not var (system, handle))
        {
            return (null, $"The video driver '{driver}' takes no window from outside.");
        }

        if (!isKnown || info.subsystem != system)
        {
            throw new InvalidOperationException($"The video driver '{driver}' gave {info.subsystem}: {SdlError.Current}");
        }

        var adopted = SDL_CreateWindowFrom(handle);

        if (adopted.IsNull)
        {
            throw new InvalidOperationException($"SDL did not take the window back: {SdlError.Current}");
        }

        var title = SDL_GetWindowTitle(adopted);

        // The window of the system stays. On Windows and macOS the first one gets no events after this; it is destroyed next.
        SDL_DestroyWindow(adopted);
        return (new { Title = title }, null);
    }

    private static unsafe (object? Values, string? SkipReason) WithGraphicsWindow(
        SDL_WindowFlags flags, string? driver, Func<SDL_Window, (object? Values, string? SkipReason)> run)
    {
        if (CheckGraphicsCapability(flags, null, driver) is { } unsupported)
        {
            return (null, unsupported);
        }

        if (SDL_InitSubSystem(SDL_INIT_VIDEO) != 0)
        {
            return (null, CheckGraphicsCapability(flags, SdlError.Current, driver));
        }

        Console.Error.WriteLine($"Video driver: {SDL_GetCurrentVideoDriver()}");

        try
        {
            var window = SDL_CreateWindowPtr(null, 0, 0, 64, 64, flags | SDL_WINDOW_HIDDEN);

            if (window.IsNull)
            {
                return (null, CheckGraphicsCapability(flags, SdlError.Current, driver));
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

    internal static string? CheckGraphicsCapability(SDL_WindowFlags flags, string? error, string? driver)
    {
        if (error is null)
        {
            return flags == SDL_WINDOW_METAL && !OperatingSystem.IsMacOS() ? "Metal requires macOS." : null;
        }

        const int moduleNotFound = 126;
        var missingLoader = error.StartsWith("Failed loading ", StringComparison.Ordinal)
            && error.TrimEnd('.').EndsWith(OperatingSystem.IsWindows() ? new System.ComponentModel.Win32Exception(moduleNotFound).Message.TrimEnd('.')
                : "No such file or directory", StringComparison.Ordinal);
        const string incompatibleDriver = "Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_INCOMPATIBLE_DRIVER(-9)";
        var incompatibleVulkanDriver = flags == SDL_WINDOW_VULKAN
            && error is incompatibleDriver or "You probably don't have a working Vulkan driver installed. " + incompatibleDriver;
        // SDL omits the space before "extension" for the window-system surface extension.
        var missingVulkanSurface = flags == SDL_WINDOW_VULKAN
            && error.StartsWith("Installed Vulkan ", StringComparison.Ordinal)
            && error.Contains(" doesn't implement the VK_", StringComparison.Ordinal)
            && (error.EndsWith("extension", StringComparison.Ordinal) || error.EndsWith("extensions", StringComparison.Ordinal));

        if (error is "No available video device" or "Failed to load Vulkan Portability library" or "GLX is not supported"
            or "No matching GL pixel format available" or "Couldn't find matching GLX visual" or "Could not load EGL library"
            or "Could not find a valid EGL device to initialize"
            || missingLoader || incompatibleVulkanDriver || missingVulkanSurface
            || error.Contains("support is either not configured in SDL or not available in current SDL video driver (", StringComparison.Ordinal)
            || (error.StartsWith("No dynamic ", StringComparison.Ordinal) && error.Contains(" support in current SDL video driver (", StringComparison.Ordinal))
            || (driver is { Length: > 0 } && string.Equals(error, $"{driver} not available", StringComparison.Ordinal)))
        {
            return DescribeCapabilityAbsence(error, driver);
        }

        throw new InvalidOperationException($"SDL setup for {flags} failed: {error}");
    }

    private static string DescribeCapabilityAbsence(string reason, string? driver)
        => string.IsNullOrEmpty(driver) ? reason : $"SDL_VIDEODRIVER={driver}: {reason}";

    private static unsafe (object? Values, string? SkipReason) CreateVulkanSurface(SDL_Window window, string? driver)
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

        if (CheckVulkanInstance(status, instance, driver) is { } reason)
        {
            return (null, reason);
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

    internal static string? CheckVulkanInstance(int status, nint instance, string? driver)
    {
        if (status == -9)
        {
            return DescribeCapabilityAbsence("The Vulkan loader has no compatible driver.", driver);
        }

        if (status != 0 || instance == 0)
        {
            throw new InvalidOperationException($"vkCreateInstance failed with VkResult {status.ToString(CultureInfo.InvariantCulture)}.");
        }

        return null;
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
