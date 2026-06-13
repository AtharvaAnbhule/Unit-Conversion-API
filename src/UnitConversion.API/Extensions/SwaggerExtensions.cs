using Microsoft.OpenApi.Models;

namespace UnitConversion.API.Extensions;


public static class SwaggerExtensions
{
    public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Unit Conversion API",
                Version = "v1",
                Description = "A production-ready ASP.NET Core 8 API for converting units across length, weight, and temperature."
            });

            options.EnableAnnotations();
        });

        return services;
    }
}
