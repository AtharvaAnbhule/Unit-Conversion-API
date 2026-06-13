using Microsoft.Extensions.DependencyInjection;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Factories;
using UnitConversion.Infrastructure.Registries;
using UnitConversion.Infrastructure.Services;

namespace UnitConversion.Infrastructure.DependencyInjection;


public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<IUnitRegistry, UnitRegistry>();
        services.AddSingleton<ConversionStrategyFactory>();
        services.AddSingleton<IConversionStrategy, LengthConversionStrategy>();
        services.AddSingleton<IConversionStrategy, WeightConversionStrategy>();
        services.AddSingleton<IConversionStrategy, TemperatureConversionStrategy>();
        services.AddSingleton<IUnitConverter, UnitConverter>();

        return services;
    }
}
