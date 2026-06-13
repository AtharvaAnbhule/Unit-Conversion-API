using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UnitConversion.Application.Interfaces;
using UnitConversion.Application.Services;
using UnitConversion.Application.Validators;

namespace UnitConversion.Application.DependencyInjection;


public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IConversionService, ConversionService>();
        services.AddValidatorsFromAssemblyContaining<ConversionRequestValidator>();
        return services;
    }
}
