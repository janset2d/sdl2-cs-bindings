using Build.Targets.ConsolidateHarvest.Reporting;
using Build.Targets.ConsolidateHarvest.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Build.Targets.ConsolidateHarvest;

/// <summary>
/// Registers license consolidation, staged replacement and reporting. The data layer owns manifest I/O.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConsolidateHarvest(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<LicenseUnionWriter>();
        services.AddSingleton<StagedArtifactSwapper>();
        services.AddSingleton<ConsolidateHarvestReporter>();

        return services;
    }
}
