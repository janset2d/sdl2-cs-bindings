using System.Diagnostics;
using System.Globalization;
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
            madeCurrent: values.GetProperty("MadeCurrent").GetInt32(),
            current: new SDL_GLContext(checked((nint)values.GetProperty("Current").GetInt64())),
            detached: values.GetProperty("Detached").GetInt32(),
            AfterDetach: new SDL_GLContext(checked((nint)values.GetProperty("AfterDetach").GetInt64()))));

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
            ? $"\"{assemblyPath}\""
            : string.Empty;
        var startInfo = new ProcessStartInfo(executable, arguments)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.EnvironmentVariables[GraphicsCaseStartup.CaseVariable] = name;
        using var child = Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {name}.");
        var output = child.StandardOutput.ReadToEndAsync();
        var error = child.StandardError.ReadToEndAsync();

        var exited = await Task.Run(() => child.WaitForExit(30_000));

        if (!exited && !child.HasExited)
        {
            child.Kill();
        }

        var stderr = await error;
        var stdout = await output;
        var testOutput = TestContext.Current!.Output;
        testOutput.WriteError(stderr);

        if (!exited || child.ExitCode != 0)
        {
            var failure = exited ? $"exited with code {child.ExitCode.ToString(CultureInfo.InvariantCulture)}" : "timed out";
            throw new InvalidOperationException($"{name} {failure}. Standard error: {stderr}");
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
}
