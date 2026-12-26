using Build.Data;
using Build.Data.BindingGeneration;
using Build.Data.Manifest;
using Build.Targets.ConsolidateHarvest;
using Build.Targets.Harvest;
using Build.Targets.NativeSmoke;
using Build.Targets.Package;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PreFlightCheck;
using Build.Targets.PublishStaging;
using Build.Tests.Fixtures;
using Build.Validation;
using Build.Validation.BindingGeneration;
using Microsoft.Extensions.DependencyInjection;

namespace Build.Tests.Unit.CompositionRoot;

/// <summary>
/// Per-feature DI smoke. Each test seeds a <see cref="ServiceCollection"/> with
/// <see cref="FakeCakeWorld"/> Cake primitives and build-host context, invokes a single
/// <c>AddX()</c>, captures the descriptors the target added, builds the provider, and
/// asserts every added service type resolves without throwing.
/// <para>
/// Catches DI graph regressions (missing transitive dependency, mistyped factory closure,
/// wrong lifetime) at CI gate time without requiring full Cake host bootstrapping. Each
/// feature has exactly one smoke; future features add one each per the vertical
/// slice convention.
/// </para>
/// </summary>
public sealed class ServiceCollectionExtensionsSmokeTests
{
    [Test]
    public async Task AddData_Should_Register_Dynapi_Repository()
    {
        var services = new ServiceCollection().AddFakeCakeWorld(FakeCakeWorld.CreateWindows());
        services.AddData();
        using var provider = services.BuildServiceProvider();
        await Assert.That(provider.GetService<IDynapiManifestRepository>()).IsTypeOf<DynapiManifestRepository>();
    }

    [Test]
    public async Task AddValidators_Should_Register_Exactly_The_Enabled_Production_Ids()
    {
        var services = new ServiceCollection().AddFakeCakeWorld(FakeCakeWorld.CreateWindows());
        services.AddData();
        services.AddValidators();
        using var provider = services.BuildServiceProvider();
        var validators = provider.GetServices<IBindingFamilyValidator>().ToArray();
        await Assert.That(string.Join(',', validators.Select(validator => validator.ValidatorId))).IsEqualTo("dynapi-coherence");
        await Assert.That(validators.Single()).IsTypeOf<DynapiCoherenceValidator>();
        var manifest = provider.GetRequiredService<IManifestRepository>().Load();

        foreach (var library in manifest.LibraryManifests.Where(library => library.BindingGeneration.Enabled))
        {
            ValidatorIdIntegrityCheck.AssertKnown(library.BindingGeneration, validators.Select(validator => validator.ValidatorId));
        }
    }

    [Test]
    public async Task AddPreFlightCheck_Should_Register_All_Reporter_And_Validator_Types()
    {
        // PreFlightCheckTask injects validators registered by AddValidators() (Validation/ root)
        // and repositories from AddData(). AddPreFlightCheck only registers the
        // target-local PreflightReporter — Cake discovers the task class via [TaskName].
        await AssertAllRegisteredTypesResolve(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddPreFlightCheck();
        });
    }

    [Test]
    public async Task AddHarvest_Should_Register_All_Collaborator_Types()
    {
        // HarvestTask injects walker/planner/deployer/preconditions validators registered by
        // AddValidators(), the rid-status repository registered by AddData() per the
        // repository-cohort rule, and ManifestConfig + IRuntimeScanner from canonical composition.
        // Vcpkg package metadata is read through Cake Vcpkg aliases on ICakeContext.
        // HarvestReporter takes IAnsiConsole; FakeCakeWorld binds a TestConsole.
        await AssertAllRegisteredTypesResolve(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddHarvest();
        });
    }

    [Test]
    public async Task AddNativeSmoke_Should_Register_All_Collaborator_Types()
    {
        // AddNativeSmoke registers IMsvcDevEnvironment only after Phase 5 inline. Task pulls
        // INativeSmokePreconditionsValidator from AddValidators(); AddData closes validators
        // that read file-backed contracts, matching Program.cs composition order.
        await AssertAllRegisteredTypesResolve(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddNativeSmoke();
        });
    }

    [Test]
    public async Task AddConsolidateHarvest_Should_Register_All_Collaborator_Types()
    {
        // ConsolidateHarvestTask reads rid-status/manifest data through AddData repositories.
        // ConsolidateHarvestReporter takes IAnsiConsole; FakeCakeWorld binds a TestConsole.
        await AssertAllRegisteredTypesResolve(services =>
        {
            services.AddData();
            services.AddConsolidateHarvest();
        });
    }

    [Test]
    public async Task AddPublishStaging_Should_Register_All_Collaborator_Types()
    {
        // PublishStagingTask is discovered by Cake; AddPublishStaging registers
        // INuGetFeedClient itself and the publish-stage collaborators it owns.
        await AssertAllRegisteredTypesResolve(services => services.AddPublishStaging());
    }

    [Test]
    public async Task AddPackageConsumerSmoke_Should_Register_All_Collaborator_Types()
    {
        // PackageConsumerSmokeTask injects DotNetSmokeRunner + MonoAvailabilityProbe +
        // PackageConsumerSmokeReporter (all registered by AddPackageConsumerSmoke) +
        // IDotNetRuntimeEnvironment (registered by the host) + IPackageConsumerSmokePreconditionsValidator
        // (registered by AddValidators) + IProjectMetadataReader (registered by AddPackage).
        // PackageConsumerSmokeReporter takes IAnsiConsole; FakeCakeWorld binds a TestConsole.
        await AssertAllRegisteredTypesResolve(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddPackage();
            services.AddPackageConsumerSmoke();
        });
    }

    private static async Task AssertAllRegisteredTypesResolve(Action<IServiceCollection> register)
    {
        ArgumentNullException.ThrowIfNull(register);

        var world = FakeCakeWorld.CreateWindows();
        var services = new ServiceCollection()
            .AddFakeCakeWorld(world);
        var hostDescriptorCount = services.Count;

        register(services);

        var addedDescriptors = services.Skip(hostDescriptorCount).ToList();

        using var provider = services.BuildServiceProvider();

        var unresolved = new List<string>();

        foreach (var descriptor in addedDescriptors)
        {
            try
            {
                var resolved = provider.GetService(descriptor.ServiceType);

                if (resolved is null)
                {
                    unresolved.Add(descriptor.ServiceType.FullName ?? descriptor.ServiceType.Name);
                }
            }
            catch (Exception ex)
            {
                unresolved.Add($"{descriptor.ServiceType.FullName ?? descriptor.ServiceType.Name} → {ex.GetType().Name}: {ex.Message}");
            }
        }

        await Assert.That(unresolved)
            .IsEmpty()
            .Because(unresolved.Count == 0
                ? "all feature-registered services resolved"
                : "unresolved service registrations:\n" + string.Join('\n', unresolved));
    }
}
