using Build.Host.Processes;
using Build.Targets.ValidateBindingLayouts;
using Build.Tests.Fixtures;
using Cake.Core;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.ValidateBindingLayouts;

public sealed class ValidateBindingLayoutsTaskTests
{
    [Test]
    [Arguments("win-x64", "x64", new[] { "netstandard2.0", "net472", "net10.0", "net11.0" })]
    [Arguments("win-arm64", "arm64", new[] { "netstandard2.0", "net472", "net10.0", "net11.0" })]
    [Arguments("win-x86", "x86", new[] { "netstandard2.0", "net472", "net10.0", "net11.0" })]
    [Arguments("linux-arm64", "arm64", new[] { "netstandard2.0", "net10.0", "net11.0" })]
    [Arguments("osx-x64", "x64", new[] { "netstandard2.0", "net10.0", "net11.0" })]
    public async Task RunAsync_Should_Compare_Every_Runnable_Asset(string rid, string architecture, string[] frameworks)
    {
        var world = LayoutValidationData.World(rid);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(world.ProcessInvocations[1].Arguments).IsEqualTo(
            $"build \"C:/repo/tests/layout-proof/LayoutAssets.proj\" --runtime {rid} --configuration Release " +
            $"/property:LayoutAssets={string.Join('+', frameworks)} /property:LayoutRoot=C:/repo/artifacts/binding-layout-build/{rid} " +
            "/property:UseSharedCompilation=false");
        await Assert.That(world.ProcessInvocations.Skip(2).Select(invocation => invocation.Arguments))
            .IsEquivalentTo(frameworks.Select(framework => LayoutValidationData.Invocation(rid, framework, architecture)), CollectionOrdering.Matching);
    }

    [Test]
    public async Task RunAsync_Should_Pass_The_Resolved_Runtime_Environment_To_Each_Comparison()
    {
        var world = LayoutValidationData.World("win-x86");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsNull();

        foreach (var invocation in world.ProcessInvocations.Skip(1))
        {
            await Assert.That(invocation.EnvironmentVariables["DOTNET_ROOT_X86"]).IsEqualTo("C:/x86");
        }
    }

    [Test]
    public async Task RunAsync_Should_Require_The_Receipt_Before_Running_Anything()
    {
        var world = FakeCakeWorld.CreateWindows().WithRid("win-x64");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .IsEqualTo("ValidateBindingLayouts found no native layout receipt for 'win-x64'. Run --target NativeSmoke --rid win-x64 first.");
        await Assert.That(world.ProcessInvocations).IsEmpty();
    }

    [Test]
    public async Task RunAsync_Should_Run_The_Remaining_Assets_And_Name_Each_Failure()
    {
        var world = LayoutValidationData.World("win-x64");

        foreach (var framework in new[] { "net472", "net11.0" })
        {
            world.WithProcessResult("dotnet.exe", LayoutValidationData.Invocation("win-x64", framework, "x64"), exitCode: 2, stdOut: string.Empty);
        }

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo(
            "win-x64 net472: the layout comparison exited with code 2.\nwin-x64 net11.0: the layout comparison exited with code 2.");
        await Assert.That(world.ProcessInvocations.Count).IsEqualTo(6);
    }

    [Test]
    public async Task RunAsync_Should_Not_Accept_An_Earlier_Result_When_A_Comparison_Writes_None()
    {
        var world = LayoutValidationData.World("win-x64", silent: "net10.0").WithTextFile("artifacts/binding-layout/win-x64/net10.0.json", "{}");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .IsEqualTo("win-x64 net10.0: the layout comparison wrote no result to artifacts/binding-layout/win-x64/net10.0.json.");
        await Assert.That(world.FileExists("artifacts/binding-layout/win-x64/net10.0.json")).IsFalse();
    }

    [Test]
    public async Task RunAsync_Should_Reject_The_Host_Asset_In_The_Standard_Result()
    {
        var world = LayoutValidationData.World("win-x64", standardAsset: "net11.0");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo("win-x64 netstandard2.0: the layout result identifies net11.0.");
    }

    private static TargetTestHost<ValidateBindingLayoutsTask> CreateHost(FakeCakeWorld world)
    {
        var environment = Substitute.For<IDotNetRuntimeEnvironment>();
        environment
            .ResolveAsync("win-x86", Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>(StringComparer.Ordinal) { ["DOTNET_ROOT_X86"] = "C:/x86" });
        environment
            .ResolveAsync(Arg.Is<string>(rid => rid != "win-x86"), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>(StringComparer.Ordinal));
        return new TargetTestHost<ValidateBindingLayoutsTask>(world).WithServices(services => services.AddSingleton(environment));
    }
}
