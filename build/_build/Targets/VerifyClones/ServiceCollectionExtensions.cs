using Build.Targets.VerifyClones.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Build.Targets.VerifyClones;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddVerifyClones(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<CloneDetector>();
        return services;
    }
}
