using System.Globalization;
using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using SDL2;
using static SDL2.SDL;
using static SDL2.SDL_WindowFlags;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.HeaderCoverage)]
[Category(AbiCategories.CapabilityGated)]
[Category(AbiCategories.SdlVideo)]
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class GraphicsHandleAbiTests
{
    private const ulong Before = 0xABCDEF01_23456789;
    private const ulong After = 0x98765432_10FEDCBA;

    [Test]
    public async Task GlContext_Should_Make_Current_And_Detach()
    {
        var result = WithGraphicsWindow(SDL_WINDOW_OPENGL, window =>
        {
            SDL_GLContext context = SDL_GL_CreateContext(window);

            try
            {
                int madeCurrent = SDL_GL_MakeCurrent(window, context);
                var current = SDL_GL_GetCurrentContext();
                int detached = SDL_GL_MakeCurrent(window, SDL_GLContext.Null);
                return (context, madeCurrent, current, detached, AfterDetach: SDL_GL_GetCurrentContext());
            }
            finally
            {
                SDL_GL_DeleteContext(context);
            }
        });
        await Assert.That(result.context.IsNotNull).IsTrue();
        await Assert.That(result.madeCurrent).IsEqualTo(0);
        await Assert.That(result.current).IsEqualTo(result.context);
        await Assert.That((SDL_GLContext)(nint)result.context).IsEqualTo(result.context);
        await Assert.That(result.detached).IsEqualTo(0);
        await Assert.That(result.AfterDetach).IsEqualTo(SDL_GLContext.Null);
    }

    [Test]
    public async Task MetalView_Should_Return_A_Separate_Layer()
    {
        var result = WithGraphicsWindow(SDL_WINDOW_METAL, window =>
        {
            SDL_MetalView view = SDL_Metal_CreateView(window);

            try
            {
                return (View: view, Layer: SDL_Metal_GetLayer(view));
            }
            finally
            {
                SDL_Metal_DestroyView(view);
            }
        });
        await Assert.That(result.View.IsNotNull).IsTrue();
        await Assert.That(result.Layer).IsNotEqualTo(0);
        await Assert.That(result.Layer).IsNotEqualTo((nint)result.View);
        await Assert.That((SDL_MetalView)(nint)result.View).IsEqualTo(result.View);
    }

    [Test]
    public async Task VulkanSurface_Should_Write_Within_The_Guarded_Output()
    {
        var result = WithGraphicsWindow(SDL_WINDOW_VULKAN, CreateVulkanSurface);
        await Assert.That(result.Created).IsEqualTo(SDL_bool.SDL_TRUE);
        await Assert.That(result.Surface).IsNotEqualTo(0UL);
        await Assert.That(result.BeforeWord).IsEqualTo(Before);
        await Assert.That(result.AfterWord).IsEqualTo(After);
    }

    private static unsafe T WithGraphicsWindow<T>(SDL_WindowFlags flags, Func<SDL_Window, T> test)
    {
        Skip.When(flags == SDL_WINDOW_METAL && !OperatingSystem.IsMacOS(), "Metal requires macOS.");
        Skip.Unless(SDL_InitSubSystem(SDL_INIT_VIDEO) == 0, $"SDL video is unavailable: {SdlError.Current}");

        try
        {
            var window = SDL_CreateWindow(null, 0, 0, 64, 64, flags | SDL_WINDOW_HIDDEN);
            Skip.Unless(window.IsNotNull, $"SDL video cannot create a {flags} window: {SdlError.Current}");

            try
            {
                return test(window);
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

    private static unsafe (SDL_bool Created, ulong BeforeWord, ulong Surface, ulong AfterWord) CreateVulkanSurface(SDL_Window window)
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
        Skip.Unless(status is not -9, "The Vulkan loader has no compatible driver.");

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

            return (created, words[0], words[1], words[2]);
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
