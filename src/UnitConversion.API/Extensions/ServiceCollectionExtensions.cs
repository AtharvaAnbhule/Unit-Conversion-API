using UnitConversion.Application.DependencyInjection;
using UnitConversion.Infrastructure.DependencyInjection;

namespace UnitConversion.API.Extensions;


public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
    {
        services.AddApplicationServices();
        services.AddInfrastructureServices();
        services.AddHealthChecks();
        return services;
    }
}
