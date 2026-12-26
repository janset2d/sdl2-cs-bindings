using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using SDL2;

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
        var result = await RunAsync(nameof(GlContext_Should_Make_Current_And_Detach), static values => (
            context: new SDL_GLContext(checked((nint)values.GetProperty("Context").GetInt64())),
            initialDetach: values.GetProperty("InitialDetach").GetInt32(),
            beforeBind: new SDL_GLContext(checked((nint)values.GetProperty("BeforeBind").GetInt64())),
            madeCurrent: values.GetProperty("MadeCurrent").GetInt32(),
            current: new SDL_GLContext(checked((nint)values.GetProperty("Current").GetInt64())),
            detached: values.GetProperty("Detached").GetInt32(),
            AfterDetach: new SDL_GLContext(checked((nint)values.GetProperty("AfterDetach").GetInt64()))));

        await Assert.That(result.context.IsNotNull).IsTrue();
        await Assert.That(result.initialDetach).IsEqualTo(0);
        await Assert.That(result.beforeBind).IsEqualTo(SDL_GLContext.Null);
        await Assert.That(result.madeCurrent).IsEqualTo(0);
        await Assert.That(result.current).IsEqualTo(result.context);
        await Assert.That((SDL_GLContext)(nint)result.context).IsEqualTo(result.context);
        await Assert.That(result.detached).IsEqualTo(0);
        await Assert.That(result.AfterDetach).IsEqualTo(SDL_GLContext.Null);
    }

    [Test]
    [Arguments(SDL_WindowFlags.SDL_WINDOW_OPENGL, "Out of memory", "SDL setup for SDL_WINDOW_OPENGL failed: Out of memory")]
    [Arguments(SDL_WindowFlags.SDL_WINDOW_OPENGL, "Conflicting window flags specified",
        "SDL setup for SDL_WINDOW_OPENGL failed: Conflicting window flags specified")]
    [Arguments(SDL_WindowFlags.SDL_WINDOW_OPENGL, "Failed loading libGL.so.1: Cannot allocate memory",
        "SDL setup for SDL_WINDOW_OPENGL failed: Failed loading libGL.so.1: Cannot allocate memory")]
    [Arguments(SDL_WindowFlags.SDL_WINDOW_VULKAN,
        "Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_OUT_OF_HOST_MEMORY(-1)",
        "SDL setup for SDL_WINDOW_VULKAN failed: Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_OUT_OF_HOST_MEMORY(-1)")]
    [Arguments(SDL_WindowFlags.SDL_WINDOW_OPENGL, "Installed Vulkan doesn't implement the VK_KHR_surface extension",
        "SDL setup for SDL_WINDOW_OPENGL failed: Installed Vulkan doesn't implement the VK_KHR_surface extension")]
    public async Task GraphicsSetup_Should_Fail_Unexpected_Sdl_Errors(SDL_WindowFlags flags, string error, string diagnostic)
    {
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => Task.FromResult(GraphicsLifecycle.CheckGraphicsCapability(flags, error, "dummy")));
        await Assert.That(failure?.Message).IsEqualTo(diagnostic);
    }

    [Test]
    [Arguments("No available video device", null, "No available video device")]
    [Arguments("Failed to load Vulkan Portability library", null, "Failed to load Vulkan Portability library")]
    [Arguments("Vulkan support is either not configured in SDL or not available in current SDL video driver (dummy) or platform", "dummy",
        "SDL_VIDEODRIVER=dummy: Vulkan support is either not configured in SDL or not available in current SDL video driver (dummy) or platform")]
    [Arguments("You probably don't have a working Vulkan driver installed. " +
        "Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_INCOMPATIBLE_DRIVER(-9)", "windows",
        "SDL_VIDEODRIVER=windows: You probably don't have a working Vulkan driver installed. " +
        "Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_INCOMPATIBLE_DRIVER(-9)")]
    [Arguments("Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_INCOMPATIBLE_DRIVER(-9)", "windows",
        "SDL_VIDEODRIVER=windows: Getting Vulkan extensions failed: vkEnumerateInstanceExtensionProperties returned VK_ERROR_INCOMPATIBLE_DRIVER(-9)")]
    [Arguments("Installed Vulkan doesn't implement the VK_KHR_surface extension", "x11",
        "SDL_VIDEODRIVER=x11: Installed Vulkan doesn't implement the VK_KHR_surface extension")]
    [Arguments("Installed Vulkan doesn't implement the VK_KHR_wayland_surfaceextension", "wayland",
        "SDL_VIDEODRIVER=wayland: Installed Vulkan doesn't implement the VK_KHR_wayland_surfaceextension")]
    [Arguments("Installed Vulkan Portability library doesn't implement the VK_EXT_metal_surface or VK_MVK_macos_surface extensions", null,
        "Installed Vulkan Portability library doesn't implement the VK_EXT_metal_surface or VK_MVK_macos_surface extensions")]
    [Arguments("Couldn't find matching GLX visual", "x11", "SDL_VIDEODRIVER=x11: Couldn't find matching GLX visual")]
    public async Task GraphicsSetup_Should_Explain_Known_Capability_Absences(string error, string? driver, string reason)
    {
        string? result = null;
        await Assert.That(() =>
        {
            result = GraphicsLifecycle.CheckGraphicsCapability(SDL_WindowFlags.SDL_WINDOW_VULKAN, error, driver);
        })
            .ThrowsNothing();
        await Assert.That(result).IsEqualTo(reason);
    }

    [Test]
    public async Task VulkanInstance_Should_Attribute_An_Incompatible_Driver_Skip()
    {
        var reason = GraphicsLifecycle.CheckVulkanInstance(-9, 0, "windows");
        await Assert.That(reason).IsEqualTo("SDL_VIDEODRIVER=windows: The Vulkan loader has no compatible driver.");
    }

    [Test]
    public async Task WindowsEntryThread_Should_Refuse_A_Tied_Earliest_Start_Time()
    {
        var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Task.FromResult(GraphicsLifecycle.FirstWindowsThreadId([(10, start.AddSeconds(1)), (42, start), (24, start)])));
        await Assert.That(failure?.Message).IsEqualTo("Windows threads 42 and 24 share the earliest start time 2025-01-01T00:00:00.0000000Z.");
    }

    [Test]
    public async Task MetalView_Should_Return_A_Separate_Layer()
    {
        var result = await RunAsync(nameof(MetalView_Should_Return_A_Separate_Layer), static values => (
            View: new SDL_MetalView(checked((nint)values.GetProperty("View").GetInt64())),
            Layer: checked((nint)values.GetProperty("Layer").GetInt64())));

        await Assert.That(result.View.IsNotNull).IsTrue();
        await Assert.That(result.Layer).IsNotEqualTo(0);
        await Assert.That(result.Layer).IsNotEqualTo((nint)result.View);
        await Assert.That((SDL_MetalView)(nint)result.View).IsEqualTo(result.View);
    }

    [Test]
    public async Task VulkanSurface_Should_Write_Within_The_Guarded_Output()
    {
        var result = await RunAsync(nameof(VulkanSurface_Should_Write_Within_The_Guarded_Output), static values => (
            Created: (SDL_bool)values.GetProperty("Created").GetBoolean(),
            BeforeWord: values.GetProperty("BeforeWord").GetUInt64(),
            Surface: values.GetProperty("Surface").GetUInt64(),
            AfterWord: values.GetProperty("AfterWord").GetUInt64()));

        await Assert.That(result.Created).IsEqualTo(SDL_bool.SDL_TRUE);
        await Assert.That(result.Surface).IsNotEqualTo(0UL);
        await Assert.That(result.BeforeWord).IsEqualTo(Before);
        await Assert.That(result.AfterWord).IsEqualTo(After);
    }

    private static async Task<T> RunAsync<T>(string name, Func<JsonElement, T> readValues)
    {
        var assemblyPath = typeof(GraphicsHandleAbiTests).Assembly.Location;
        using var parent = Process.GetCurrentProcess();
        var executable = parent.MainModule?.FileName ?? throw new InvalidOperationException("Cannot determine the test executable.");
        var arguments = string.Equals(Path.GetFileNameWithoutExtension(executable), "dotnet", StringComparison.OrdinalIgnoreCase)
            ? $"\"{assemblyPath}\" "
            : string.Empty;
        var startInfo = new ProcessStartInfo(executable, arguments + GraphicsCaseStartup.CasePrefix + name)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var (stdout, stderr, exitCode) = await ReadChildAsync(startInfo, name, deadline.Token);
        var testOutput = TestContext.Current!.Output;
        testOutput.WriteError(stderr);

        if (exitCode != 0)
        {
            throw new InvalidOperationException($"{name} exited with code {exitCode.ToString(CultureInfo.InvariantCulture)}. Standard error: {stderr}");
        }

        try
        {
            using var report = JsonDocument.Parse(stdout);
            var root = report.RootElement;
            var threadId = root.GetProperty("ThreadId").GetInt32();
            var isEntryThread = root.GetProperty("IsEntryThread").GetBoolean();
            var osThreadId = root.GetProperty("OsThreadId").GetUInt64();
            var firstThread = root.GetProperty("FirstThreadId");
            var platformLoaded = root.GetProperty("TestPlatformLoaded").GetBoolean();
            testOutput.WriteLine(
                $"{name}: managed thread {threadId.ToString(CultureInfo.InvariantCulture)}, OS thread {osThreadId.ToString(CultureInfo.InvariantCulture)}, " +
                $"first OS thread {firstThread}, entry thread {isEntryThread}, test platform loaded {platformLoaded}.");
            await Assert.That(threadId).IsGreaterThan(0);
            await Assert.That(isEntryThread).IsTrue();
            await Assert.That(platformLoaded).IsFalse();

            await Assert.That(firstThread.GetUInt64()).IsEqualTo(osThreadId);

            if (root.GetProperty("SkipReason").GetString() is { Length: > 0 } reason)
            {
                Skip.Test(reason);
            }

            return readValues(root.GetProperty("Values"));
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or FormatException or OverflowException or InvalidOperationException)
        {
            throw new InvalidOperationException($"{name} returned an invalid report: {stdout}. Standard error: {stderr}", ex);
        }
    }

    private static async Task<(string Output, string Error, int ExitCode)> ReadChildAsync(
        ProcessStartInfo startInfo, string name, CancellationToken deadline)
    {
        using var child = Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {name}.");
        using var output = child.StandardOutput;
        using var error = child.StandardError;
        var stdout = new StringBuilder();
        var stderr = new StringBuilder();

        try
        {
            await Task.WhenAll(child.WaitForExitAsync(deadline), ReadAsync(output, stdout, deadline), ReadAsync(error, stderr, deadline));
        }
        catch (OperationCanceledException ex) when (deadline.IsCancellationRequested)
        {
            Exception failure = ex;

            try
            {
                child.Kill();
                // The deadline has passed, and the test still owns the process until it is gone.
                await child.WaitForExitAsync(CancellationToken.None);
            }
            catch (Exception killError) when (killError is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                failure = new AggregateException(ex, killError);
            }

            throw new InvalidOperationException($"{name} timed out. Standard error: {stderr}", failure);
        }

        return (stdout.ToString(), stderr.ToString(), child.ExitCode);

        static async Task ReadAsync(TextReader reader, StringBuilder buffer, CancellationToken cancellationToken)
        {
            var chunk = new char[1024];
            int count;

            while ((count = await reader.ReadAsync(chunk.AsMemory(), cancellationToken)) != 0)
            {
                buffer.Append(chunk, 0, count);
            }
        }
    }
}
